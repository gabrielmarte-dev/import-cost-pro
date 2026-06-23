using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;

namespace ImportCostPro.Application.Interfaces;

public interface ITaxConfigurationService
{
    Task<GenericResult<TaxConfigurationDto>> GetConfigurationAsync();
    Task<Result> SaveConfigurationAsync(TaxConfigurationDto dto);
}

