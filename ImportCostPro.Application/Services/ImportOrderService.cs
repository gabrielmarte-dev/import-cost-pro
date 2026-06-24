using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Enums;
using ImportCostPro.Persistence.Interfaces;

namespace ImportCostPro.Application.Services;

public class ImportOrderService : IImportOrderService
{
    private readonly IImportOrderRepository _importOrderRepository;
    private readonly IImporterRepository _importerRepository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly ICountryRepository _countryRepository;
    private readonly ICurrencyRepository _currencyRepository;

    public ImportOrderService(
        IImportOrderRepository importOrderRepository,
        IImporterRepository importerRepository,
        ISupplierRepository supplierRepository,
        ICountryRepository countryRepository,
        ICurrencyRepository currencyRepository)
    {
        _importOrderRepository = importOrderRepository;
        _importerRepository = importerRepository;
        _supplierRepository = supplierRepository;
        _countryRepository = countryRepository;
        _currencyRepository = currencyRepository;
    }

    public async Task<GenericResult<IEnumerable<ImportOrderDto>>> GetAllAsync()
    {
        var orders = await _importOrderRepository.GetAllAsync();
        var dtos = orders.Select(MapToDto);
        return GenericResult<IEnumerable<ImportOrderDto>>.Success(dtos);
    }

    public async Task<GenericResult<ImportOrderDto>> GetByIdAsync(int id)
    {
        var order = await _importOrderRepository.GetByIdAsync(id);
        if (order == null) return GenericResult<ImportOrderDto>.Failure("La orden no existe.");

        return GenericResult<ImportOrderDto>.Success(MapToDto(order));
    }

    public async Task<Result> AddAsync(ImportOrderDto dto)
    {
        var result = await CreateAsync(dto);
        return result.IsSuccess ? Result.Success() : Result.Failure(result.ErrorMessage);
    }

    public async Task<GenericResult<int>> CreateAsync(ImportOrderDto dto)
    {
        var validation = await ValidateReferencesAsync(dto, null, true);
        if (!validation.IsSuccess) return GenericResult<int>.Failure(validation.ErrorMessage);

        var formattedNumber = dto.OrderNumber.Trim().ToUpperInvariant();

        if (await _importOrderRepository.ExistsByStringAsync(formattedNumber))
            return GenericResult<int>.Failure("Ya existe una orden de importación registrada con este número.");

        var order = new ImportOrder
        {
            OrderNumber = formattedNumber,
            ImporterId = dto.ImporterId,
            SupplierId = dto.SupplierId,
            OriginCountryId = dto.OriginCountryId,
            CurrencyId = dto.CurrencyId,
            OrderDate = dto.OrderDate,
            TransportMode = dto.TransportMode,
            Status = Status.Open,
            EstimatedTotal = 0
        };

        await _importOrderRepository.AddAsync(order);
        return GenericResult<int>.Success(order.Id);
    }

    public async Task<Result> UpdateAsync(ImportOrderDto dto)
    {
        var order = await _importOrderRepository.GetByIdAsync(dto.Id);
        if (order == null) return Result.Failure("La orden no existe.");

        if (order.Status == Status.Closed || order.Status == Status.Cancelled)
            return Result.Failure("No se puede editar esta orden porque está cerrada o cancelada.");

        var validation = await ValidateReferencesAsync(dto, order, false);
        if (!validation.IsSuccess) return validation;

        var formattedNumber = dto.OrderNumber.Trim().ToUpperInvariant();

        if (order.OrderNumber != formattedNumber && await _importOrderRepository.ExistsByStringAsync(formattedNumber))
            return Result.Failure("Ya existe una orden de importación registrada con este número.");

        if (order.CalculationResult != null &&
            (order.ImporterId != dto.ImporterId ||
             order.SupplierId != dto.SupplierId ||
             order.OriginCountryId != dto.OriginCountryId ||
             order.CurrencyId != dto.CurrencyId ||
             order.OrderDate != dto.OrderDate ||
             order.TransportMode != dto.TransportMode))
        {
            return Result.Failure("No se pueden modificar estos datos porque la orden ya tiene un cálculo oficial de landed cost.");
        }

        order.OrderNumber = formattedNumber;
        order.ImporterId = dto.ImporterId;
        order.SupplierId = dto.SupplierId;
        order.OriginCountryId = dto.OriginCountryId;
        order.CurrencyId = dto.CurrencyId;
        order.OrderDate = dto.OrderDate;
        order.TransportMode = dto.TransportMode;

        await _importOrderRepository.UpdateAsync(order);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var order = await _importOrderRepository.GetByIdAsync(id);
        if (order == null) return Result.Failure("La orden no existe.");

        if (await _importOrderRepository.HasDependenciesAsync(id))
            return Result.Failure("No se puede eliminar esta orden porque ya tiene un cálculo oficial de landed cost.");

        await _importOrderRepository.DeleteAsync(order);
        return Result.Success();
    }

