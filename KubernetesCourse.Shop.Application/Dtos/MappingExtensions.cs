using KubernetesCourse.Shop.Domain.Entities;

namespace KubernetesCourse.Shop.Application.Dtos;

internal static class MappingExtensions
{
    public static ProductDto ToDto(this Product product)
    {
        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock);
    }

    public static OrderDto ToDto(this Order order)
    {
        return new OrderDto(
            order.Id,
            order.CreatedAt,
            order.CustomerName,
            order.Items.Select(item => item.ToDto()).ToList(),
            order.Total);
    }

    private static OrderItemDto ToDto(this OrderItem item)
    {
        return new OrderItemDto(
            item.Id,
            item.ProductId,
            item.ProductName,
            item.Quantity,
            item.UnitPrice,
            item.Subtotal);
    }
}
