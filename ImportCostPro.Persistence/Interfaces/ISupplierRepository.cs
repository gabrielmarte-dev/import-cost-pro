using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.Interfaces;

public interface ISupplierRepository
{
    Task<Supplier> AddAsync(Supplier entity);
    Task UpdateAsync(Supplier entity);
    Task DeleteAsync(Supplier entity);
    Task<IEnumerable<Supplier>> GetAllAsync();
    Task<Supplier?> GetByIdAsync(int id);
    Task<IEnumerable<Supplier>> GetAllActiveAsync();
    Task<bool> HasDependenciesAsync(int id);
}
