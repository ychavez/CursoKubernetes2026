using System.Net.Http.Json;
using KubernetesCourse.Shop.Blazor.Models;

namespace KubernetesCourse.Shop.Blazor.Services;

public sealed class ShopApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<ProductModel>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<ProductModel>>("api/products", cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<OrderModel>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<OrderModel>>("api/orders", cancellationToken) ?? [];
    }

    public async Task<OrderModel> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("api/orders", request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(await ReadErrorAsync(response, cancellationToken));
        }

        var order = await response.Content.ReadFromJsonAsync<OrderModel>(cancellationToken);
        return order ?? throw new InvalidOperationException("La API no devolvio la orden creada.");
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            var problem = await response.Content.ReadFromJsonAsync<ApiProblem>(cancellationToken);
            if (!string.IsNullOrWhiteSpace(problem?.Detail))
            {
                return problem.Detail;
            }
        }
        catch
        {
            // Si la API no responde ProblemDetails, mostramos el texto original.
        }

        var text = await response.Content.ReadAsStringAsync(cancellationToken);
        return string.IsNullOrWhiteSpace(text)
            ? $"La API respondio con HTTP {(int)response.StatusCode}."
            : text;
    }

    private sealed record ApiProblem(string? Title, string? Detail, int? Status);
}
