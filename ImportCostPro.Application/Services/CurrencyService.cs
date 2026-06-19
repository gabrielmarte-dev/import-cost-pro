using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;

namespace ImportCostPro.Application.Services;

public class CurrencyService : ICurrencyService
{
    private readonly ICurrencyRepository _currencyRepository;

    public CurrencyService(ICurrencyRepository currencyRepository)
    {
        _currencyRepository = currencyRepository;
    }

    public async Task<GenericResult<IEnumerable<CurrencyDto>>> GetAllAsync()
    {
        var currencies = await _currencyRepository.GetAllAsync();
        var dtos = currencies.Select(c => new CurrencyDto
        {
            Id = c.Id,
            Name = c.Name,
            IsoCode = c.IsoCode,
            Symbol = c.Symbol,
            IsLocalCurrency = c.IsLocalCurrency,
            IsActive = c.IsActive
        });
        return GenericResult<IEnumerable<CurrencyDto>>.Success(dtos);
    }

    public async Task<GenericResult<CurrencyDto>> GetByIdAsync(int id)
    {
        var currency = await _currencyRepository.GetByIdAsync(id);
        if (currency == null) return GenericResult<CurrencyDto>.Failure("Moneda no encontrada.");

        return GenericResult<CurrencyDto>.Success(new CurrencyDto
        {
            Id = currency.Id,
            Name = currency.Name,
            IsoCode = currency.IsoCode,
            Symbol = currency.Symbol,
            IsLocalCurrency = currency.IsLocalCurrency,
            IsActive = currency.IsActive
        });
    }

    public async Task<Result> AddAsync(CurrencyDto dto)
    {
        var formattedCode = dto.IsoCode.Trim().ToUpperInvariant();

        if (await _currencyRepository.ExistsAsync(formattedCode))
            return Result.Failure("Ya existe una moneda registrada con este código ISO.");

        if (dto.IsLocalCurrency && await _currencyRepository.HasLocalCurrencyAsync())
            return Result.Failure("Ya existe una moneda configurada como moneda local. Solo puede existir una moneda local en el sistema.");

        var currency = new Currency
        {
            Name = dto.Name.Trim(),
            IsoCode = formattedCode,
            Symbol = dto.Symbol.Trim(),
            IsLocalCurrency = dto.IsLocalCurrency,
            IsActive = dto.IsActive
        };

        await _currencyRepository.AddAsync(currency);
        return Result.Success();
    }

    public async Task<Result> UpdateAsync(CurrencyDto dto)
    {
        var currency = await _currencyRepository.GetByIdAsync(dto.Id);
        if (currency == null) return Result.Failure("Moneda no encontrada.");

        var formattedCode = dto.IsoCode.Trim().ToUpperInvariant();

        if (currency.IsoCode != formattedCode)
        {
            if (await _currencyRepository.HasDependenciesAsync(currency.Id))
                return Result.Failure("No se puede modificar el código ISO porque la moneda está asociada a otros registros del sistema.");

            if (await _currencyRepository.ExistsAsync(formattedCode))
                return Result.Failure("Ya existe una moneda registrada con este código ISO.");
        }

        if (dto.IsLocalCurrency && !currency.IsLocalCurrency && await _currencyRepository.HasLocalCurrencyAsync())
            return Result.Failure("Ya existe una moneda configurada como moneda local. Solo puede existir una moneda local en el sistema.");


        if (currency.IsLocalCurrency && !dto.IsActive)
        {
            if (await _currencyRepository.HasDependenciesAsync(currency.Id))
                return Result.Failure("No se puede inactivar la moneda local mientras existan registros que dependan de ella.");
        }

        currency.Name = dto.Name.Trim();
        currency.IsoCode = formattedCode;
        currency.Symbol = dto.Symbol.Trim();
        currency.IsLocalCurrency = dto.IsLocalCurrency;
        currency.IsActive = dto.IsActive;

        await _currencyRepository.UpdateAsync(currency);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var currency = await _currencyRepository.GetByIdAsync(id);
        if (currency == null) return Result.Failure("Moneda no encontrada.");

        if (currency.IsLocalCurrency)
            return Result.Failure("No se puede eliminar la moneda local del sistema.");

        if (await _currencyRepository.HasDependenciesAsync(id))
            return Result.Failure("No se puede eliminar esta moneda porque está asociada a otros registros del sistema.");

        await _currencyRepository.DeleteAsync(currency);
        return Result.Success();
    }

    public async Task<GenericResult<IEnumerable<CurrencyDto>>> GetAllActiveAsync()
    {
        var currencies = await _currencyRepository.GetAllActiveAsync();
        var dtos = currencies.Select(c => new CurrencyDto
        {
            Id = c.Id,
            Name = c.Name,
            IsoCode = c.IsoCode,
            Symbol = c.Symbol,
            IsLocalCurrency = c.IsLocalCurrency,
            IsActive = c.IsActive
        });

        return GenericResult<IEnumerable<CurrencyDto>>.Success(dtos);
    }
}