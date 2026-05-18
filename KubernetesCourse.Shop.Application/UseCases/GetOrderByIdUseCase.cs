using KubernetesCourse.Shop.Application.Abstractions;
using KubernetesCourse.Shop.Application.Dtos;

namespace KubernetesCourse.Shop.Application.UseCases;

public sealed class GetOrderByIdUseCase(IOrderRepository orderRepository)
{
    public async Task<OrderDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken);
        return order?.ToDto();
    }
}