    public async Task<Result> CancelAsync(int id)
    {
        var order = await _importOrderRepository.GetByIdAsync(id);
        if (order == null) return Result.Failure("La orden no existe.");
        if (order.Status != Status.Open)
            return Result.Failure("Solo se pueden cancelar órdenes abiertas.");

        order.Status = Status.Cancelled;
        await _importOrderRepository.UpdateAsync(order);
        return Result.Success();
    }

    public async Task<Result> MarkAsCalculatedAsync(int id, decimal estimatedTotal)
    {
        var order = await _importOrderRepository.GetByIdAsync(id);
        if (order == null) return Result.Failure("La orden no existe.");
        if (order.Status == Status.Closed || order.Status == Status.Cancelled)
            return Result.Failure("No se puede calcular una orden cerrada o cancelada.");

        order.Status = Status.Calculated;
        order.EstimatedTotal = estimatedTotal;
        await _importOrderRepository.UpdateAsync(order);
        return Result.Success();
    }

    public async Task<Result> CloseAsync(int id)
    {
        var order = await _importOrderRepository.GetByIdAsync(id);
        if (order == null) return Result.Failure("La orden no existe.");
        if (order.Status != Status.Calculated)
            return Result.Failure("Solo se puede cerrar una orden en estado calculada.");
        if (order.CalculationResult == null || order.CalculationResult.TotalImportCost <= 0)
            return Result.Failure("La orden debe tener un cálculo oficial con costo total de importación mayor que 0.");

        order.Status = Status.Closed;
        await _importOrderRepository.UpdateAsync(order);
        return Result.Success();
    }

    private async Task<Result> ValidateReferencesAsync(ImportOrderDto dto, ImportOrder? currentOrder, bool creating)
    {
        if (string.IsNullOrWhiteSpace(dto.OrderNumber))
            return Result.Failure("El número de orden es requerido.");
        if (dto.OrderNumber.Trim().Length > 30)
            return Result.Failure("El número de orden no puede exceder los 30 caracteres.");
        if (dto.OrderDate == default)
            return Result.Failure("La fecha de la orden es requerida.");
        if (!Enum.IsDefined(dto.TransportMode))
            return Result.Failure("La modalidad de transporte solo puede ser: Marítimo, Aéreo o Terrestre.");

        var importer = await _importerRepository.GetByIdAsync(dto.ImporterId);
        if (importer == null) return Result.Failure("El importador seleccionado no existe.");
        if (creating && !importer.IsActive) return Result.Failure("El importador seleccionado está inactivo.");
        if (!creating && currentOrder?.ImporterId != dto.ImporterId && !importer.IsActive)
            return Result.Failure("El importador seleccionado está inactivo.");

        var supplier = await _supplierRepository.GetByIdAsync(dto.SupplierId);
        if (supplier == null) return Result.Failure("El proveedor seleccionado no existe.");
        if (creating && !supplier.IsActive) return Result.Failure("El proveedor seleccionado está inactivo.");
        if (!creating && currentOrder?.SupplierId != dto.SupplierId && !supplier.IsActive)
            return Result.Failure("El proveedor seleccionado está inactivo.");

        var country = await _countryRepository.GetByIdAsync(dto.OriginCountryId);
        if (country == null) return Result.Failure("El país seleccionado no existe.");
        if (creating && !country.IsActive) return Result.Failure("El país seleccionado está inactivo.");
        if (!creating && currentOrder?.OriginCountryId != dto.OriginCountryId && !country.IsActive)
            return Result.Failure("El país seleccionado está inactivo.");

        var currency = await _currencyRepository.GetByIdAsync(dto.CurrencyId);
        if (currency == null) return Result.Failure("La moneda seleccionada no existe.");
        if (creating && !currency.IsActive) return Result.Failure("La moneda seleccionada está inactiva.");
        if (!creating && currentOrder?.CurrencyId != dto.CurrencyId && !currency.IsActive)
            return Result.Failure("La moneda seleccionada está inactiva.");

        return Result.Success();
    }

