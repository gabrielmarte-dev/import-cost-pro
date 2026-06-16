using ImportCostPro.Persistence.Interfaces;
using ImportCostPro.Persistence.Context;
using ImportCostPro.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace ImportCostPro.Persistence.Repositories;

public class LandedCostRepository : ILandedCostRepository
{
    private readonly ImportCostDbContext _context;

    public LandedCostRepository(ImportCostDbContext context)
    {
        _context = context;
    }

    public async Task<CalculationResult?> GetByOrderIdAsync(int importOrderId)
    {
        return await _context.CalculationResults
            .Include(c => c.LocalCurrency)
            .Include(c => c.CalculationResultDetails!)
            .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(c => c.ImportOrderId == importOrderId);
    }

    public async Task<CalculationResult> SaveOfficialResultAsync(CalculationResult result)
    {
        var current = await _context.CalculationResults
            .Include(c => c.CalculationResultDetails!)
            .FirstOrDefaultAsync(c => c.ImportOrderId == result.ImportOrderId);

        if (current != null)
        {
            _context.CalculationResultDetails.RemoveRange(current.CalculationResultDetails ?? []);
            _context.CalculationResults.Remove(current);
        }

        await _context.CalculationResults.AddAsync(result);
        await _context.SaveChangesAsync();
        return result;
    }
}
