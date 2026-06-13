using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.Interfaces;

public interface IImporterRepository
{
    Task<Importer> AddAsync(Importer entity);
    Task UpdateAsync(Importer entity);
    Task DeleteAsync(Importer entity);
    Task<IEnumerable<Importer>> GetAllAsync();
    Task<Importer?> GetByIdAsync(int id);
    Task<IEnumerable<Importer>> GetAllActiveAsync();
    Task<bool> ExistsAsync(string identifier);
    Task<bool> HasDependenciesAsync(int id);
}