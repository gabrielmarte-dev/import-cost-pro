using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Persistence.Interfaces;

public interface IImportExpenseRepository
{
    Task<ImportExpense> AddAsync(ImportExpense entity);
    Task UpdateAsync(ImportExpense entity);
    Task DeleteAsync(ImportExpense entity);
    Task<IEnumerable<ImportExpense>> GetAllAsync();
    Task<ImportExpense?> GetByIdAsync(int id);
    Task<IEnumerable<ImportExpense>> GetByOrderIdAsync(int importOrderId);
    Task<bool> ExistsExpenseAsync(int importOrderId, ExpenseType expenseType, int? excludeId = null);
}
