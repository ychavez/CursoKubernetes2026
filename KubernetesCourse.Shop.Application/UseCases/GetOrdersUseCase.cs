using KubernetesCourse.Shop.Application.Abstractions;
using KubernetesCourse.Shop.Application.Dtos;

namespace KubernetesCourse.Shop.Application.UseCases;

public sealed class GetOrdersUseCase(IOrderRepository orderRepository)
{
    public async Task<IReadOnlyList<OrderDto>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.GetAllAsync(cancellationToken);
        return orders.Select(order => order.ToDto()).ToList();
    }
}
