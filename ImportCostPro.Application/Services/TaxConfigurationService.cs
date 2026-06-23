using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;

namespace ImportCostPro.Application.Services;

public class TaxConfigurationService : ITaxConfigurationService
{
    private readonly ITaxConfigurationRepository _taxConfigurationRepository;

    public TaxConfigurationService(ITaxConfigurationRepository taxConfigurationRepository)
    {
        _taxConfigurationRepository = taxConfigurationRepository;
    }

    public async Task<GenericResult<TaxConfigurationDto>> GetConfigurationAsync()
    {
        var configs = await _taxConfigurationRepository.GetAllAsync();
        var config = configs.FirstOrDefault();

        if (config == null)
        {
            return GenericResult<TaxConfigurationDto>.Success(new TaxConfigurationDto());
        }

        var dto = new TaxConfigurationDto
        {
            Id = config.Id,
            GeneralITBISPercentage = config.GeneralITBISPercentage,
            CustomsServiceRatePercentage = config.CustomsServiceRatePercentage
        };

        return GenericResult<TaxConfigurationDto>.Success(dto);

    }

    public async Task<Result> SaveConfigurationAsync(TaxConfigurationDto dto)
    {
        var config = await _taxConfigurationRepository.GetByIdAsync(dto.Id);

        if (config == null)
        {
            var newConfig = new TaxConfiguration
            {
                GeneralITBISPercentage = dto.GeneralITBISPercentage,
                CustomsServiceRatePercentage = dto.CustomsServiceRatePercentage
            };
            await _taxConfigurationRepository.AddAsync(newConfig);
        }
        else
        {
            config.GeneralITBISPercentage = dto.GeneralITBISPercentage;
            config.CustomsServiceRatePercentage = dto.CustomsServiceRatePercentage;
            await _taxConfigurationRepository.UpdateAsync(config);
        }

        return Result.Success();
    }
}

