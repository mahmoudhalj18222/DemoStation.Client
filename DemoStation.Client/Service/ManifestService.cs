using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using DemoStation.Core;

namespace DemoStation.Client.Service
{
    public class ManifestService
    {
        private readonly HttpClient _httpClient;

        public ManifestService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Manifest>?> GetManifestsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Manifest>>("api/Manifests");
        }

        public async Task<Manifest?> GetManifestByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Manifest>($"api/Manifests/{id}");
        }

        public async Task<Manifest?> CreateManifestAsync(Manifest manifest)
        {
            // 1. Clean navigation properties
            manifest.Workshop = null;
            manifest.Representative = null;
            manifest.Item = null;

            var response = await _httpClient.PostAsJsonAsync("api/Manifests", manifest);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Manifest>();
            }

            // 2. Handle errors مع رسائل واضحة
            var errorContent = await response.Content.ReadAsStringAsync();
            switch ((int)response.StatusCode)
            {
                case 400:
                    throw new InvalidOperationException($"بيانات غير صالحة: {errorContent}");
                case 409:
                    throw new InvalidOperationException("QR البيان مكرر! يجب أن يكون فريداً.");
                case 404:
                    throw new InvalidOperationException("الخدمة غير موجودة.");
                default:
                    throw new InvalidOperationException($"خطأ الخادم: {response.StatusCode} - {errorContent}");
            }
        }

        public async Task<Manifest?> UpdateManifestAsync(Manifest manifest)
        {
            // Clean up navigation properties before sending to avoid circular references or large payloads
            manifest.Workshop = null;
            manifest.Representative = null;
            manifest.Item = null;

            var response = await _httpClient.PutAsJsonAsync($"api/Manifests/{manifest.Id}", manifest);
            response.EnsureSuccessStatusCode();

            if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
            {
                return manifest;
            }
            return await response.Content.ReadFromJsonAsync<Manifest>();
        }

        public async Task DeleteManifestAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Manifests/{id}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<Manifest?> GetLastManifestAsync()
        {
            return await _httpClient.GetFromJsonAsync<Manifest>("api/Manifests/Last");
        }

        public async Task<List<Manifest>?> SearchManifestsAsync(string query)
        {
            return await _httpClient.GetFromJsonAsync<List<Manifest>>($"api/Manifests/Search/{query}");
        }

        public async Task<List<Manifest>?> GetManifestsByDateAsync(DateTime? startDate, DateTime? endDate)
        {
            var url = "api/Manifests/ByDate";
            var parameters = new List<string>();

            if (startDate.HasValue)
                parameters.Add($"startDate={startDate.Value:yyyy-MM-dd}");
            if (endDate.HasValue)
                parameters.Add($"endDate={endDate.Value:yyyy-MM-dd}");

            if (parameters.Count > 0)
                url += "?" + string.Join("&", parameters);

            return await _httpClient.GetFromJsonAsync<List<Manifest>>(url);
        }

        public async Task<byte[]> ExportToExcelAsync(DateTime? startDate, DateTime? endDate)
        {
            var url = "api/Manifests/Export";
            var parameters = new List<string>();
            if (startDate.HasValue) parameters.Add($"startDate={startDate.Value:yyyy-MM-dd}");
            if (endDate.HasValue) parameters.Add($"endDate={endDate.Value:yyyy-MM-dd}");
            if (parameters.Count > 0) url += "?" + string.Join("&", parameters);
            return await _httpClient.GetByteArrayAsync(url);
        }

        public async Task<List<Workshop>?> GetWorkedWorkshopsByDateAsync(DateTime? date)
        {
            var url = "api/Manifests/WorkedWorkshops";
            if (date.HasValue)
                url += $"?date={date.Value:yyyy-MM-dd}";

            return await _httpClient.GetFromJsonAsync<List<Workshop>>(url);
        }
    }
}
