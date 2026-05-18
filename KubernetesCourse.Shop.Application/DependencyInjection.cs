using KubernetesCourse.Shop.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace KubernetesCourse.Shop.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<GetProductsUseCase>();
        services.AddScoped<GetProductByIdUseCase>();
        services.AddScoped<GetOrdersUseCase>();
        services.AddScoped<GetOrderByIdUseCase>();
        services.AddScoped<CreateOrderUseCase>();

        return services;
    }
}
