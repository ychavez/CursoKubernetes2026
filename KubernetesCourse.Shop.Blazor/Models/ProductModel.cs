namespace KubernetesCourse.Shop.Blazor.Models;

public sealed record ProductModel(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int Stock);
