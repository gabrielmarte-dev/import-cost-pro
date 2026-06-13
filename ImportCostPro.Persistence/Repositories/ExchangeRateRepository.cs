using Microsoft.EntityFrameworkCore;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;
using ImportCostPro.Persistence.Context;

namespace ImportCostPro.Persistence.Repositories;

public class ExchangeRateRepository : IExchangeRateRepository
{
    private readonly ImportCostDbContext _context;

    public ExchangeRateRepository(ImportCostDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ExchangeRate>> GetAllAsync()
    {
        return await _context.ExchangeRates
            .Include(e => e.SourceCurrency)
            .Include(e => e.TargetCurrency)
            .OrderByDescending(e => e.EffectiveDate)
            .ToListAsync();
    }

    public async Task<ExchangeRate?> GetByIdAsync(int id)
    {
        return await _context.ExchangeRates
            .Include(e => e.SourceCurrency)
            .Include(e => e.TargetCurrency)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<ExchangeRate> AddAsync(ExchangeRate exchangeRate)
    {
        await _context.ExchangeRates.AddAsync(exchangeRate);
        await _context.SaveChangesAsync();
        return exchangeRate;
    }

    public async Task UpdateAsync(ExchangeRate exchangeRate)
    {
        _context.ExchangeRates.Update(exchangeRate);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(ExchangeRate exchangeRate)
    {
        _context.ExchangeRates.Remove(exchangeRate);
        await _context.SaveChangesAsync();
    }

    public async Task<ExchangeRate?> GetLatestActiveRateAsync(int sourceCurrencyId, int targetCurrencyId, DateOnly effectiveDate)
    {
        return await _context.ExchangeRates
            .Where(e => e.IsActive && e.SourceCurrencyId == sourceCurrencyId && e.TargetCurrencyId == targetCurrencyId && e.EffectiveDate <= effectiveDate)
            .OrderByDescending(e => e.EffectiveDate)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsRateForDateAsync(int sourceCurrencyId, int targetCurrencyId, DateOnly effectiveDate, int? excludeId = null)
    {
        var query = _context.ExchangeRates.Where(e => e.IsActive && e.SourceCurrencyId == sourceCurrencyId && e.TargetCurrencyId == targetCurrencyId && e.EffectiveDate == effectiveDate);
        if (excludeId.HasValue)
        {
            query = query.Where(e => e.Id != excludeId.Value);
        }
        return await query.AnyAsync();
    }
}