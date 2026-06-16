using Microsoft.EntityFrameworkCore;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Interfaces;
using ImportCostPro.Persistence.Context;

namespace ImportCostPro.Persistence.Repositories;

public class OrderProductRepository : IOrderProductRepository
{
    private readonly ImportCostDbContext _context;

    public OrderProductRepository(ImportCostDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<OrderProduct>> GetAllAsync()
    {
        return await _context.OrderProducts
            .Include(op => op.ImportOrder)
            .ThenInclude(o => o!.Currency)
            .Include(op => op.Product)
            .OrderByDescending(op => op.ImportOrder!.OrderDate)
            .ToListAsync();
    }

    public async Task<OrderProduct?> GetByIdAsync(int id)
    {
        return await _context.OrderProducts
            .Include(op => op.ImportOrder)
            .ThenInclude(o => o!.Currency)
            .Include(op => op.Product)
            .FirstOrDefaultAsync(op => op.Id == id);
    }

    public async Task<OrderProduct> AddAsync(OrderProduct orderProduct)
    {
        await _context.OrderProducts.AddAsync(orderProduct);
        await _context.SaveChangesAsync();
        return orderProduct;
    }

    public async Task UpdateAsync(OrderProduct orderProduct)
    {
        _context.OrderProducts.Update(orderProduct);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(OrderProduct orderProduct)
    {
        _context.OrderProducts.Remove(orderProduct);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByTwoParamsAsync(int importOrderId, int productId)
    {
        return await _context.OrderProducts.AnyAsync(op => op.ImportOrderId == importOrderId && op.ProductId == productId);
    }
}
