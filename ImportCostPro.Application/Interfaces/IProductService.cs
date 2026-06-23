using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;

namespace ImportCostPro.Application.Interfaces;

public interface IProductService
{
    Task<Result> AddAsync(ProductDto dto);
    Task<Result> UpdateAsync(ProductDto dto);
    Task<Result> DeleteAsync(int id);
    Task<GenericResult<IEnumerable<ProductDto>>> GetAllAsync();
    Task<GenericResult<ProductDto>> GetByIdAsync(int id);
    Task<GenericResult<IEnumerable<ProductDto>>> GetAllActiveAsync();
}
