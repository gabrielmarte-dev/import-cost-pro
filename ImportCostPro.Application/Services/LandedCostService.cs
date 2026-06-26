using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Enums;
using ImportCostPro.Persistence.Interfaces;

namespace ImportCostPro.Application.Services;

public class LandedCostService : ILandedCostService
{
    private readonly IImportOrderRepository _orderRepository;
    private readonly ICurrencyRepository _currencyRepository;
    private readonly IExchangeRateRepository _exchangeRateRepository;
    private readonly ITaxConfigurationRepository _taxConfigurationRepository;
    private readonly ILandedCostRepository _landedCostRepository;

    public LandedCostService(
        IImportOrderRepository orderRepository,
        ICurrencyRepository currencyRepository,
        IExchangeRateRepository exchangeRateRepository,
        ITaxConfigurationRepository taxConfigurationRepository,
        ILandedCostRepository landedCostRepository)
    {
        _orderRepository = orderRepository;
        _currencyRepository = currencyRepository;
        _exchangeRateRepository = exchangeRateRepository;
        _taxConfigurationRepository = taxConfigurationRepository;
        _landedCostRepository = landedCostRepository;
    }

    public async Task<GenericResult<CalculationResultDto>> CalculateAsync(int importOrderId)
    {
        var order = await _orderRepository.GetByIdAsync(importOrderId);
        if (order == null) return GenericResult<CalculationResultDto>.Failure("La orden no existe.");
        switch (order.Status)
        {
            case Status.Calculated:
                return GenericResult<CalculationResultDto>.Failure(
                    "No se puede calcular la orden porque ya tiene un cálculo oficial de landed cost registrado.");
            case Status.Closed:
                return GenericResult<CalculationResultDto>.Failure("No se puede calcular la orden porque está cerrada.");
            case Status.Cancelled:
                return GenericResult<CalculationResultDto>.Failure("No se puede calcular la orden porque está cancelada.");
            case Status.Open:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        if (order.OrderProducts.Count == 0)
            return GenericResult<CalculationResultDto>.Failure(
                "No se puede calcular la orden porque no tiene productos agregados.");
        if (order.ImportExpenses.All(e => e.ExpenseType != ExpenseType.Freight))
            return GenericResult<CalculationResultDto>.Failure(
                "No se puede calcular la orden porque no tiene registrado el gasto de flete internacional.");
        if (order.ImportExpenses.All(e => e.ExpenseType != ExpenseType.Insurance))
            return GenericResult<CalculationResultDto>.Failure(
                "No se puede calcular la orden porque no tiene registrado el gasto de seguro internacional.");

        var taxConfiguration = (await _taxConfigurationRepository.GetAllAsync()).FirstOrDefault();
        if (taxConfiguration == null)
            return GenericResult<CalculationResultDto>.Failure(
                "No se puede calcular la orden porque no tiene configuración de impuestos registrada.");

        var localCurrency = await _currencyRepository.GetLocalCurrencyAsync();
        if (localCurrency == null)
            return GenericResult<CalculationResultDto>.Failure(
                "No se puede calcular la orden porque no existe una moneda local configurada.");

        var orderExchangeRate = await GetRateAsync(order.CurrencyId, localCurrency.Id, order.OrderDate);
        if (orderExchangeRate == null)
            return GenericResult<CalculationResultDto>.Failure(
                "No se puede calcular la orden porque no existe una tasa de cambio activa válida desde la moneda de la orden hacia la moneda local.");

        foreach (var expense in order.ImportExpenses.Where(e => e.CurrencyId != localCurrency.Id))
        {
            var rate = await _exchangeRateRepository.GetLatestActiveRateAsync(expense.CurrencyId, localCurrency.Id,
                expense.ExpenseDate);
            if (rate == null)
                return GenericResult<CalculationResultDto>.Failure(
                    "No se puede calcular la orden porque un gasto en moneda extranjera no tiene tasa de cambio activa válida hacia la moneda local.");
        }

        foreach (var orderProduct in order.OrderProducts)
        {
            if (orderProduct.Product?.TariffCategory == null || !orderProduct.Product.TariffCategory.IsActive)
                return GenericResult<CalculationResultDto>.Failure(
                    "No se puede calcular la orden porque cada producto debe tener una categoría arancelaria válida.");
        }

        if (order.ImportExpenses.Any(e => e.DistributionMethod == DistributionMethod.ByWeight) &&
            order.OrderProducts.Any(op => op.Product == null || op.Product.UnitWeight <= 0))
        {
            return GenericResult<CalculationResultDto>.Failure(
                "No se puede calcular la orden porque existen gastos distribuidos por peso y todos los productos deben tener peso mayor que 0.");
        }

        if (order.ImportExpenses.Any(e => e.DistributionMethod == DistributionMethod.ByVolume) &&
            order.OrderProducts.Any(op => op.Product == null ||
                                          op.Product.Length.GetValueOrDefault() <= 0 ||
                                          op.Product.Width.GetValueOrDefault() <= 0 ||
                                          op.Product.Height.GetValueOrDefault() <= 0))
        {
            return GenericResult<CalculationResultDto>.Failure(
                "No se puede calcular la orden porque existen gastos distribuidos por volumen y todos los productos deben tener largo, ancho y alto mayores que 0.");
        }

        var exchangeRateValue = orderExchangeRate.RateValue;
        var totalFobOriginal = order.OrderProducts.Sum(op => op.Quantity * op.UnitPriceFOB);
        var totalFobLocal = totalFobOriginal * exchangeRateValue;
        var totalFreight =
            await SumExpensesLocalAsync(order.ImportExpenses.Where(e => e.ExpenseType == ExpenseType.Freight),
                localCurrency.Id);
        var totalInsurance =
            await SumExpensesLocalAsync(order.ImportExpenses.Where(e => e.ExpenseType == ExpenseType.Insurance),
                localCurrency.Id);
        var totalOtherExpenses = await SumExpensesLocalAsync(
            order.ImportExpenses.Where(e =>
                e.ExpenseType != ExpenseType.Freight && e.ExpenseType != ExpenseType.Insurance), localCurrency.Id);

        var details = new List<CalculationResultDetail>();
        foreach (var orderProduct in order.OrderProducts)
        {
            var fobOriginal = orderProduct.Quantity * orderProduct.UnitPriceFOB;
            var fobLocal = fobOriginal * exchangeRateValue;
            var freight = await AssignExpensesLocalAsync(
                order.ImportExpenses.Where(e => e.ExpenseType == ExpenseType.Freight), order, orderProduct,
                localCurrency.Id);
            var insurance = await AssignExpensesLocalAsync(
                order.ImportExpenses.Where(e => e.ExpenseType == ExpenseType.Insurance), order, orderProduct,
                localCurrency.Id);
            var localExpenses = await AssignExpensesLocalAsync(
                order.ImportExpenses.Where(e =>
                    e.ExpenseType != ExpenseType.Freight && e.ExpenseType != ExpenseType.Insurance), order,
                orderProduct, localCurrency.Id);
            var cif = fobLocal + freight + insurance;
            var tariff = cif * (orderProduct.Product!.TariffCategory!.TariffPercentage / 100);
            var selectiveTax = orderProduct.Product.TariffCategory.AppliesSelectiveTax
                ? cif * (orderProduct.Product.TariffCategory.SelectiveTaxPercentage.GetValueOrDefault() / 100)
                : 0;
            var customsService = cif * (taxConfiguration.CustomsServiceRatePercentage / 100);
            var itbisBase = cif + tariff + selectiveTax + customsService;
            var itbis = orderProduct.Product.TariffCategory.AppliesITBIS
                ? itbisBase * (taxConfiguration.GeneralITBISPercentage / 100)
                : 0;
            var totalImportCost = cif + tariff + selectiveTax + customsService + itbis + localExpenses;

            details.Add(new CalculationResultDetail
            {
                ProductId = orderProduct.ProductId,
                Quantity = orderProduct.Quantity,
                FOBLocal = fobLocal,
                AssignedFreight = freight,
                AssignedInsurance = insurance,
                CIF = cif,
                Tariff = tariff,
                SelectiveTax = selectiveTax,
                CustomsService = customsService,
                ITBIS = itbis,
                AssignedLocalExpenses = localExpenses,
                TotalImportCost = totalImportCost,
                UnitImportCost = orderProduct.Quantity == 0 ? 0 : totalImportCost / orderProduct.Quantity,
                SuggestedSalePrice = orderProduct.Quantity == 0
                    ? 0
                    : (totalImportCost / orderProduct.Quantity) / (1 - orderProduct.DesiredProfitMargin / 100)
            });
        }

        var result = new CalculationResult
        {
            ImportOrderId = order.Id,
            TotalFOBOriginal = totalFobOriginal,
            TotalFOBLocal = totalFobLocal,
            TotalFreight = totalFreight,
            TotalInsurance = totalInsurance,
            TotalCIF = details.Sum(d => d.CIF),
            TotalTariff = details.Sum(d => d.Tariff),
            TotalSelectiveTax = details.Sum(d => d.SelectiveTax),
            TotalCustomsService = details.Sum(d => d.CustomsService),
            TotalITBIS = details.Sum(d => d.ITBIS),
            TotalLocalExpenses = totalOtherExpenses,
            TotalImportCost = details.Sum(d => d.TotalImportCost),
            LocalCurrencyId = localCurrency.Id,
            ExchangeRateUsed = exchangeRateValue,
            CalculationDate = DateOnly.FromDateTime(DateTime.Today),
            CalculationResultDetails = details
        };

        await _landedCostRepository.SaveOfficialResultAsync(result);

        order.Status = Status.Calculated;
        order.EstimatedTotal = result.TotalImportCost;
        await _orderRepository.UpdateAsync(order);

        return GenericResult<CalculationResultDto>.Success(MapResult(result, order.OrderNumber, localCurrency.IsoCode));
    }

    private async Task<ExchangeRate?> GetRateAsync(int sourceCurrencyId, int targetCurrencyId, DateOnly date)
    {
        if (sourceCurrencyId == targetCurrencyId)
            return new ExchangeRate
            {
                SourceCurrencyId = sourceCurrencyId,
                TargetCurrencyId = targetCurrencyId,
                EffectiveDate = date,
                RateValue = 1, IsActive = true
            };

        return await _exchangeRateRepository.GetLatestActiveRateAsync(sourceCurrencyId, targetCurrencyId, date);
    }

    private async Task<decimal> SumExpensesLocalAsync(IEnumerable<ImportExpense> expenses, int localCurrencyId)
    {
        decimal total = 0;
        foreach (var expense in expenses)
        {
            total += await ConvertExpenseToLocalAsync(expense, localCurrencyId);
        }

        return total;
    }

    private async Task<decimal> AssignExpensesLocalAsync(IEnumerable<ImportExpense> expenses, ImportOrder order,
        OrderProduct product, int localCurrencyId)
    {
        decimal total = 0;
        foreach (var expense in expenses)
        {
            total += await ConvertExpenseToLocalAsync(expense, localCurrencyId) *
                     GetShare(expense.DistributionMethod, order, product);
        }

        return total;
    }

    private async Task<decimal> ConvertExpenseToLocalAsync(ImportExpense expense, int localCurrencyId)
    {
        if (expense.CurrencyId == localCurrencyId) return expense.Amount;

        var rate = await _exchangeRateRepository.GetLatestActiveRateAsync(expense.CurrencyId, localCurrencyId,
            expense.ExpenseDate);
        return expense.Amount * rate!.RateValue;
    }

    private static decimal GetShare(DistributionMethod method, ImportOrder order, OrderProduct product)
    {
        return method switch
        {
            DistributionMethod.ByWeight => Divide(product.Quantity * product.Product!.UnitWeight,
                order.OrderProducts.Sum(op => op.Quantity * op.Product!.UnitWeight)),
            DistributionMethod.ByVolume => Divide(
                product.Quantity * product.Product!.Length!.Value * product.Product.Width!.Value *
                product.Product.Height!.Value,
                order.OrderProducts.Sum(op =>
                    op.Quantity * op.Product!.Length!.Value * op.Product.Width!.Value * op.Product.Height!.Value)),
            DistributionMethod.ByQuantity => Divide(product.Quantity, order.OrderProducts.Sum(op => op.Quantity)),
            _ => Divide(product.Quantity * product.UnitPriceFOB,
                order.OrderProducts.Sum(op => op.Quantity * op.UnitPriceFOB))
        };
    }

    private static decimal Divide(decimal value, decimal total) => total == 0 ? 0 : value / total;

    private static CalculationResultDto MapResult(CalculationResult result, string orderNumber,
        string localCurrencyCode)
    {
        return new CalculationResultDto
        {
            Id = result.Id,
            ImportOrderId = result.ImportOrderId,
            OrderNumber = orderNumber,
            TotalFOBOriginal = result.TotalFOBOriginal,
            TotalFOBLocal = result.TotalFOBLocal,
            TotalFreight = result.TotalFreight,
            TotalInsurance = result.TotalInsurance,
            TotalCIF = result.TotalCIF,
            TotalTariff = result.TotalTariff,
            TotalSelectiveTax = result.TotalSelectiveTax,
            TotalCustomsService = result.TotalCustomsService,
            TotalITBIS = result.TotalITBIS,
            TotalLocalExpenses = result.TotalLocalExpenses,
            TotalImportCost = result.TotalImportCost,
            LocalCurrencyId = result.LocalCurrencyId,
            LocalCurrencyCode = localCurrencyCode,
            ExchangeRateUsed = result.ExchangeRateUsed,
            CalculationDate = result.CalculationDate,
            Details = (result.CalculationResultDetails ?? []).Select(d => new CalculationResultDetailDto
            {
                Id = d.Id,
                ProductId = d.ProductId,
                ProductName = d.Product?.Name,
                Quantity = d.Quantity,
                FOBLocal = d.FOBLocal,
                AssignedFreight = d.AssignedFreight,
                AssignedInsurance = d.AssignedInsurance,
                CIF = d.CIF,
                Tariff = d.Tariff,
                SelectiveTax = d.SelectiveTax,
                CustomsService = d.CustomsService,
                ITBIS = d.ITBIS,
                AssignedLocalExpenses = d.AssignedLocalExpenses,
                TotalImportCost = d.TotalImportCost,
                UnitImportCost = d.UnitImportCost,
                SuggestedSalePrice = d.SuggestedSalePrice
            }).ToList()
        };
    }
}