using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.Interfaces;

public interface ITariffCategoryRepository
{
    Task<TariffCategory> AddAsync(TariffCategory entity);
    Task UpdateAsync(TariffCategory entity);
    Task DeleteAsync(TariffCategory entity);
    Task<IEnumerable<TariffCategory>> GetAllAsync();
    Task<TariffCategory?> GetByIdAsync(int id);
    Task<IEnumerable<TariffCategory>> GetAllActiveAsync();
    Task<bool> HasDependenciesAsync(int id);
    Task<bool> ExistsAsync(string code);
}