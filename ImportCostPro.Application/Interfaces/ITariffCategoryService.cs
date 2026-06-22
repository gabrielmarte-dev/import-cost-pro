using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;

namespace ImportCostPro.Application.Interfaces;

public interface ITariffCategoryService
{
    Task<Result> AddAsync(TariffCategoryDto dto);
    Task<Result> UpdateAsync(TariffCategoryDto dto);
    Task<Result> DeleteAsync(int id);
    Task<GenericResult<IEnumerable<TariffCategoryDto>>> GetAllAsync();
    Task<GenericResult<TariffCategoryDto>> GetByIdAsync(int id);
    Task<bool> HasDependenciesAsync(int id);
    Task<GenericResult<IEnumerable<TariffCategoryDto>>> GetAllActiveAsync();
}
