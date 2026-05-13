using DemoStation.Core;
using System.Net.Http.Json;

namespace DemoStation.Client.Service
{
    public class GasStationsService
    {
        private readonly HttpClient _httpClient;
        public GasStationsService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<GasStations>?> GetGasStations() =>
        
           await _httpClient.GetFromJsonAsync<List<GasStations>>("api/GasStations");
        public async Task<GasStations?> GetGasStationByIdAsync(int id) =>
            await _httpClient.GetFromJsonAsync<GasStations>($"api/GasStations/{id}");
        public async Task<GasStations?> CreateGasStationAsync(GasStations gasStation)
        {
            var response = await _httpClient.PostAsJsonAsync("api/GasStations", gasStation);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<GasStations>();
        }
        public async Task<GasStations?> UpdateGasStationAsync(GasStations gasStation)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/GasStations/{gasStation.Id}", gasStation);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<GasStations>();
        }
        public async Task<bool> DeleteGasStationAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/GasStations/{id}");
            response.EnsureSuccessStatusCode();
            return response.IsSuccessStatusCode;
        }
        public async Task<List<GasStations>?> SearchGasStationsAsync(string searchTerm) =>
            await _httpClient.GetFromJsonAsync<List<GasStations>>($"api/GasStations/Search?query={searchTerm}");

    }
}
