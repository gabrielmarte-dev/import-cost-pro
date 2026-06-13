using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.Interfaces;

public interface IExchangeRateRepository
{
    Task<ExchangeRate> AddAsync(ExchangeRate entity);
    Task UpdateAsync(ExchangeRate entity);
    Task DeleteAsync(ExchangeRate entity);
    Task<IEnumerable<ExchangeRate>> GetAllAsync();
    Task<ExchangeRate?> GetByIdAsync(int id);
    Task<bool> ExistsRateForDateAsync(int sourceCurrencyId, int targetCurrencyId, DateOnly effectiveDate, int? excludeId = null);
    Task<ExchangeRate?> GetLatestActiveRateAsync(int sourceCurrencyId, int targetCurrencyId, DateOnly effectiveDate);
}