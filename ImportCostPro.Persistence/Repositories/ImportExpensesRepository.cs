using ImportCostPro.Persistence.Interfaces;
using ImportCostPro.Persistence.Context;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Enums;
using Microsoft.EntityFrameworkCore;

namespace ImportCostPro.Persistence.Repositories;

public class ImportExpenseRepository : IImportExpenseRepository
{
    private readonly ImportCostDbContext _context;

    public ImportExpenseRepository(ImportCostDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ImportExpense>> GetAllAsync()
    {
        return await _context.ImportExpenses
            .Include(e => e.ImportOrder)
            .Include(e => e.Currency)
            .OrderByDescending(e => e.ExpenseDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<ImportExpense>> GetByOrderIdAsync(int importOrderId)
    {
        return await _context.ImportExpenses
            .Include(e => e.ImportOrder)
            .Include(e => e.Currency)
            .Where(e => e.ImportOrderId == importOrderId)
            .OrderByDescending(e => e.ExpenseDate)
            .ToListAsync();
    }

    public async Task<ImportExpense?> GetByIdAsync(int id)
    {
        return await _context.ImportExpenses
            .Include(e => e.ImportOrder)
            .Include(e => e.Currency)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<ImportExpense> AddAsync(ImportExpense entity)
    {
        await _context.ImportExpenses.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(ImportExpense entity)
    {
        _context.ImportExpenses.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(ImportExpense entity)
    {
        _context.ImportExpenses.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsExpenseAsync(int importOrderId, ExpenseType expenseType, int? excludeId = null)
    {
        var query = _context.ImportExpenses
            .Where(e => e.ImportOrderId == importOrderId && e.ExpenseType == expenseType);

        if (excludeId.HasValue)
            query = query.Where(e => e.Id != excludeId.Value);

        return await query.AnyAsync();
    }
}
