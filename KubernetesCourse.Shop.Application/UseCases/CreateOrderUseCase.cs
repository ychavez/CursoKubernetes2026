using KubernetesCourse.Shop.Application.Abstractions;
using KubernetesCourse.Shop.Application.Dtos;
using KubernetesCourse.Shop.Domain.Entities;

namespace KubernetesCourse.Shop.Application.UseCases;

public sealed class CreateOrderUseCase(
    IProductRepository productRepository,
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<OrderDto> ExecuteAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName))
        {
            throw new ArgumentException("El nombre del cliente es requerido.", nameof(request.CustomerName));
        }

        if (request.Items is null || request.Items.Count == 0)
        {
            throw new ArgumentException("La orden debe tener al menos un producto.", nameof(request.Items));
        }

        var order = new Order(request.CustomerName);

        foreach (var item in request.Items)
        {
            if (item.ProductId == Guid.Empty)
            {
                throw new ArgumentException("Cada item debe tener un producto valido.", nameof(request.Items));
            }

            if (item.Quantity <= 0)
            {
                throw new ArgumentException("La cantidad debe ser mayor a cero.", nameof(request.Items));
            }

            var product = await productRepository.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null)
            {
                throw new InvalidOperationException($"El producto {item.ProductId} no existe.");
            }

            order.AddItem(product, item.Quantity);
        }

        await orderRepository.AddAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return order.ToDto();
    }
}
