using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.Interfaces;

public interface IOrderProductRepository
{
    Task<OrderProduct> AddAsync(OrderProduct entity);
    Task UpdateAsync(OrderProduct entity);
    Task DeleteAsync(OrderProduct entity);
    Task<IEnumerable<OrderProduct>> GetAllAsync();
    Task<OrderProduct?> GetByIdAsync(int id);
    Task<bool> ExistsByTwoParamsAsync(int param1, int param2);
}
