
using System.Net;
using System.Net.Http.Json;
using OrderService.API.DTOs;

namespace OrderService.API.Clients;

public class ProductServiceClient
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ProductServiceClient(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<ProductServiceResponse?> GetProductByIdAsync(int productId)
    {
        var httpClient = _httpClientFactory.CreateClient("ProductService");

        var response = await httpClient.GetAsync(
            $"api/products/{productId}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ProductServiceResponse>();
    }
}
