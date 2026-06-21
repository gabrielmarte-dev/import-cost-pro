using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;

namespace ImportCostPro.Application.Interfaces;

public interface ISupplierService
{
    Task<Result> AddAsync(SupplierDto dto);
    Task<Result> UpdateAsync(SupplierDto dto);
    Task<Result> DeleteAsync(int id);
    Task<GenericResult<IEnumerable<SupplierDto>>> GetAllAsync();
    Task<GenericResult<SupplierDto>> GetByIdAsync(int id);
    Task<GenericResult<IEnumerable<SupplierDto>>> GetAllActiveAsync();
}
