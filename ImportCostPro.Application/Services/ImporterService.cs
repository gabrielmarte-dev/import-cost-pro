using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;

namespace ImportCostPro.Application.Services;

public class ImporterService : IImporterService
{
    private readonly IImporterRepository _importerRepository;
    private readonly ICountryRepository _countryRepository;

    public ImporterService(IImporterRepository importerRepository, ICountryRepository countryRepository)
    {
        _importerRepository = importerRepository;
        _countryRepository = countryRepository;
    }

    public async Task<GenericResult<IEnumerable<ImporterDto>>> GetAllAsync()
    {
        var importers = await _importerRepository.GetAllAsync();

        var dtos = importers.Select(i => new ImporterDto
        {
            Id = i.Id,
            BusinessName = i.BusinessName,
            TaxIdentification = i.TaxIdentification,
            Phone = i.Phone,
            Email = i.Email,
            Address = i.Address,
            CountryId = i.CountryId,
            CountryName = i.Country?.Name,
            IsActive = i.IsActive
        });

        return GenericResult<IEnumerable<ImporterDto>>.Success(dtos);
    }

    public async Task<GenericResult<IEnumerable<ImporterDto>>> GetAllActiveAsync()
    {
        var importers = await _importerRepository.GetAllActiveAsync();

        var dtos = importers.Select(i => new ImporterDto
        {
            Id = i.Id,
            BusinessName = i.BusinessName,
            TaxIdentification = i.TaxIdentification,
            Phone = i.Phone,
            Email = i.Email,
            Address = i.Address,
            CountryId = i.CountryId,
            CountryName = i.Country?.Name,
            IsActive = i.IsActive
        });

        return GenericResult<IEnumerable<ImporterDto>>.Success(dtos);
    }

    public async Task<GenericResult<ImporterDto>> GetByIdAsync(int id)
    {
        var importer = await _importerRepository.GetByIdAsync(id);

        if (importer == null)
        {
            return GenericResult<ImporterDto>.Failure("Importador no encontrado.");
        }

        var dto = new ImporterDto
        {
            Id = importer.Id,
            BusinessName = importer.BusinessName,
            TaxIdentification = importer.TaxIdentification,
            Phone = importer.Phone,
            Email = importer.Email,
            Address = importer.Address,
            CountryId = importer.CountryId,
            CountryName = importer.Country?.Name,
            IsActive = importer.IsActive
        };

        return GenericResult<ImporterDto>.Success(dto);
    }
    public async Task<Result> AddAsync(ImporterDto dto)
    {
        var formattedTaxIdentification = dto.TaxIdentification.Trim().ToUpperInvariant();

        if (await _importerRepository.ExistsAsync(formattedTaxIdentification))
        {
            return Result.Failure("Ya existe un importador registrado con esta Identificación Fiscal (RNC/Cédula).");
        }

        var country = await _countryRepository.GetByIdAsync(dto.CountryId);
        if (country == null || !country.IsActive)
        {
            return Result.Failure("El país seleccionado no existe o se encuentra inactivo.");
        }

        var importer = new Importer
        {
            BusinessName = dto.BusinessName.Trim(),
            TaxIdentification = formattedTaxIdentification,
            Phone = dto.Phone?.Trim(),
            Email = dto.Email?.Trim(),
            Address = dto.Address?.Trim(),
            CountryId = dto.CountryId,
            IsActive = dto.IsActive
        };

        await _importerRepository.AddAsync(importer);

        return Result.Success();
    }

    public async Task<Result> UpdateAsync(ImporterDto dto)
    {
        var importer = await _importerRepository.GetByIdAsync(dto.Id);

        if (importer == null)
        {
            return Result.Failure("Importador no encontrado.");
        }

        var formattedTaxIdentification = dto.TaxIdentification.Trim().ToUpperInvariant();

        if (importer.TaxIdentification != formattedTaxIdentification)
        {
            if (await _importerRepository.HasDependenciesAsync(importer.Id))
            {
                return Result.Failure("No se puede modificar la Identificación Fiscal (RNC/Cédula) porque este importador tiene órdenes de importación asociadas.");
            }

            if (await _importerRepository.ExistsAsync(formattedTaxIdentification))
            {
                return Result.Failure("Ya existe otro importador registrado con esta Identificación Fiscal (RNC/Cédula).");
            }
        }

        var country = await _countryRepository.GetByIdAsync(dto.CountryId);
        if (country == null || (!country.IsActive && dto.CountryId != importer.CountryId))
        {
            return Result.Failure("El país seleccionado no existe o se encuentra inactivo.");
        }

        importer.BusinessName = dto.BusinessName.Trim();
        importer.TaxIdentification = formattedTaxIdentification;
        importer.Phone = dto.Phone?.Trim();
        importer.Email = dto.Email?.Trim();
        importer.Address = dto.Address?.Trim();
        importer.CountryId = dto.CountryId;
        importer.IsActive = dto.IsActive;

        await _importerRepository.UpdateAsync(importer);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var importer = await _importerRepository.GetByIdAsync(id);

        if (importer == null)
        {
            return Result.Failure("Importador no encontrado.");
        }

        if (await _importerRepository.HasDependenciesAsync(id))
        {
            return Result.Failure("No se puede eliminar este importador porque está asociado a órdenes de importación.");
        }

        await _importerRepository.DeleteAsync(importer);

        return Result.Success();
    }
}