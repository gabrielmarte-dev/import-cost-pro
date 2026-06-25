using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Enums;
using ImportCostPro.Persistence.Interfaces;

namespace ImportCostPro.Application.Services;

public class ImportExpenseService : IImportExpenseService
{
    private readonly IImportExpenseRepository _expenseRepository;
    private readonly IImportOrderRepository _orderRepository;
    private readonly ICurrencyRepository _currencyRepository;
    private readonly IExchangeRateRepository _exchangeRateRepository;

    public ImportExpenseService(
        IImportExpenseRepository expenseRepository,
        IImportOrderRepository orderRepository,
        ICurrencyRepository currencyRepository,
        IExchangeRateRepository exchangeRateRepository)
    {
        _expenseRepository = expenseRepository;
        _orderRepository = orderRepository;
        _currencyRepository = currencyRepository;
        _exchangeRateRepository = exchangeRateRepository;
    }

    public async Task<GenericResult<ImportExpenseDto>> GetByIdAsync(int id)
    {
        var expense = await _expenseRepository.GetByIdAsync(id);
        if (expense == null) return GenericResult<ImportExpenseDto>.Failure("El gasto de importación no existe.");

        return GenericResult<ImportExpenseDto>.Success(Map(expense));
    }

    public async Task<GenericResult<IEnumerable<ImportExpenseDto>>> GetByOrderIdAsync(int importOrderId)
    {
        var order = await _orderRepository.GetByIdAsync(importOrderId);
        if (order == null)
            return GenericResult<IEnumerable<ImportExpenseDto>>.Failure("La orden de importación no existe.");

        var expenses = await _expenseRepository.GetByOrderIdAsync(importOrderId);
        return GenericResult<IEnumerable<ImportExpenseDto>>.Success(expenses.Select(Map));
    }

    public async Task<Result> AddAsync(ImportExpenseDto dto)
    {
        var validation = await ValidateAsync(dto, null);
        if (!validation.IsSuccess) return validation;

        await _expenseRepository.AddAsync(new ImportExpense
        {
            ImportOrderId = dto.ImportOrderId,
            ExpenseType = dto.ExpenseType,
            Amount = dto.Amount,
            CurrencyId = dto.CurrencyId,
            DistributionMethod = dto.DistributionMethod,
            ExpenseDate = dto.ExpenseDate
        });
        return Result.Success();
    }

    public async Task<Result> UpdateAsync(ImportExpenseDto dto)
    {
        var expense = await _expenseRepository.GetByIdAsync(dto.Id);
        if (expense == null) return Result.Failure("El gasto de importación no existe.");

        dto.ImportOrderId = expense.ImportOrderId;
        var validation = await ValidateAsync(dto, expense);
        if (!validation.IsSuccess) return validation;

        expense.ExpenseType = dto.ExpenseType;
        expense.Amount = dto.Amount;
        expense.CurrencyId = dto.CurrencyId;
        expense.DistributionMethod = dto.DistributionMethod;
        expense.ExpenseDate = dto.ExpenseDate;
        await _expenseRepository.UpdateAsync(expense);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var expense = await _expenseRepository.GetByIdAsync(id);
        if (expense == null) return Result.Failure("El gasto de importación no existe.");

        var order = expense.ImportOrder ?? await _orderRepository.GetByIdAsync(expense.ImportOrderId);
        if (order == null) return Result.Failure("La orden de importación no existe.");
        if (order.Status != Status.Open)
            return Result.Failure("No se pueden eliminar gastos de una orden calculada, cerrada o cancelada.");

        await _expenseRepository.DeleteAsync(expense);
        return Result.Success();
    }

