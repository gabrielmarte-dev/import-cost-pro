using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.Interfaces;

public interface IProductRepository
{
    Task<Product> AddAsync(Product entity);
    Task UpdateAsync(Product entity);
    Task DeleteAsync(Product entity);
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetAllActiveAsync();
    Task<bool> ExistsAsync(string identifier);
    Task<bool> HasDependenciesAsync(int id);
}
