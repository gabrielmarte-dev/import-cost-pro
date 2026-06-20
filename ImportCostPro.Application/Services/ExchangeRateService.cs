using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;

namespace ImportCostPro.Application.Services;

public class ExchangeRateService : IExchangeRateService
{
    private readonly IExchangeRateRepository _exchangeRateRepo;
    private readonly ICurrencyRepository _currencyRepo;

    public ExchangeRateService(IExchangeRateRepository exchangeRateRepo, ICurrencyRepository currencyRepo)
    {
        _exchangeRateRepo = exchangeRateRepo;
        _currencyRepo = currencyRepo;
    }

    public async Task<GenericResult<IEnumerable<ExchangeRateDto>>> GetAllAsync()
    {
        var rates = await _exchangeRateRepo.GetAllAsync();
        var dtos = rates.Select(r => new ExchangeRateDto
        {
            Id = r.Id,
            SourceCurrencyId = r.SourceCurrencyId,
            SourceCurrencyIsoCode = r.SourceCurrency?.IsoCode,
            TargetCurrencyId = r.TargetCurrencyId,
            TargetCurrencyIsoCode = r.TargetCurrency?.IsoCode,
            EffectiveDate = r.EffectiveDate,
            RateValue = r.RateValue,
            IsActive = r.IsActive,
            IsUsedInCalculation = r.IsUsedInCalculation
        });
        return GenericResult<IEnumerable<ExchangeRateDto>>.Success(dtos);
    }

    public async Task<GenericResult<ExchangeRateDto>> GetByIdAsync(int id)
    {
        var r = await _exchangeRateRepo.GetByIdAsync(id);
        if (r == null) return GenericResult<ExchangeRateDto>.Failure("El registro de tasa no existe.");

        var dto = new ExchangeRateDto
        {
            Id = r.Id,
            SourceCurrencyId = r.SourceCurrencyId,
            SourceCurrencyIsoCode = r.SourceCurrency?.IsoCode,
            TargetCurrencyId = r.TargetCurrencyId,
            TargetCurrencyIsoCode = r.TargetCurrency?.IsoCode,
            EffectiveDate = r.EffectiveDate,
            RateValue = r.RateValue,
            IsActive = r.IsActive,
            IsUsedInCalculation = r.IsUsedInCalculation
        };
        return GenericResult<ExchangeRateDto>.Success(dto);
    }

    public async Task<Result> AddAsync(ExchangeRateDto dto)
    {
        if (dto.SourceCurrencyId == dto.TargetCurrencyId)
            return Result.Failure("La moneda origen no puede ser igual a la moneda destino.");
            
        var targetCurrency = await _currencyRepo.GetByIdAsync(dto.TargetCurrencyId);
        if (targetCurrency == null || !targetCurrency.IsActive)
            return Result.Failure("La moneda destino seleccionada no es válida o está inactiva.");
            
        var sourceCurrency = await _currencyRepo.GetByIdAsync(dto.SourceCurrencyId);
        if (sourceCurrency == null || !sourceCurrency.IsActive)
            return Result.Failure("La moneda origen seleccionada no es válida o está inactiva.");
            
        if (!targetCurrency.IsLocalCurrency)
            return Result.Failure("Para cálculos oficiales de landed cost, la moneda destino debe ser la moneda local del sistema.");

        if (await _exchangeRateRepo.ExistsRateForDateAsync(dto.SourceCurrencyId, dto.TargetCurrencyId, dto.EffectiveDate))
            return Result.Failure("Ya existe una tasa activa registrada para esta moneda en la fecha seleccionada.");

        var rate = new ExchangeRate
        {
            SourceCurrencyId = dto.SourceCurrencyId,
            TargetCurrencyId = dto.TargetCurrencyId,
            EffectiveDate = dto.EffectiveDate,
            RateValue = dto.RateValue,
            IsActive = dto.IsActive
        };

        await _exchangeRateRepo.AddAsync(rate);
        return Result.Success();
    }

    public async Task<Result> UpdateAsync(ExchangeRateDto dto)
    {
        var rate = await _exchangeRateRepo.GetByIdAsync(dto.Id);
        if (rate == null) return Result.Failure("El registro de tasa no existe.");

        if (rate.IsUsedInCalculation)
        {
            if (rate.SourceCurrencyId != dto.SourceCurrencyId ||
                rate.TargetCurrencyId != dto.TargetCurrencyId ||
                rate.RateValue != dto.RateValue ||
                rate.EffectiveDate != dto.EffectiveDate)
            {
                return Result.Failure("No se puede modificar esta tasa de cambio porque ya fue utilizada en un cálculo oficial de landed cost.");
            }
            
            rate.IsActive = dto.IsActive;
            await _exchangeRateRepo.UpdateAsync(rate);
            return Result.Success();
        }

        if (dto.SourceCurrencyId == dto.TargetCurrencyId)
            return Result.Failure("La moneda origen no puede ser igual a la moneda destino.");
            
        var targetCurrency = await _currencyRepo.GetByIdAsync(dto.TargetCurrencyId);
        if (targetCurrency == null || !targetCurrency.IsActive)
            return Result.Failure("La moneda destino seleccionada no es válida o está inactiva.");
            
        var sourceCurrency = await _currencyRepo.GetByIdAsync(dto.SourceCurrencyId);
        if (sourceCurrency == null || (!sourceCurrency.IsActive && rate.SourceCurrencyId != dto.SourceCurrencyId))
            return Result.Failure("La moneda origen seleccionada no es válida o está inactiva.");
            
        if (!targetCurrency.IsLocalCurrency)
            return Result.Failure("Para cálculos oficiales de landed cost, la moneda destino debe ser la moneda local del sistema.");

        if ((rate.SourceCurrencyId != dto.SourceCurrencyId || rate.TargetCurrencyId != dto.TargetCurrencyId || rate.EffectiveDate != dto.EffectiveDate) &&
            await _exchangeRateRepo.ExistsRateForDateAsync(dto.SourceCurrencyId, dto.TargetCurrencyId, dto.EffectiveDate, rate.Id))
        {
            return Result.Failure("Ya existe otra tasa activa registrada para esta moneda en esa fecha.");
        }

        rate.SourceCurrencyId = dto.SourceCurrencyId;
        rate.TargetCurrencyId = dto.TargetCurrencyId;
        rate.EffectiveDate = dto.EffectiveDate;
        rate.RateValue = dto.RateValue;
        rate.IsActive = dto.IsActive;

        await _exchangeRateRepo.UpdateAsync(rate);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var rate = await _exchangeRateRepo.GetByIdAsync(id);
        if (rate == null) return Result.Failure("El registro de tasa no existe.");

        if (rate.IsUsedInCalculation)
        {
            return Result.Failure("No se puede eliminar esta tasa de cambio porque ya fue utilizada en un cálculo oficial de landed cost.");
        }

        await _exchangeRateRepo.DeleteAsync(rate);
        return Result.Success();
    }
}
