using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;

namespace ImportCostPro.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICountryRepository _countryRepository;
    private readonly ITariffCategoryRepository _tariffCategoryRepository;

    public ProductService(
        IProductRepository productRepository,
        ICountryRepository countryRepository,
        ITariffCategoryRepository tariffCategoryRepository)
    {
        _productRepository = productRepository;
        _countryRepository = countryRepository;
        _tariffCategoryRepository = tariffCategoryRepository;
    }

    public async Task<GenericResult<IEnumerable<ProductDto>>> GetAllAsync()
    {
        var products = await _productRepository.GetAllAsync();
        var dtos = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            ReferenceCode = p.ReferenceCode,
            DefaultOriginCountryId = p.DefaultOriginCountryId,
            DefaultOriginCountryName = p.DefaultOriginCountry!.Name,
            TariffCategoryId = p.TariffCategoryId,
            TariffCategoryCode = p.TariffCategory!.TariffCode,
            UnitOfMeasure = p.UnitOfMeasure,
            Length = p.Length,
            Width = p.Width,
            Height = p.Height,
            UnitWeight = p.UnitWeight,
            IsActive = p.IsActive
        });
        return GenericResult<IEnumerable<ProductDto>>.Success(dtos);
    }

    public async Task<GenericResult<IEnumerable<ProductDto>>> GetAllActiveAsync()
    {
        var products = await _productRepository.GetAllActiveAsync();
        var dtos = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            ReferenceCode = p.ReferenceCode,
            DefaultOriginCountryId = p.DefaultOriginCountryId,
            DefaultOriginCountryName = p.DefaultOriginCountry!.Name,
            TariffCategoryId = p.TariffCategoryId,
            TariffCategoryCode = p.TariffCategory!.TariffCode,
            UnitOfMeasure = p.UnitOfMeasure,
            Length = p.Length,
            Width = p.Width,
            Height = p.Height,
            UnitWeight = p.UnitWeight,
            IsActive = p.IsActive
        });
        return GenericResult<IEnumerable<ProductDto>>.Success(dtos);
    }

    public async Task<GenericResult<ProductDto>> GetByIdAsync(int id)
    {
        var p = await _productRepository.GetByIdAsync(id);
        if (p == null) return GenericResult<ProductDto>.Failure("El producto solicitado no existe.");

        var dto = new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            ReferenceCode = p.ReferenceCode,
            DefaultOriginCountryId = p.DefaultOriginCountryId,
            DefaultOriginCountryName = p.DefaultOriginCountry!.Name,
            TariffCategoryId = p.TariffCategoryId,
            TariffCategoryCode = p.TariffCategory!.TariffCode,
            UnitOfMeasure = p.UnitOfMeasure,
            Length = p.Length,
            Width = p.Width,
            Height = p.Height,
            UnitWeight = p.UnitWeight,
            IsActive = p.IsActive
        };
        return GenericResult<ProductDto>.Success(dto);
    }

    public async Task<Result> AddAsync(ProductDto dto)
    {
        var formattedCode = dto.ReferenceCode.Trim().ToUpperInvariant();

        if (await _productRepository.ExistsAsync(formattedCode))
            return Result.Failure("Ya existe un producto registrado con este código o SKU.");

        var country = await _countryRepository.GetByIdAsync(dto.DefaultOriginCountryId);
        if (country == null || !country.IsActive)
            return Result.Failure("El país de origen seleccionado no es válido o está inactivo.");

        var tariffCategory = await _tariffCategoryRepository.GetByIdAsync(dto.TariffCategoryId);
        if (tariffCategory == null || !tariffCategory.IsActive)
            return Result.Failure("La categoría arancelaria seleccionada no es válida o está inactiva.");

        var product = new Product
        {
            Name = dto.Name.Trim(),
            ReferenceCode = formattedCode,
            DefaultOriginCountryId = dto.DefaultOriginCountryId,
            TariffCategoryId = dto.TariffCategoryId,
            UnitWeight = dto.UnitWeight,
            Length = dto.Length,
            Width = dto.Width,
            Height = dto.Height,
            UnitOfMeasure = dto.UnitOfMeasure,
            Description = dto.Description?.Trim(),
            IsActive = true
        };

        await _productRepository.AddAsync(product);
        return Result.Success();
    }

    public async Task<Result> UpdateAsync(ProductDto dto)
    {
        var product = await _productRepository.GetByIdAsync(dto.Id);
        if (product == null) return Result.Failure("El producto solicitado no existe.");

        var formattedCode = dto.ReferenceCode.Trim().ToUpperInvariant();

        if (product.ReferenceCode != formattedCode && await _productRepository.ExistsAsync(formattedCode))
            return Result.Failure("Ya existe otro producto registrado con ese mismo código o SKU.");

        var country = await _countryRepository.GetByIdAsync(dto.DefaultOriginCountryId);
        if (country == null || !country.IsActive)
            return Result.Failure("El país de origen seleccionado no es válido o está inactivo.");

        var tariffCategory = await _tariffCategoryRepository.GetByIdAsync(dto.TariffCategoryId);
        if (tariffCategory == null || !tariffCategory.IsActive)
            return Result.Failure("La categoría arancelaria seleccionada no es válida o está inactiva.");

        product.Name = dto.Name.Trim();
        product.ReferenceCode = formattedCode;
        product.DefaultOriginCountryId = dto.DefaultOriginCountryId;
        product.TariffCategoryId = dto.TariffCategoryId;
        product.UnitWeight = dto.UnitWeight;
        product.Length = dto.Length;
        product.Width = dto.Width;
        product.Height = dto.Height;
        product.UnitOfMeasure = dto.UnitOfMeasure;
        product.Description = dto.Description?.Trim();
        product.IsActive = dto.IsActive;

        await _productRepository.UpdateAsync(product);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null) return Result.Failure("El producto solicitado no existe.");

        if (await _productRepository.HasDependenciesAsync(id))
            return Result.Failure("No se puede eliminar este producto porque está asociado a una o más órdenes de importación.");

        await _productRepository.DeleteAsync(product);
        return Result.Success();
    }
}