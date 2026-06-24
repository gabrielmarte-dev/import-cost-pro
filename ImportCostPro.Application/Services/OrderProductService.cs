using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Enums;
using ImportCostPro.Persistence.Interfaces;

namespace ImportCostPro.Application.Services;

public class OrderProductService : IOrderProductService
{
    private readonly IOrderProductRepository _orderProductRepository;
    private readonly IImportOrderRepository _importOrderRepository;
    private readonly IProductRepository _productRepository;

    public OrderProductService(
        IOrderProductRepository orderProductRepository,
        IImportOrderRepository importOrderRepository,
        IProductRepository productRepository)
    {
        _orderProductRepository = orderProductRepository;
        _importOrderRepository = importOrderRepository;
        _productRepository = productRepository;
    }

    public async Task<GenericResult<IEnumerable<OrderProductDto>>> GetAllAsync()
    {
        var items = await _orderProductRepository.GetAllAsync();
        var dtos = items.Select(Map);
        return GenericResult<IEnumerable<OrderProductDto>>.Success(dtos);
    }

    public async Task<GenericResult<OrderProductDto>> GetByIdAsync(int id)
    {
        var op = await _orderProductRepository.GetByIdAsync(id);
        if (op == null) return GenericResult<OrderProductDto>.Failure("El detalle de orden no existe.");

        return GenericResult<OrderProductDto>.Success(Map(op));
    }

    public async Task<Result> AddAsync(OrderProductDto dto)
    {
        var order = await _importOrderRepository.GetByIdAsync(dto.ImportOrderId);
        if (order == null) return Result.Failure("La orden de importación seleccionada no existe.");

        if (order.Status != Status.Open)
            return Result.Failure("No se pueden agregar productos a una orden calculada, cerrada o cancelada.");

        var valuesValidation = ValidateValues(dto);
        if (!valuesValidation.IsSuccess) return valuesValidation;

        var product = await _productRepository.GetByIdAsync(dto.ProductId);
        if (product == null || !product.IsActive)
            return Result.Failure("El producto seleccionado no es válido o está inactivo.");

        if (await _orderProductRepository.ExistsByTwoParamsAsync(dto.ImportOrderId, dto.ProductId))
            return Result.Failure("Este producto ya fue agregado a la orden. Si desea modificar la cantidad, precio o margen, debe editar el producto ya agregado.");

        var orderProduct = new OrderProduct
        {
            ImportOrderId = dto.ImportOrderId,
            ProductId = dto.ProductId,
            Quantity = dto.Quantity,
            UnitPriceFOB = dto.UnitPriceFOB,
            DesiredProfitMargin = dto.DesiredProfitMargin
        };

        await _orderProductRepository.AddAsync(orderProduct);
        return Result.Success();
    }

    public async Task<Result> UpdateAsync(OrderProductDto dto)
    {
        var orderProduct = await _orderProductRepository.GetByIdAsync(dto.Id);
        if (orderProduct == null) return Result.Failure("El detalle de orden no existe.");

        if (orderProduct.ImportOrder == null)
            return Result.Failure("La orden de importación no existe.");
        if (orderProduct.ImportOrder.Status != Status.Open)
            return Result.Failure("No se pueden modificar productos de una orden calculada, cerrada o cancelada.");

        var valuesValidation = ValidateValues(dto);
        if (!valuesValidation.IsSuccess) return valuesValidation;

        orderProduct.Quantity = dto.Quantity;
        orderProduct.UnitPriceFOB = dto.UnitPriceFOB;
        orderProduct.DesiredProfitMargin = dto.DesiredProfitMargin;

        await _orderProductRepository.UpdateAsync(orderProduct);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var orderProduct = await _orderProductRepository.GetByIdAsync(id);
        if (orderProduct == null) return Result.Failure("El detalle de orden no existe.");

        if (orderProduct.ImportOrder == null)
            return Result.Failure("La orden de importación no existe.");
        if (orderProduct.ImportOrder.Status != Status.Open)
            return Result.Failure("No se pueden eliminar productos de una orden calculada, cerrada o cancelada.");

        await _orderProductRepository.DeleteAsync(orderProduct);
        return Result.Success();
    }

    private static Result ValidateValues(OrderProductDto dto)
    {
        if (dto.Quantity <= 0)
            return Result.Failure("La cantidad debe ser mayor que 0.");
        if (dto.UnitPriceFOB <= 0)
            return Result.Failure("El precio unitario FOB debe ser mayor que 0.");
        if (dto.DesiredProfitMargin < 0 || dto.DesiredProfitMargin >= 100)
            return Result.Failure("El margen de ganancia debe ser mayor o igual que 0 y menor que 100.");

        return Result.Success();
    }

    private static OrderProductDto Map(OrderProduct orderProduct)
    {
        var product = orderProduct.Product;
        var hasDimensions = product?.Length.GetValueOrDefault() > 0 &&
                            product.Width.GetValueOrDefault() > 0 &&
                            product.Height.GetValueOrDefault() > 0;

        return new OrderProductDto
        {
            Id = orderProduct.Id,
            ImportOrderId = orderProduct.ImportOrderId,
            OrderNumber = orderProduct.ImportOrder?.OrderNumber ?? string.Empty,
            CurrencyCode = orderProduct.ImportOrder?.Currency?.IsoCode,
            OrderStatus = orderProduct.ImportOrder?.Status ?? Status.Open,
            ProductId = orderProduct.ProductId,
            ProductName = product?.Name,
            Quantity = orderProduct.Quantity,
            UnitPriceFOB = orderProduct.UnitPriceFOB,
            TotalFob = orderProduct.Quantity * orderProduct.UnitPriceFOB,
            TotalWeight = orderProduct.Quantity * (product?.UnitWeight ?? 0),
            TotalVolume = hasDimensions
                ? orderProduct.Quantity * product!.Length!.Value * product.Width!.Value * product.Height!.Value
                : null,
            DesiredProfitMargin = orderProduct.DesiredProfitMargin
        };
    }

    public async Task<GenericResult<OrderProductDto>> GetOrderProductForEditingAsync(int id)
    {
        var result = await GetByIdAsync(id);
        if (!result.IsSuccess) return result;

        var dto = result.Value!;
        if (dto.OrderStatus != Status.Open)
            return GenericResult<OrderProductDto>.Failure("No se pueden modificar productos de una orden calculada, cerrada o cancelada.");

        return result;
    }

    public async Task<GenericResult<OrderProductDto>> GetOrderProductForDeletionAsync(int id)
    {
        var result = await GetByIdAsync(id);
        if (!result.IsSuccess) return result;

        var dto = result.Value!;
        if (dto.OrderStatus != Status.Open)
            return GenericResult<OrderProductDto>.Failure("No se puede eliminar este producto porque la orden ya fue calculada, cerrada o cancelada.");

        return result;
    }
}
