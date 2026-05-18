using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace KubernetesCourse.Shop.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ShopDbContext>();

        // Para el laboratorio local mantenemos el arranque simple. En produccion se recomiendan migraciones.
        await dbContext.Database.EnsureCreatedAsync();
    }
}
