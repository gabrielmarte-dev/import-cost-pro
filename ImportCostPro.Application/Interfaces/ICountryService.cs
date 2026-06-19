using ImportCostPro.Application.Common;
using ImportCostPro.Application.DTOs;

namespace ImportCostPro.Application.Interfaces;

public interface ICountryService
{
    Task<Result> AddAsync(CountryDto dto);
    Task<Result> UpdateAsync(CountryDto dto);
    Task<Result> DeleteAsync(int id);
    Task<GenericResult<IEnumerable<CountryDto>>> GetAllAsync();
    Task<GenericResult<CountryDto>> GetByIdAsync(int id);
    Task<GenericResult<IEnumerable<CountryDto>>> GetAllActiveAsync();
}