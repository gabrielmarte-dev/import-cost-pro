using ImportCostPro.Persistence.Context;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ImportCostPro.Persistence.Repositories;

public class TaxConfigurationRepository : ITaxConfigurationRepository
{
    private readonly ImportCostDbContext _context;

    public TaxConfigurationRepository(ImportCostDbContext context)
    {
        _context = context;
    }

    public async Task<TaxConfiguration> AddAsync(TaxConfiguration entity)
    {
        _context.TaxConfigurations.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<IEnumerable<TaxConfiguration>> GetAllAsync()
    {
        return await _context.TaxConfigurations.ToListAsync();
    }

    public async Task<TaxConfiguration?> GetByIdAsync(int id)
    {
        return await _context.TaxConfigurations.FindAsync(id);
    }

    public async Task UpdateAsync(TaxConfiguration entity)
    {
        _context.TaxConfigurations.Update(entity);
        await _context.SaveChangesAsync();
    }
}

