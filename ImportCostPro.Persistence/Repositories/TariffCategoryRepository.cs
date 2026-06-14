using Microsoft.EntityFrameworkCore;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;
using ImportCostPro.Persistence.Context;

namespace ImportCostPro.Persistence.Repositories;

public class TariffCategoryRepository : ITariffCategoryRepository
{
    private readonly ImportCostDbContext _context;

    public TariffCategoryRepository(ImportCostDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TariffCategory>> GetAllAsync()
    {
        return await _context.TariffCategories.ToListAsync();
    }

    public async Task<IEnumerable<TariffCategory>> GetAllActiveAsync()
    {
        return await _context.TariffCategories.Where(tc => tc.IsActive).ToListAsync();
    }

    public async Task<TariffCategory?> GetByIdAsync(int id)
    {
        return await _context.TariffCategories.FindAsync(id);
    }

    public async Task<TariffCategory> AddAsync(TariffCategory tariffCategory)
    {
        await _context.TariffCategories.AddAsync(tariffCategory);
        await _context.SaveChangesAsync();
        return tariffCategory;
    }

    public async Task UpdateAsync(TariffCategory tariffCategory)
    {
        _context.TariffCategories.Update(tariffCategory);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(TariffCategory tariffCategory)
    {
        _context.TariffCategories.Remove(tariffCategory);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(string code)
    {
        return await _context.TariffCategories.AnyAsync(tc => tc.TariffCode == code);
    }

    public async Task<bool> HasDependenciesAsync(int id)
    {
        return await _context.Products.AnyAsync(p => p.TariffCategoryId == id);
    }
}