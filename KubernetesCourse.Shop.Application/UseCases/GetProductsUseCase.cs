using KubernetesCourse.Shop.Application.Abstractions;
using KubernetesCourse.Shop.Application.Dtos;

namespace KubernetesCourse.Shop.Application.UseCases;

public sealed class GetProductsUseCase(IProductRepository productRepository)
{
    public async Task<IReadOnlyList<ProductDto>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var products = await productRepository.GetAllAsync(cancellationToken);
        return products.Select(product => product.ToDto()).ToList();
    }
}
