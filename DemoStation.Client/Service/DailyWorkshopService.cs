using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using DemoStation.Core;

namespace DemoStation.Client.Service
{
    public class DailyWorkshopService
    {
        private readonly HttpClient _httpClient;

        public DailyWorkshopService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<DailyWorkshop>?> GetDailyWorkshopsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<DailyWorkshop>>("api/DailyWorkshops");
        }

        public async Task<DailyWorkshop?> GetDailyWorkshopByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<DailyWorkshop>($"api/DailyWorkshops/{id}");
        }

        public async Task<List<DailyWorkshop>?> GetDailyWorkshopsByDateAsync(DateTime workDate)
        {
            var url = $"api/DailyWorkshops/ByDate?date={workDate:yyyy-MM-dd}";
            return await _httpClient.GetFromJsonAsync<List<DailyWorkshop>>(url);
        }

        public async Task<DailyWorkshop?> CreateDailyWorkshopAsync(DailyWorkshop dailyWorkshop)
        {
            dailyWorkshop.Workshop = null;

            var response = await _httpClient.PostAsJsonAsync("api/DailyWorkshops", dailyWorkshop);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<DailyWorkshop>();
        }

        public async Task<DailyWorkshop?> UpdateDailyWorkshopAsync(DailyWorkshop dailyWorkshop)
        {
            dailyWorkshop.Workshop = null;

            var response = await _httpClient.PutAsJsonAsync($"api/DailyWorkshops/{dailyWorkshop.Id}", dailyWorkshop);
            response.EnsureSuccessStatusCode();

            if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                return dailyWorkshop;

            return await response.Content.ReadFromJsonAsync<DailyWorkshop>();
        }

        public async Task DeleteDailyWorkshopAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/DailyWorkshops/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
