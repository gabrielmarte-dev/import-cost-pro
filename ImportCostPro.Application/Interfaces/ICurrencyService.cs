using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;

namespace ImportCostPro.Application.Interfaces;

public interface ICurrencyService
{
    Task<Result> AddAsync(CurrencyDto dto);
    Task<Result> UpdateAsync(CurrencyDto dto);
    Task<Result> DeleteAsync(int id);
    Task<GenericResult<IEnumerable<CurrencyDto>>> GetAllAsync();
    Task<GenericResult<CurrencyDto>> GetByIdAsync(int id);
    Task<GenericResult<IEnumerable<CurrencyDto>>> GetAllActiveAsync();
}
