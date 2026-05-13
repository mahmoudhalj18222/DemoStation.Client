using DemoStation.Core;
using System.Net.Http.Json;
namespace DemoStation.Client.Service
{
    public class PriceFuelService
    {
        public HttpClient HttpClient { get; set; }
        public PriceFuelService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<List<PriceFule>?> GetPriceFules() =>
            await HttpClient.GetFromJsonAsync<List<PriceFule>>("api/PriceFules");

        public async Task<List<PriceFule>?> SearchAsync(int idPriceFule) =>
            await HttpClient.GetFromJsonAsync<List<PriceFule>>($"api/PriceFules/{idPriceFule}");

        public async Task<PriceFule?> GetPriceFuleByIdAsync(int idPriceFule) =>
            await HttpClient.GetFromJsonAsync<PriceFule>($"api/PriceFules/{idPriceFule}");
        public async Task<PriceFule?> CreatePriceFuleAsync(PriceFule priceFule)
        {
            var response = await HttpClient.PostAsJsonAsync("api/PriceFules", priceFule);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<PriceFule>();
        }

        public async Task<PriceFule?> UpdatePriceFuleAsync(PriceFule priceFule)
        {
            var response = await HttpClient.PutAsJsonAsync($"api/PriceFules/{priceFule.Id}", priceFule);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<PriceFule>();
        }
        public async Task<bool> DeletePriceFuleAsync(int idPriceFule)
        {
            var response = await HttpClient.DeleteAsync($"api/PriceFules/{idPriceFule}");
            response.EnsureSuccessStatusCode();
            return response.IsSuccessStatusCode;
        }
        public async Task<List<PriceFule>?> SearchPriceFulesAsync(string searchTerm) =>
            await HttpClient.GetFromJsonAsync<List<PriceFule>>($"api/PriceFules/Search?query={searchTerm}");
    }
}
