using DemoStation.Core;
using System.Net.Http.Json;
namespace DemoStation.Client.Service
{
    public class ItemServices
    {
        private readonly HttpClient httpClient;
        public ItemServices(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }
        public async Task<List<Item>?> GetItemsAsync() =>
            await httpClient.GetFromJsonAsync<List<Item>>("api/Items");

        public async Task<Item?> GetItemsByIdAsync(int id) =>
            await httpClient.GetFromJsonAsync<Item>($"api/Items/{id}");

        public async Task<Item?> AddItemAsync(Item item)
        {
           var response = await httpClient.PostAsJsonAsync("api/Items", item);
           response.EnsureSuccessStatusCode();
           return await response.Content.ReadFromJsonAsync<Item>();
        }
        public async Task<Item?> UpdateItemAsync(Item item)
        {
            var response = await httpClient.PutAsJsonAsync($"api/Items/{item.Id}", item);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Item>();
        }
        public async Task<bool> DeleteItemAsync(int id)
        {
            var response = await httpClient.DeleteAsync($"api/Items/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<Item>?> SearchItemsAsync(string searchTerm) =>
            await httpClient.GetFromJsonAsync<List<Item>>($"api/Items/Search?query={searchTerm}");

    }
}
