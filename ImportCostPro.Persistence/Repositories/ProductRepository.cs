using ImportCostPro.Persistence.Context;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ImportCostPro.Persistence.Repositories;


public class ProductRepository : IProductRepository
{
    private readonly ImportCostDbContext _context;

    public ProductRepository(ImportCostDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Set<Product>()
            .Include(p => p.DefaultOriginCountry)
            .Include(p => p.TariffCategory)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetAllActiveAsync()
    {
        return await _context.Set<Product>()
            .Include(p => p.DefaultOriginCountry)
            .Include(p => p.TariffCategory)
            .Where(p => p.IsActive)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Set<Product>()
            .Include(p => p.DefaultOriginCountry)
            .Include(p => p.TariffCategory)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product> AddAsync(Product product)
    {
        await _context.Set<Product>().AddAsync(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Set<Product>().Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        _context.Set<Product>().Remove(product);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(string code)
    {
        return await _context.Set<Product>().AnyAsync(p => p.ReferenceCode == code);
    }

    public async Task<bool> HasDependenciesAsync(int id)
    {
        var hasOrderDetails = await _context.OrderProducts.AnyAsync(od => od.ProductId == id);
        return hasOrderDetails;
    }
}