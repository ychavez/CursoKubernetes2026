namespace KubernetesCourse.Shop.Blazor.Models;

public sealed record CreateOrderRequest(
    string CustomerName,
    IReadOnlyList<CreateOrderItemRequest> Items);

public sealed record CreateOrderItemRequest(
    Guid ProductId,
    int Quantity);

public sealed record OrderModel(
    Guid Id,
    DateTime CreatedAt,
    string CustomerName,
    IReadOnlyList<OrderItemModel> Items,
    decimal Total);

public sealed record OrderItemModel(
    Guid Id,
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal);
