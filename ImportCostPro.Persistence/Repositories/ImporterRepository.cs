using ImportCostPro.Persistence.Context;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ImportCostPro.Persistence.Repositories;

public class ImporterRepository : IImporterRepository
{
    private readonly ImportCostDbContext _context;

    public ImporterRepository(ImportCostDbContext context)
    {
        _context = context;
    }
    public async Task<Importer> AddAsync(Importer importer)
    {
        await _context.Importers.AddAsync(importer);
        await _context.SaveChangesAsync();
        return importer;
    }

    public async Task DeleteAsync(Importer importer)
    {
        _context.Importers.Remove(importer);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(string taxIdentification)
    {
        return await _context.Importers.AnyAsync(i => i.TaxIdentification == taxIdentification);
    }

    public async Task<IEnumerable<Importer>> GetAllActiveAsync()
    {
        return await _context.Importers.Include(i => i.Country).Where(i => i.IsActive).ToListAsync();
    }

    public async Task<IEnumerable<Importer>> GetAllAsync()
    {
        return await _context.Importers
            .Include(i => i.Country)
            .ToListAsync();
    }

    public async Task<Importer?> GetByIdAsync(int id)
    {
        return await _context.Importers
            .Include(i => i.Country)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<bool> HasDependenciesAsync(int importerId)
    {
        return await _context.ImportOrders.AnyAsync(io => io.ImporterId == importerId);
    }

    public async Task UpdateAsync(Importer importer)
    {
        _context.Importers.Update(importer);
        await _context.SaveChangesAsync();
    }

}

