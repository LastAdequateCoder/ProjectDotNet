using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using OrderService.Models;

namespace OrderService.Services
{
    public class ProductApiClient
    {
        private readonly HttpClient _httpClient;
        public ProductApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ProductDto?> GetProductAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<ProductDto>($"http://localhost:5215/api/products/{id}");
        }

        public async Task<bool> DecreaseProductAmountAsync(int productId, int quantity)
        {
            var response = await _httpClient.PostAsJsonAsync(
                $"http://localhost:5215/api/products/{productId}/decrease",
                new { Quantity = quantity }
            );
            return response.IsSuccessStatusCode;
        }
    }
}
