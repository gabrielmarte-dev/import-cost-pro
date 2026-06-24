using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Common;

namespace ImportCostPro.Application.Interfaces;

public interface IImportOrderService
{
    Task<Result> AddAsync(ImportOrderDto dto);
    Task<Result> UpdateAsync(ImportOrderDto dto);
    Task<Result> DeleteAsync(int id);
    Task<GenericResult<IEnumerable<ImportOrderDto>>> GetAllAsync();
    Task<GenericResult<ImportOrderDto>> GetByIdAsync(int id);
    Task<GenericResult<int>> CreateAsync(ImportOrderDto dto);
    Task<Result> CancelAsync(int id);
    Task<Result> MarkAsCalculatedAsync(int id, decimal estimatedTotal);
    Task<Result> CloseAsync(int id);
    Task<GenericResult<IEnumerable<ImportOrderDto>>> GetOpenOrdersAsync();
    Task<GenericResult<ImportOrderDto>> GetOrderForCalculationAsync(int orderId);
    Task<GenericResult<ImportOrderDto>> GetOrderForEditingAsync(int id);
    Task<GenericResult<ImportOrderDto>> GetOrderForDeletionAsync(int id);
    Task<GenericResult<ImportOrderDto>> GetOrderForCancellationAsync(int id);
    Task<GenericResult<ImportOrderDto>> GetOrderForClosureAsync(int id);
    Task<GenericResult<ImportOrderDto>> GetOrderForProductRegistrationAsync(int orderId);
    Task<GenericResult<ImportOrderDto>> GetOrderForExpenseRegistrationAsync(int orderId);
}
