using KubernetesCourse.Shop.Application.Abstractions;
using KubernetesCourse.Shop.Domain.Entities;
using KubernetesCourse.Shop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KubernetesCourse.Shop.Infrastructure.Repositories;

public sealed class EfOrderRepository(ShopDbContext dbContext) : IOrderRepository, IUnitOfWork
{
    public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Orders
            .Include(order => order.Items)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Orders
            .Include(order => order.Items)
            .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken)
    {
        await dbContext.Orders.AddAsync(order, cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
