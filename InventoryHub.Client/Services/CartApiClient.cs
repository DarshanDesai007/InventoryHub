using System.Net.Http.Json;
using InventoryHub.Shared;

namespace InventoryHub.Client.Services
{
    public class CartApiClient
    {
        private readonly HttpClient _httpClient;

        public event Action? OnChange;

        public CartApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CartSummaryDto> GetCartAsync()
        {
            return await _httpClient.GetFromJsonAsync<CartSummaryDto>("api/cart") ?? new CartSummaryDto();
        }

        public async Task<CartSummaryDto> AddToCartAsync(CartItemDto item)
        {
            var response = await _httpClient.PostAsJsonAsync("api/cart", item);
            var cart = await response.Content.ReadFromJsonAsync<CartSummaryDto>();
            NotifyStateChanged();
            return cart ?? new CartSummaryDto();
        }

        public async Task<CartSummaryDto> UpdateQuantityAsync(CartItemDto item)
        {
            var response = await _httpClient.PutAsJsonAsync("api/cart", item);
            var cart = await response.Content.ReadFromJsonAsync<CartSummaryDto>();
            NotifyStateChanged();
            return cart ?? new CartSummaryDto();
        }

        public async Task<CartSummaryDto> ClearCartAsync()
        {
            var response = await _httpClient.DeleteAsync("api/cart");
            var cart = await response.Content.ReadFromJsonAsync<CartSummaryDto>();
            NotifyStateChanged();
            return cart ?? new CartSummaryDto();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
