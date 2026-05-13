using System.Net.Http.Json;
using DemoStation.Core;
namespace DemoStation.Client.Service
{
    public class WorkshopService
    {
        private readonly HttpClient httpClient;
        public WorkshopService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }
        public async Task<List<Workshop>?> GetWorkshopsAsync() =>
            await httpClient.GetFromJsonAsync<List<Workshop>>("api/Workshops");

        public async Task<Workshop?> GetWorkshopAsyncByID(int id) =>
            await httpClient.GetFromJsonAsync<Workshop>($"api/Workshops/{id}");

        public async Task<Workshop?> AddWorkshopAsync(Workshop workshop)
        {
            var response = await httpClient.PostAsJsonAsync("api/Workshops", workshop);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Workshop>();

        }
        public async Task<Workshop?> UpdateWorkshopAsync(Workshop workshop)
        {
            var response = await httpClient.PutAsJsonAsync($"api/Workshops/{workshop.Id}", workshop);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Workshop>();

        }
        public async Task<bool> DeleteWorkshopAsync(int id)
        {
            var response = await httpClient.DeleteAsync($"api/Workshops/{id}");
            response.EnsureSuccessStatusCode();
            return response.IsSuccessStatusCode;
        }
        public async Task<List<Workshop>?> SearchWorkshopsAsync(string searchTerm) =>
            await httpClient.GetFromJsonAsync<List<Workshop>>($"api/Workshops/Search?query={searchTerm}");
    }
}