    private async Task<Result> ValidateAsync(ImportExpenseDto dto, ImportExpense? currentExpense)
    {
        var order = await _orderRepository.GetByIdAsync(dto.ImportOrderId);
        if (order == null) return Result.Failure("La orden de importación no existe.");
        if (order.Status != Status.Open)
            return Result.Failure("No se pueden registrar ni modificar gastos de una orden calculada, cerrada o cancelada.");

        if (!Enum.IsDefined(dto.ExpenseType))
            return Result.Failure("El tipo de gasto no es válido.");
        if (!Enum.IsDefined(dto.DistributionMethod))
            return Result.Failure("El método de distribución no es válido.");
        if (dto.Amount <= 0)
            return Result.Failure("El monto del gasto debe ser mayor que 0.");
        if (dto.ExpenseDate == default)
            return Result.Failure("La fecha del gasto es requerida.");

        if (dto.ExpenseType == ExpenseType.Freight &&
            await _expenseRepository.ExistsExpenseAsync(dto.ImportOrderId, ExpenseType.Freight, currentExpense?.Id))
            return Result.Failure("Ya existe un gasto de flete internacional registrado para esta orden.");
        if (dto.ExpenseType == ExpenseType.Insurance &&
            await _expenseRepository.ExistsExpenseAsync(dto.ImportOrderId, ExpenseType.Insurance, currentExpense?.Id))
            return Result.Failure("Ya existe un gasto de seguro internacional registrado para esta orden.");

        var currency = await _currencyRepository.GetByIdAsync(dto.CurrencyId);
        if (currency == null)
            return Result.Failure("La moneda seleccionada no existe.");
        if (!currency.IsActive && currentExpense?.CurrencyId != dto.CurrencyId)
            return Result.Failure("La moneda seleccionada está inactiva.");

        var localCurrency = await _currencyRepository.GetLocalCurrencyAsync();
        if (localCurrency == null)
            return Result.Failure("No existe una moneda local activa configurada.");

        if (currency.Id != localCurrency.Id)
        {
            var exchangeRate = await _exchangeRateRepository.GetLatestActiveRateAsync(
                currency.Id, localCurrency.Id, dto.ExpenseDate);
            if (exchangeRate == null)
                return Result.Failure("No existe una tasa de cambio activa desde la moneda del gasto hacia la moneda local para la fecha del gasto.");
        }

        return ValidateDistribution(order, dto.DistributionMethod);
    }

    private static Result ValidateDistribution(ImportOrder order, DistributionMethod method)
    {
        if (!order.OrderProducts.Any())
            return Result.Failure("La orden debe tener al menos un producto para registrar gastos.");

        return method switch
        {
            DistributionMethod.ByValue when order.OrderProducts.Sum(op => op.Quantity * op.UnitPriceFOB) <= 0 =>
                Result.Failure("El FOB total de la orden debe ser mayor que 0 para distribuir el gasto por valor FOB."),
            DistributionMethod.ByWeight when order.OrderProducts.Any(op => op.Product == null || op.Product.UnitWeight <= 0) ||
                                                    order.OrderProducts.Sum(op => op.Quantity * op.Product!.UnitWeight) <= 0 =>
                Result.Failure("Todos los productos de la orden deben tener peso unitario mayor que 0 para distribuir el gasto por peso."),
            DistributionMethod.ByVolume when order.OrderProducts.Any(op => op.Product == null ||
                op.Product.Length.GetValueOrDefault() <= 0 ||
                op.Product.Width.GetValueOrDefault() <= 0 ||
                op.Product.Height.GetValueOrDefault() <= 0) ||
                order.OrderProducts.Sum(op => op.Quantity * op.Product!.Length!.Value * op.Product.Width!.Value * op.Product.Height!.Value) <= 0 =>
                Result.Failure("Todos los productos de la orden deben tener largo, ancho y alto mayores que 0 para distribuir el gasto por volumen."),
            DistributionMethod.ByQuantity when order.OrderProducts.Sum(op => op.Quantity) <= 0 =>
                Result.Failure("La cantidad total de productos debe ser mayor que 0 para distribuir el gasto por cantidad."),
            _ => Result.Success()
        };
    }

    private static ImportExpenseDto Map(ImportExpense expense) => new()
    {
        Id = expense.Id,
        ImportOrderId = expense.ImportOrderId,
        OrderNumber = expense.ImportOrder?.OrderNumber,
        OrderStatus = expense.ImportOrder?.Status ?? Status.Open,
        ExpenseType = expense.ExpenseType,
        Amount = expense.Amount,
        CurrencyId = expense.CurrencyId,
        CurrencyCode = expense.Currency?.IsoCode,
        DistributionMethod = expense.DistributionMethod,
        ExpenseDate = expense.ExpenseDate
    };

    public async Task<GenericResult<ImportExpenseDto>> GetExpenseForEditingAsync(int id)
    {
        var result = await GetByIdAsync(id);
        if (!result.IsSuccess) return result;

        var dto = result.Value!;
        if (dto.OrderStatus != Status.Open)
            return GenericResult<ImportExpenseDto>.Failure("No se pueden modificar gastos de una orden calculada, cerrada o cancelada.");

        return result;
    }

    public async Task<GenericResult<ImportExpenseDto>> GetExpenseForDeletionAsync(int id)
    {
        var result = await GetByIdAsync(id);
        if (!result.IsSuccess) return result;

        var dto = result.Value!;
        if (dto.OrderStatus != Status.Open)
            return GenericResult<ImportExpenseDto>.Failure("No se puede eliminar este gasto porque la orden ya fue calculada, cerrada o cancelada.");

        return result;
    }
}
