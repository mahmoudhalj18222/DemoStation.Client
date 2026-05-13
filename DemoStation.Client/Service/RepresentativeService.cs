using System.Net.Http.Json;
using DemoStation.Core;
namespace DemoStation.Client.Service
{
    public class RepresentativeService
    {
        private readonly HttpClient httpClient;
        public RepresentativeService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<List<Representative>?> GetRepresentativesAsync() =>
            await httpClient.GetFromJsonAsync<List<Representative>>("api/Representatives");
        public async Task<Representative?> GetRepresentativeAsyncByID(int Id) =>
            await httpClient.GetFromJsonAsync<Representative>($"api/Representatives/{Id}");

        public async Task<Representative?> AddRepresentativeAsync(Representative representative)
        {
            var response = await httpClient.PostAsJsonAsync("api/Representatives", representative);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Representative>();
            
        }
        public async Task<Representative?> UpdateRepresentativeAsync(Representative representative)
        {
            var response = await httpClient.PutAsJsonAsync($"api/Representatives/{representative.Id}", representative);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Representative>();
            
        }
        public async Task<bool> DeleteRepresentativeAsync(int Id)
        {
            var response = await httpClient.DeleteAsync($"api/Representatives/{Id}");
            return response.IsSuccessStatusCode;
        }
        public async Task<List<Representative>?> SearchRepresentativesAsync(string searchTerm)
        {
            return await httpClient.GetFromJsonAsync<List<Representative>>($"api/Representatives/search?query={searchTerm}");
            
        }
     }
}
