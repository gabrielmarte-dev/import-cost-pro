using ImportCostPro.Persistence.Context;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ImportCostPro.Persistence.Repositories;

public class ImportOrderRepository : IImportOrderRepository
{
    private readonly ImportCostDbContext _context;

    public ImportOrderRepository(ImportCostDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ImportOrder>> GetAllAsync()
    {
        return await _context.ImportOrders
            .Include(o => o.Importer)
            .Include(o => o.Supplier)
            .Include(o => o.Currency)
            .Include(o => o.OriginCountry)
            .Include(o => o.OrderProducts)
            .ThenInclude(op => op.Product)
            .ThenInclude(p => p!.TariffCategory)
            .Include(o => o.ImportExpenses)
            .ThenInclude(e => e.Currency)
            .Include(o => o.CalculationResult)
            .ThenInclude(c => c!.LocalCurrency)
            .Include(o => o.CalculationResult)
            .ThenInclude(c => c!.CalculationResultDetails!)
            .ThenInclude(d => d.Product)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<ImportOrder?> GetByIdAsync(int id)
    {
        return await _context.ImportOrders
            .Include(o => o.Importer)
            .Include(o => o.Supplier)
            .Include(o => o.Currency)
            .Include(o => o.OriginCountry)
            .Include(o => o.OrderProducts)
            .ThenInclude(op => op.Product)
            .ThenInclude(p => p!.TariffCategory)
            .Include(o => o.ImportExpenses)
            .ThenInclude(e => e.Currency)
            .Include(o => o.CalculationResult)
            .ThenInclude(c => c!.LocalCurrency)
            .Include(o => o.CalculationResult)
            .ThenInclude(c => c!.CalculationResultDetails!)
            .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<ImportOrder?> GetByOrderNumberAsync(string orderNumber)
    {
        return await _context.ImportOrders.FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);
    }

    public async Task<ImportOrder> AddAsync(ImportOrder importOrder)
    {
        await _context.ImportOrders.AddAsync(importOrder);
        await _context.SaveChangesAsync();
        return importOrder;
    }

    public async Task UpdateAsync(ImportOrder importOrder)
    {
        _context.ImportOrders.Update(importOrder);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(ImportOrder importOrder)
    {
        _context.ImportOrders.Remove(importOrder);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByStringAsync(string orderNumber)
    {
        return await _context.ImportOrders.AnyAsync(o => o.OrderNumber == orderNumber);
    }

    public async Task<bool> HasDependenciesAsync(int id)
    {
        return await _context.CalculationResults.AnyAsync(c => c.ImportOrderId == id);
    }
}
