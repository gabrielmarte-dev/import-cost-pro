using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;

namespace ImportCostPro.Application.Services;

public class CountryService : ICountryService
{
    private readonly ICountryRepository _countryRepository;

    public CountryService(ICountryRepository countryRepository)
    {
        _countryRepository = countryRepository;
    }
    public async Task<Result> AddAsync(CountryDto countryDto)
    {
        var formattedIso = countryDto.IsoCode.Trim().ToUpperInvariant();

        if (formattedIso.Length < 2 || formattedIso.Length > 3)
        {
            return Result.Failure("El código ISO debe tener entre 2 y 3 caracteres.");
        }

        if (await _countryRepository.ExistsAsync(formattedIso))
        {
            return Result.Failure("Ya existe un país registrado con este código ISO.");
        }

        var country = new Country
        {
            Name = countryDto.Name.Trim(),
            IsoCode = formattedIso,
            IsActive = countryDto.IsActive
        };

        await _countryRepository.AddAsync(country);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var country = await _countryRepository.GetByIdAsync(id);
        if (country == null)
        {
            return Result.Failure($"País no encontrado.");
        }

        if (await _countryRepository.HasDependenciesAsync(id))
        {
            return Result.Failure("No se puede eliminar este país porque está asociado a otros registros del sistema.");
        }

        await _countryRepository.DeleteAsync(country);

        return Result.Success();
    }

    public async Task<GenericResult<IEnumerable<CountryDto>>> GetAllActiveAsync()
    {
        var countries = await _countryRepository.GetAllActiveAsync();

        var dtos = countries.Select(c => new CountryDto
        {
            Id = c.Id,
            Name = c.Name,
            IsoCode = c.IsoCode,
            IsActive = c.IsActive
        });

        return GenericResult<IEnumerable<CountryDto>>.Success(dtos);
    }

    public async Task<GenericResult<IEnumerable<CountryDto>>> GetAllAsync()
    {
        var countries = await _countryRepository.GetAllAsync();

        var dtos = countries.Select(c => new CountryDto
        {
            Id = c.Id,
            Name = c.Name,
            IsoCode = c.IsoCode,
            IsActive = c.IsActive
        });

        return GenericResult<IEnumerable<CountryDto>>.Success(dtos);
    }
    public async Task<GenericResult<CountryDto>> GetByIdAsync(int id)
    {
        var country = await _countryRepository.GetByIdAsync(id);
        if (country == null)
        {
            return GenericResult<CountryDto>.Failure("País no encontrado.");
        }

        var dto = new CountryDto
        {
            Id = country.Id,
            Name = country.Name,
            IsoCode = country.IsoCode,
            IsActive = country.IsActive
        };

        return GenericResult<CountryDto>.Success(dto);
    }

    public async Task<Result> UpdateAsync(CountryDto dto)
    {
        var country = await _countryRepository.GetByIdAsync(dto.Id);
        if (country == null)
        {
            return Result.Failure($"País no encontrado.");
        }

        var formattedIso = dto.IsoCode.Trim().ToUpperInvariant();

        if (formattedIso.Length < 2 || formattedIso.Length > 3)
        {
            return Result.Failure("El código ISO debe tener entre 2 y 3 caracteres.");
        }

        if (country.IsoCode != formattedIso && await _countryRepository.ExistsAsync(formattedIso))
        {
            return Result.Failure("Ya existe un país registrado con este código ISO.");
        }

        country.Name = dto.Name.Trim();
        country.IsoCode = formattedIso;
        country.IsActive = dto.IsActive;

        await _countryRepository.UpdateAsync(country);


        return Result.Success();
    }
}

