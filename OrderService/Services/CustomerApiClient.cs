using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using OrderService.Models;

namespace OrderService.Services
{
    public class CustomerApiClient
    {
        private readonly HttpClient _httpClient;
        public CustomerApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CustomerDto?> GetCustomerAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<CustomerDto>(
                $"http://localhost:5107/api/customers/{id}");
        }

        public async Task AddCustomerAsync(CustomerDto customer)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "http://localhost:5107/api/customers", customer);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateCustomerAsync(CustomerDto customer)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"http://localhost:5107/api/customers/{customer.Id}", customer);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteCustomerAsync(int id)
        {
            var response = await _httpClient.DeleteAsync(
                $"http://localhost:5107/api/customers/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
