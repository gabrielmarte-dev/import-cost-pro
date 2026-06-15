using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.Interfaces;

public interface IImportOrderRepository
{
    Task<ImportOrder> AddAsync(ImportOrder entity);
    Task UpdateAsync(ImportOrder entity);
    Task DeleteAsync(ImportOrder entity);
    Task<IEnumerable<ImportOrder>> GetAllAsync();
    Task<ImportOrder?> GetByIdAsync(int id);
    Task<bool> ExistsByStringAsync(string identifier);
    Task<bool> HasDependenciesAsync(int id);
    Task<ImportOrder?> GetByOrderNumberAsync(string orderNumber);
}
