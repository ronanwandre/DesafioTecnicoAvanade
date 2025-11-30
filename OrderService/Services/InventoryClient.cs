using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace OrderService.Services
{
    public class InventoryClient
    {
        private readonly HttpClient _http;

        public InventoryClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<(bool available, int quantity)> CheckAvailabilityAsync(Guid productId, int quantity)
        {
            var resp = await _http.GetAsync($"/api/products/{productId}/availability?quantity={quantity}");

            if (!resp.IsSuccessStatusCode)
                return (false, 0);

            var json = await resp.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);

            var available = doc.RootElement.GetProperty("available").GetBoolean();
            var qty = doc.RootElement.GetProperty("quantityAvailable").GetInt32();

            return (available, qty);
        }
    }
}
