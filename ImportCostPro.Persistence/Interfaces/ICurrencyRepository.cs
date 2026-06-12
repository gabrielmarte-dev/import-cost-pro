using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.Interfaces;

public interface ICurrencyRepository
{
    Task<Currency> AddAsync(Currency entity);
    Task UpdateAsync(Currency entity);
    Task DeleteAsync(Currency entity);
    Task<IEnumerable<Currency>> GetAllAsync();
    Task<Currency?> GetByIdAsync(int id);
    Task<IEnumerable<Currency>> GetAllActiveAsync();
    Task<bool> ExistsAsync(string identifier);
    Task<bool> HasDependenciesAsync(int id);
    Task<Currency?> GetLocalCurrencyAsync();
    Task<bool> HasLocalCurrencyAsync();
}