using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;

namespace ImportCostPro.Application.Interfaces;

public interface IImportExpenseService
{
    Task<GenericResult<IEnumerable<ImportExpenseDto>>> GetByOrderIdAsync(int importOrderId);
    Task<GenericResult<ImportExpenseDto>> GetByIdAsync(int id);
    Task<Result> AddAsync(ImportExpenseDto dto);
    Task<Result> UpdateAsync(ImportExpenseDto dto);
    Task<Result> DeleteAsync(int id);
    Task<GenericResult<ImportExpenseDto>> GetExpenseForEditingAsync(int id);
    Task<GenericResult<ImportExpenseDto>> GetExpenseForDeletionAsync(int id);
}