    private static ImportOrderDto MapToDto(ImportOrder order)
    {
        var orderProducts = order.OrderProducts.Select(op => new OrderProductDto
        {
            Id = op.Id,
            ImportOrderId = op.ImportOrderId,
            OrderNumber = order.OrderNumber,
            ProductId = op.ProductId,
            ProductName = op.Product?.Name,
            Quantity = op.Quantity,
            UnitPriceFOB = op.UnitPriceFOB,
            DesiredProfitMargin = op.DesiredProfitMargin,
            TotalFob = op.Quantity * op.UnitPriceFOB,
            TotalWeight = op.Quantity * (op.Product?.UnitWeight ?? 0),
            TotalVolume = op.Product?.Length.GetValueOrDefault() > 0 &&
                          op.Product.Width.GetValueOrDefault() > 0 &&
                          op.Product.Height.GetValueOrDefault() > 0
                ? op.Quantity * op.Product.Length!.Value * op.Product.Width!.Value * op.Product.Height!.Value
                : null
        }).ToList();

        return new ImportOrderDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            ImporterId = order.ImporterId,
            ImporterName = order.Importer?.BusinessName,
            SupplierId = order.SupplierId,
            SupplierName = order.Supplier?.Name,
            OriginCountryId = order.OriginCountryId,
            OriginCountryName = order.OriginCountry?.Name,
            CurrencyId = order.CurrencyId,
            CurrencyCode = order.Currency?.IsoCode,
            OrderDate = order.OrderDate,
            TransportMode = order.TransportMode,
            Status = order.Status,
            EstimatedTotal = order.EstimatedTotal,
            TotalFOB = orderProducts.Sum(op => op.TotalFob),
            HasCalculationResult = order.CalculationResult != null,
            OrderProducts = orderProducts,
            ImportExpenses = order.ImportExpenses.Select(e => new ImportExpenseDto
            {
                Id = e.Id,
                ImportOrderId = e.ImportOrderId,
                OrderNumber = order.OrderNumber,
                ExpenseType = e.ExpenseType,
                Amount = e.Amount,
                CurrencyId = e.CurrencyId,
                CurrencyCode = e.Currency?.IsoCode,
                DistributionMethod = e.DistributionMethod,
                ExpenseDate = e.ExpenseDate
            }).ToList(),
            CalculationResult = order.CalculationResult == null ? null : new CalculationResultDto
            {
                Id = order.CalculationResult.Id,
                ImportOrderId = order.CalculationResult.ImportOrderId,
                OrderNumber = order.OrderNumber,
                TotalFOBOriginal = order.CalculationResult.TotalFOBOriginal,
                TotalFOBLocal = order.CalculationResult.TotalFOBLocal,
                TotalFreight = order.CalculationResult.TotalFreight,
                TotalInsurance = order.CalculationResult.TotalInsurance,
                TotalCIF = order.CalculationResult.TotalCIF,
                TotalTariff = order.CalculationResult.TotalTariff,
                TotalSelectiveTax = order.CalculationResult.TotalSelectiveTax,
                TotalCustomsService = order.CalculationResult.TotalCustomsService,
                TotalITBIS = order.CalculationResult.TotalITBIS,
                TotalLocalExpenses = order.CalculationResult.TotalLocalExpenses,
                TotalImportCost = order.CalculationResult.TotalImportCost,
                LocalCurrencyId = order.CalculationResult.LocalCurrencyId,
                LocalCurrencyCode = order.CalculationResult.LocalCurrency?.IsoCode,
                ExchangeRateUsed = order.CalculationResult.ExchangeRateUsed,
                CalculationDate = order.CalculationResult.CalculationDate,
                Details = (order.CalculationResult.CalculationResultDetails ?? [])
                    .Select(d => new CalculationResultDetailDto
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
                    })
                    .ToList()
            }
        };
    }

    public async Task<GenericResult<IEnumerable<ImportOrderDto>>> GetOpenOrdersAsync()
    {
        var orders = await _importOrderRepository.GetAllAsync();
        var dtos = orders
            .Where(o => o.Status == Status.Open)
            .OrderByDescending(o => o.Id)
            .Select(MapToDto)
            .ToList();
        return GenericResult<IEnumerable<ImportOrderDto>>.Success(dtos);
    }

    public async Task<GenericResult<ImportOrderDto>> GetOrderForCalculationAsync(int orderId)
    {
        var orderResult = await GetByIdAsync(orderId);
        if (!orderResult.IsSuccess)
            return GenericResult<ImportOrderDto>.Failure(orderResult.ErrorMessage);

        var order = orderResult.Value!;
        if (order.Status != Status.Open)
            return GenericResult<ImportOrderDto>.Failure("Solo se pueden calcular costos para órdenes en estado Abierta.");

        return GenericResult<ImportOrderDto>.Success(order);
    }

    public async Task<GenericResult<ImportOrderDto>> GetOrderForEditingAsync(int id)
    {
        var result = await GetByIdAsync(id);
        if (!result.IsSuccess) return result;

        var dto = result.Value!;
        if (dto.Status == Status.Closed || dto.Status == Status.Cancelled)
            return GenericResult<ImportOrderDto>.Failure("No se puede editar esta orden porque está cerrada o cancelada.");

        return result;
    }

    public async Task<GenericResult<ImportOrderDto>> GetOrderForDeletionAsync(int id)
    {
        var result = await GetByIdAsync(id);
        if (!result.IsSuccess) return result;

        var dto = result.Value!;
        if (dto.HasCalculationResult)
            return GenericResult<ImportOrderDto>.Failure("No se puede eliminar esta orden porque ya tiene un cálculo oficial de landed cost.");

        return result;
    }

    public async Task<GenericResult<ImportOrderDto>> GetOrderForCancellationAsync(int id)
    {
        var result = await GetByIdAsync(id);
        if (!result.IsSuccess) return result;

        var dto = result.Value!;
        if (dto.Status != Status.Open)
            return GenericResult<ImportOrderDto>.Failure("Solo se pueden cancelar órdenes en estado Abierta.");

        return result;
    }

    public async Task<GenericResult<ImportOrderDto>> GetOrderForClosureAsync(int id)
    {
        var result = await GetByIdAsync(id);
        if (!result.IsSuccess) return result;

        var dto = result.Value!;
        if (dto.Status != Status.Calculated)
            return GenericResult<ImportOrderDto>.Failure("Solo se puede cerrar una orden en estado calculada.");

        return result;
    }

    public async Task<GenericResult<ImportOrderDto>> GetOrderForProductRegistrationAsync(int orderId)
    {
        var result = await GetByIdAsync(orderId);
        if (!result.IsSuccess) return result;

        var dto = result.Value!;
        if (dto.Status != Status.Open)
            return GenericResult<ImportOrderDto>.Failure("No se pueden agregar productos a una orden calculada, cerrada o cancelada.");

        return result;
    }

    public async Task<GenericResult<ImportOrderDto>> GetOrderForExpenseRegistrationAsync(int orderId)
    {
        var result = await GetByIdAsync(orderId);
        if (!result.IsSuccess) return result;

        var dto = result.Value!;
        if (dto.Status != Status.Open)
            return GenericResult<ImportOrderDto>.Failure("No se pueden registrar gastos en una orden calculada, cerrada o cancelada.");

        return result;
    }
}
