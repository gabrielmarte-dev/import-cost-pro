using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;

namespace ImportCostPro.Application.Services;

public class TariffCategoryService : ITariffCategoryService
{
    private readonly ITariffCategoryRepository _tariffCategoryRepo;

    public TariffCategoryService(ITariffCategoryRepository tariffCategoryRepo)
    {
        _tariffCategoryRepo = tariffCategoryRepo;
    }

    public async Task<GenericResult<IEnumerable<TariffCategoryDto>>> GetAllAsync()
    {
        var categories = await _tariffCategoryRepo.GetAllAsync();
        var dtos = categories.Select(tc => new TariffCategoryDto
        {
            Id = tc.Id,
            TariffCode = tc.TariffCode,
            Description = tc.Description,
            TariffPercentage = tc.TariffPercentage,
            AppliesITBIS = tc.AppliesITBIS,
            AppliesSelectiveTax = tc.AppliesSelectiveTax,
            SelectiveTaxPercentage = tc.SelectiveTaxPercentage,
            IsActive = tc.IsActive
        });
        return GenericResult<IEnumerable<TariffCategoryDto>>.Success(dtos);
    }
    public async Task<GenericResult<IEnumerable<TariffCategoryDto>>> GetAllActiveAsync()
    {
        var categories = await _tariffCategoryRepo.GetAllActiveAsync();
        var dtos = categories.Select(tc => new TariffCategoryDto
        {
            Id = tc.Id,
            TariffCode = tc.TariffCode,
            Description = tc.Description,
            TariffPercentage = tc.TariffPercentage,
            AppliesITBIS = tc.AppliesITBIS,
            AppliesSelectiveTax = tc.AppliesSelectiveTax,
            SelectiveTaxPercentage = tc.SelectiveTaxPercentage,
            IsActive = tc.IsActive
        });
        return GenericResult<IEnumerable<TariffCategoryDto>>.Success(dtos);
    }

    public async Task<GenericResult<TariffCategoryDto>> GetByIdAsync(int id)
    {
        var category = await _tariffCategoryRepo.GetByIdAsync(id);
        if (category == null) return GenericResult<TariffCategoryDto>.Failure("La categoría arancelaria no existe.");

        var dto = new TariffCategoryDto
        {
            Id = category.Id,
            TariffCode = category.TariffCode,
            Description = category.Description,
            TariffPercentage = category.TariffPercentage,
            AppliesITBIS = category.AppliesITBIS,
            AppliesSelectiveTax = category.AppliesSelectiveTax,
            SelectiveTaxPercentage = category.SelectiveTaxPercentage,
            IsActive = category.IsActive
        };
        return GenericResult<TariffCategoryDto>.Success(dto);
    }

    public async Task<Result> AddAsync(TariffCategoryDto dto)
    {
        var formattedCode = dto.TariffCode.Trim().ToUpperInvariant();

        if (await _tariffCategoryRepo.ExistsAsync(formattedCode))
            return Result.Failure("Ya existe una categoría arancelaria registrada con este código.");

        var category = new TariffCategory
        {
            TariffCode = formattedCode,
            Description = dto.Description.Trim(),
            TariffPercentage = dto.TariffPercentage,
            AppliesITBIS = dto.AppliesITBIS,
            AppliesSelectiveTax = dto.AppliesSelectiveTax,
            SelectiveTaxPercentage = dto.AppliesSelectiveTax ? dto.SelectiveTaxPercentage : 0,
            IsActive = dto.IsActive
        };

        await _tariffCategoryRepo.AddAsync(category);
        return Result.Success();
    }

    public async Task<Result> UpdateAsync(TariffCategoryDto dto)
    {
        var category = await _tariffCategoryRepo.GetByIdAsync(dto.Id);
        if (category == null) return Result.Failure("La categoría arancelaria no existe.");

        var formattedCode = dto.TariffCode.Trim().ToUpperInvariant();
        var hasDependencies = await _tariffCategoryRepo.HasDependenciesAsync(category.Id);

        if (!hasDependencies)
        {
            if (category.TariffCode != formattedCode && await _tariffCategoryRepo.ExistsAsync(formattedCode))
                return Result.Failure("Ya existe otra categoría arancelaria con el mismo código.");

            category.TariffCode = formattedCode;
            category.TariffPercentage = dto.TariffPercentage;
            category.AppliesITBIS = dto.AppliesITBIS;
            category.AppliesSelectiveTax = dto.AppliesSelectiveTax;
            category.SelectiveTaxPercentage = dto.AppliesSelectiveTax ? dto.SelectiveTaxPercentage : 0;
        }

        category.Description = dto.Description.Trim();
        category.IsActive = dto.IsActive;

        await _tariffCategoryRepo.UpdateAsync(category);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var category = await _tariffCategoryRepo.GetByIdAsync(id);
        if (category == null) return Result.Failure("La categoría arancelaria no existe.");

        if (await _tariffCategoryRepo.HasDependenciesAsync(id))
            return Result.Failure("No se puede eliminar esta categoría arancelaria porque está asociada a productos registrados.");

        await _tariffCategoryRepo.DeleteAsync(category);
        return Result.Success();
    }

    public async Task<bool> HasDependenciesAsync(int id)
    {
        return await _tariffCategoryRepo.HasDependenciesAsync(id);
    }
}