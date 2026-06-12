using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.Interfaces;

public interface ICountryRepository
{
    Task<Country> AddAsync(Country entity);
    Task UpdateAsync(Country entity);
    Task DeleteAsync(Country entity);
    Task<IEnumerable<Country>> GetAllAsync();
    Task<Country?> GetByIdAsync(int id);
    Task<IEnumerable<Country>> GetAllActiveAsync();
    Task<bool> ExistsAsync(string identifier);
    Task<bool> HasDependenciesAsync(int id);
}