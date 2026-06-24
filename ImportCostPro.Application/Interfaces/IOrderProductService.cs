using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;

namespace ImportCostPro.Application.Interfaces;

public interface IOrderProductService
{
    Task<Result> AddAsync(OrderProductDto dto);
    Task<Result> UpdateAsync(OrderProductDto dto);
    Task<Result> DeleteAsync(int id);
    Task<GenericResult<IEnumerable<OrderProductDto>>> GetAllAsync();
    Task<GenericResult<OrderProductDto>> GetByIdAsync(int id);
    Task<GenericResult<OrderProductDto>> GetOrderProductForEditingAsync(int id);
    Task<GenericResult<OrderProductDto>> GetOrderProductForDeletionAsync(int id);
}
