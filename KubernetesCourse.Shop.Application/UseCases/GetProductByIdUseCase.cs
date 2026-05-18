using KubernetesCourse.Shop.Application.Abstractions;
using KubernetesCourse.Shop.Application.Dtos;

namespace KubernetesCourse.Shop.Application.UseCases;

public sealed class GetProductByIdUseCase(IProductRepository productRepository)
{
    public async Task<ProductDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        return product?.ToDto();
    }
}
