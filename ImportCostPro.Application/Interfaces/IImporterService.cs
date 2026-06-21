using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;

namespace ImportCostPro.Application.Interfaces;

public interface IImporterService
{
    Task<Result> AddAsync(ImporterDto dto);
    Task<Result> UpdateAsync(ImporterDto dto);
    Task<Result> DeleteAsync(int id);
    Task<GenericResult<IEnumerable<ImporterDto>>> GetAllAsync();
    Task<GenericResult<ImporterDto>> GetByIdAsync(int id);
    Task<GenericResult<IEnumerable<ImporterDto>>> GetAllActiveAsync();
}
