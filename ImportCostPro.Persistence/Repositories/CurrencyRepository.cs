using ImportCostPro.Persistence.Context;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ImportCostPro.Persistence.Repositories;

public class CurrencyRepository : ICurrencyRepository
{
    private readonly ImportCostDbContext _context;
    public CurrencyRepository(ImportCostDbContext context)
    {
        _context = context;
    }

    public async Task<Currency> AddAsync(Currency currency)
    {
        _context.Currencies.Add(currency);
        await _context.SaveChangesAsync();
        return currency;
    }

    public async Task DeleteAsync(Currency currency)
    {
        _context.Currencies.Remove(currency);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(string isoCode)
    {
        return await _context.Currencies.AnyAsync(ic => ic.IsoCode == isoCode);
    }

    public async Task<IEnumerable<Currency>> GetAllActiveAsync()
    {
        return await _context.Currencies.Where(c => c.IsActive).ToListAsync();
    }

    public async Task<IEnumerable<Currency>> GetAllAsync()
    {
        return await _context.Currencies.ToArrayAsync();
    }

    public async Task<Currency?> GetByIdAsync(int id)
    {
        return await _context.Currencies.FindAsync(id);
    }

    public async Task<Currency?> GetLocalCurrencyAsync()
    {
        return await _context.Currencies.FirstOrDefaultAsync(c => c.IsLocalCurrency && c.IsActive);
    }

    public async Task<bool> HasDependenciesAsync(int currencyId)
    {
        var hasExchangeRate = await _context.ExchangeRates
            .AnyAsync(er =>
                er.SourceCurrencyId == currencyId ||
                er.TargetCurrencyId == currencyId);

        var hasSuppliers = await _context.Suppliers
            .AnyAsync(s =>
                s.CurrencyId == currencyId);
        var hasImportOrders = await _context.ImportOrders
            .AnyAsync(io => io.CurrencyId == currencyId);

        var hasImportExpense = await _context.ImportExpenses
            .AnyAsync(ie => ie.CurrencyId == currencyId);

        var hasCalculationResult = await _context.CalculationResults
        .AnyAsync(cr => cr.LocalCurrencyId == currencyId);

        return hasExchangeRate || hasSuppliers || hasImportOrders || hasImportExpense || hasCalculationResult;
    }

    public async Task<bool> HasLocalCurrencyAsync()
    {
        return await _context.Currencies.AnyAsync(c => c.IsLocalCurrency && c.IsActive);
    }

    public async Task UpdateAsync(Currency currency)
    {
        _context.Currencies.Update(currency);
        await _context.SaveChangesAsync();
    }

}