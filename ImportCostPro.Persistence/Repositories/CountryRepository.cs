using ImportCostPro.Persistence.Context;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ImportCostPro.Persistence.Repositories;

public class CountryRepository : ICountryRepository
{
    private readonly ImportCostDbContext _context;
    public CountryRepository(ImportCostDbContext context)
    {
        _context = context;
    }

    public async Task<Country> AddAsync(Country country)
    {
        _context.Countries.Add(country);
        await _context.SaveChangesAsync();
        return country;
    }

    public async Task DeleteAsync(Country country)
    {
            _context.Countries.Remove(country);
            await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Country>> GetAllAsync()
    {
        return await _context.Countries.ToListAsync();
    }

    public async Task<Country?> GetByIdAsync(int id)
    {
        return await _context.Countries.FindAsync(id);
    }

    public async Task UpdateAsync(Country country)
    {
        _context.Countries.Update(country);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(string isoCode)
    {
        return await _context.Countries.AnyAsync(ic => ic.IsoCode == isoCode);
    }

    public async Task<IEnumerable<Country>> GetAllActiveAsync()
    {
        return await _context.Countries.Where(c => c.IsActive).ToListAsync();
    }

    public async Task<bool> HasDependenciesAsync(int countryId)
    {
        var hasSuppliers = await _context.Suppliers
            .AnyAsync(s => s.CountryId == countryId);

        var hasImporters = await _context.Importers
            .AnyAsync(i => i.CountryId == countryId);

        var hasProducts = await _context.Products
            .AnyAsync(p => p.DefaultOriginCountryId == countryId);

        var hasImportOrders = await _context.ImportOrders
            .AnyAsync(io => io.OriginCountryId == countryId);

        return hasSuppliers || hasImporters || hasProducts || hasImportOrders;
    }

}