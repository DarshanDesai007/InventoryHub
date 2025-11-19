using System.Net.Http.Json;
using InventoryHub.Shared;

namespace InventoryHub.Client.Services
{
    public class ProductsApiClient
    {
        private readonly HttpClient _httpClient;

        public ProductsApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ProductDto>> GetProductsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ProductDto>>("api/products") ?? new List<ProductDto>();
        }
    }
}
