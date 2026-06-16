using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.Interfaces;

public interface ILandedCostRepository
{
    Task<CalculationResult?> GetByOrderIdAsync(int importOrderId);
    Task<CalculationResult> SaveOfficialResultAsync(CalculationResult result);
}

