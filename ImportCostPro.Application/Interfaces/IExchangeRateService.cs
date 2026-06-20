using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;

namespace ImportCostPro.Application.Interfaces;

public interface IExchangeRateService
{
    Task<Result> AddAsync(ExchangeRateDto dto);
    Task<Result> UpdateAsync(ExchangeRateDto dto);
    Task<Result> DeleteAsync(int id);
    Task<GenericResult<IEnumerable<ExchangeRateDto>>> GetAllAsync();
    Task<GenericResult<ExchangeRateDto>> GetByIdAsync(int id);
}
