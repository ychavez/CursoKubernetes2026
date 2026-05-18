namespace KubernetesCourse.Shop.Application.Dtos;

public sealed record CreateOrderRequest(
    string CustomerName,
    IReadOnlyList<CreateOrderItemRequest> Items);

public sealed record CreateOrderItemRequest(
    Guid ProductId,
    int Quantity);

public sealed record OrderDto(
    Guid Id,
    DateTime CreatedAt,
    string CustomerName,
    IReadOnlyList<OrderItemDto> Items,
    decimal Total);

public sealed record OrderItemDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal);
