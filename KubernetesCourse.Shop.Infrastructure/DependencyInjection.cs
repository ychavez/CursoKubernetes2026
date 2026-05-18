using KubernetesCourse.Shop.Application.Abstractions;
using KubernetesCourse.Shop.Infrastructure.Persistence;
using KubernetesCourse.Shop.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace KubernetesCourse.Shop.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ShopDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(maxRetryCount: 5);
            });
        });

        services.AddScoped<IProductRepository, EfProductRepository>();
        services.AddScoped<IOrderRepository, EfOrderRepository>();
        services.AddScoped<IUnitOfWork>(serviceProvider =>
            (EfOrderRepository)serviceProvider.GetRequiredService<IOrderRepository>());

        return services;
    }
}
