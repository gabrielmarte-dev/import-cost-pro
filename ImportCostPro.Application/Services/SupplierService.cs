using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;

namespace ImportCostPro.Application.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _supplierRepository;
    private readonly ICountryRepository _countryRepository;
    private readonly ICurrencyRepository _currencyRepository;

    public SupplierService(ISupplierRepository supplierRepository, ICountryRepository countryRepository, ICurrencyRepository currencyRepository)
    {
        _supplierRepository = supplierRepository;
        _countryRepository = countryRepository;
        _currencyRepository = currencyRepository;
    }

    public async Task<GenericResult<IEnumerable<SupplierDto>>> GetAllAsync()
    {
        var suppliers = await _supplierRepository.GetAllAsync();

        var dtos = suppliers.Select(s => new SupplierDto
        {
            Id = s.Id,
            Name = s.Name,
            Phone = s.Phone,
            Email = s.Email,
            CountryId = s.CountryId,
            CountryName = s.Country?.Name,
            CurrencyId = s.CurrencyId,
            CurrencyName = s.Currency?.Name,
            IsActive = s.IsActive
        });

        return GenericResult<IEnumerable<SupplierDto>>.Success(dtos);
    }

    public async Task<GenericResult<IEnumerable<SupplierDto>>> GetAllActiveAsync()
    {
        var suppliers = await _supplierRepository.GetAllActiveAsync();

        var dtos = suppliers.Select(s => new SupplierDto
        {
            Id = s.Id,
            Name = s.Name,
            Phone = s.Phone,
            Email = s.Email,
            CountryId = s.CountryId,
            CountryName = s.Country?.Name,
            CurrencyId = s.CurrencyId,
            CurrencyName = s.Currency?.Name,
            IsActive = s.IsActive
        });

        return GenericResult<IEnumerable<SupplierDto>>.Success(dtos);
    }

    public async Task<GenericResult<SupplierDto>> GetByIdAsync(int id)
    {
        var supplier = await _supplierRepository.GetByIdAsync(id);

        if (supplier == null)
        {
            return GenericResult<SupplierDto>.Failure("El proveedor no fue encontrado.");
        }

        var dto = new SupplierDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Phone = supplier.Phone,
            Email = supplier.Email,
            CountryId = supplier.CountryId,
            CountryName = supplier.Country?.Name,
            CurrencyId = supplier.CurrencyId,
            CurrencyName = supplier.Currency?.Name,
            IsActive = supplier.IsActive
        };

        return GenericResult<SupplierDto>.Success(dto);
    }

    public async Task<Result> AddAsync(SupplierDto dto)
    {
        var country = await _countryRepository.GetByIdAsync(dto.CountryId);
        if (country == null || !country.IsActive)
        {
            return Result.Failure("El país seleccionado no existe o se encuentra inactivo.");
        }

        var currency = await _currencyRepository.GetByIdAsync(dto.CurrencyId);
        if (currency == null || !currency.IsActive)
        {
            return Result.Failure("La moneda seleccionada no existe o se encuentra inactiva.");
        }

        var supplier = new Supplier
        {
            Name = dto.Name.Trim(),
            Phone = dto.Phone?.Trim(),
            Email = dto.Email?.Trim(),
            CountryId = dto.CountryId,
            CurrencyId = dto.CurrencyId,
            IsActive = dto.IsActive
        };

        await _supplierRepository.AddAsync(supplier);

        return Result.Success();
    }

    public async Task<Result> UpdateAsync(SupplierDto dto)
    {
        var supplier = await _supplierRepository.GetByIdAsync(dto.Id);

        if (supplier == null)
        {
            return Result.Failure("El proveedor no fue encontrado.");
        }

        var country = await _countryRepository.GetByIdAsync(dto.CountryId);
        if (country == null || (!country.IsActive && dto.CountryId != supplier.CountryId))
        {
            return Result.Failure("El país seleccionado no existe o se encuentra inactivo.");
        }

        var currency = await _currencyRepository.GetByIdAsync(dto.CurrencyId);
        if (currency == null || (!currency.IsActive && dto.CurrencyId != supplier.CurrencyId))
        {
            return Result.Failure("La moneda seleccionada no existe o se encuentra inactiva.");
        }

        if (supplier.CountryId != dto.CountryId || supplier.CurrencyId != dto.CurrencyId)
        {
            if (await _supplierRepository.HasDependenciesAsync(supplier.Id))
            {
                return Result.Failure("No se puede modificar el país de origen ni la moneda principal porque este proveedor tiene órdenes de importación asociadas.");
            }
        }

        supplier.Name = dto.Name.Trim();
        supplier.Phone = dto.Phone?.Trim();
        supplier.Email = dto.Email?.Trim();
        supplier.CountryId = dto.CountryId;
        supplier.CurrencyId = dto.CurrencyId;
        supplier.IsActive = dto.IsActive;

        await _supplierRepository.UpdateAsync(supplier);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var supplier = await _supplierRepository.GetByIdAsync(id);

        if (supplier == null)
        {
            return Result.Failure("El proveedor no fue encontrado.");
        }

        if (await _supplierRepository.HasDependenciesAsync(id))
        {
            return Result.Failure("No se puede eliminar este proveedor porque está asociado a órdenes de importación.");
        }

        await _supplierRepository.DeleteAsync(supplier);

        return Result.Success();
    }
}