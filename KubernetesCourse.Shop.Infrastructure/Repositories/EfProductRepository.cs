using KubernetesCourse.Shop.Application.Abstractions;
using KubernetesCourse.Shop.Domain.Entities;
using KubernetesCourse.Shop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KubernetesCourse.Shop.Infrastructure.Repositories;

public sealed class EfProductRepository(ShopDbContext dbContext) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Products
            .OrderBy(product => product.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Products
            .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
    }
}
