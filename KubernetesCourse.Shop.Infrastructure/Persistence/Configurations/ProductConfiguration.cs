using KubernetesCourse.Shop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KubernetesCourse.Shop.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(product => product.Id);

        builder.Property(product => product.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(product => product.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(product => product.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(product => product.Stock)
            .IsRequired();

        builder.HasData(
            new
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Laptop Kubernetes",
                Description = "Laptop para laboratorios de contenedores.",
                Price = 1200m,
                Stock = 10
            },
            new
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Mouse DevOps",
                Description = "Mouse inalambrico para operadores de clusters.",
                Price = 25m,
                Stock = 50
            },
            new
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "Teclado YAML",
                Description = "Teclado mecanico para escribir manifiestos.",
                Price = 45m,
                Stock = 35
            },
            new
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Name = "Monitor Cluster",
                Description = "Monitor de 27 pulgadas para dashboards.",
                Price = 280m,
                Stock = 20
            });
    }
}
