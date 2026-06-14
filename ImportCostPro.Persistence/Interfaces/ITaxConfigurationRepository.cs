using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.Interfaces;

public interface ITaxConfigurationRepository
{
    Task<TaxConfiguration> AddAsync(TaxConfiguration entity);
    Task UpdateAsync(TaxConfiguration entity);
    Task<IEnumerable<TaxConfiguration>> GetAllAsync();
    Task<TaxConfiguration?> GetByIdAsync(int id);
}
