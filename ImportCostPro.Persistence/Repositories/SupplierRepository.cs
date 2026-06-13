using Microsoft.EntityFrameworkCore;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;
using ImportCostPro.Persistence.Context;

namespace ImportCostPro.Persistence.Repositories;

public class SupplierRepository : ISupplierRepository
{
    private readonly ImportCostDbContext _context;

    public SupplierRepository(ImportCostDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Supplier>> GetAllAsync()
    {
        return await _context.Suppliers
            .Include(s => s.Country)
            .Include(s => s.Currency)
            .ToListAsync();
    }

    public async Task<IEnumerable<Supplier>> GetAllActiveAsync()
    {
        return await _context.Suppliers
            .Include(s => s.Country)
            .Include(s => s.Currency)
            .Where(s => s.IsActive)
            .ToListAsync();
    }

    public async Task<Supplier?> GetByIdAsync(int id)
    {
        return await _context.Suppliers
            .Include(s => s.Country)
            .Include(s => s.Currency)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Supplier> AddAsync(Supplier supplier)
    {
        await _context.Suppliers.AddAsync(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task UpdateAsync(Supplier supplier)
    {
        _context.Suppliers.Update(supplier);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Supplier supplier)
    {
        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();
    }
    public async Task<bool> HasDependenciesAsync(int supplierId)
    {
        var hasImportOrders = await _context.ImportOrders.AnyAsync(o => o.SupplierId == supplierId);
        return hasImportOrders;
    }

}