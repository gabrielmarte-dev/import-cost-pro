using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;

namespace ImportCostPro.Application.Interfaces;

public interface ILandedCostService
{
    Task<GenericResult<CalculationResultDto>> CalculateAsync(int importOrderId);
}

