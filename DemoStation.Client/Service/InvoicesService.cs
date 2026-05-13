using DemoStation.Core;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace DemoStation.Client.Service
{
    public class InvoicesService
    {
        private readonly HttpClient _httpClient;

        public InvoicesService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Invoices>?> GetInvoices() =>
           await _httpClient.GetFromJsonAsync<List<Invoices>>("api/Invoices");

        public async Task<Invoices?> GetInvoiceByIdAsync(int id) =>
            await _httpClient.GetFromJsonAsync<Invoices>($"api/Invoices/{id}");

        public async Task<Invoices?> CreateInvoiceAsync(Invoices invoice)
        {
            // Clean up navigation properties before sending to avoid circular references or large payloads.
            // IMPORTANT: You need to adjust these based on your actual Invoices model.
            // For example, if Invoices has a Customer property, set invoice.Customer = null;
            // If your Invoices model has navigation properties, uncomment and adjust the following lines:
            // if (invoice.Customer != null) invoice.Customer = null;
            // if (invoice.Product != null) invoice.Product = null;

            var response = await _httpClient.PostAsJsonAsync("api/Invoices", invoice);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Invoices>();
        }

        public async Task<Invoices?> UpdateInvoiceAsync(Invoices invoice)
        {
            // Clean up navigation properties before sending to avoid circular references or large payloads.
            // IMPORTANT: You need to adjust these based on your actual Invoices model.
            // For example, if Invoices has a Customer property, set invoice.Customer = null;
            // If your Invoices model has navigation properties, uncomment and adjust the following lines:
            // if (invoice.Customer != null) invoice.Customer = null;
            // if (invoice.Product != null) invoice.Product = null;

            var response = await _httpClient.PutAsJsonAsync($"api/Invoices/{invoice.Id}", invoice);
            response.EnsureSuccessStatusCode();

            // If the controller returns 204 NoContent, ReadFromJsonAsync will throw an exception.
            // We should check the status code before attempting to read JSON.
            if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
            {
                return invoice; // Return the updated invoice if no content is returned by the API
            }
            return await response.Content.ReadFromJsonAsync<Invoices>();
        }

        public async Task DeleteInvoiceAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Invoices/{id}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<Invoices>?> SearchAsync(string query)
        {
            return await _httpClient.GetFromJsonAsync<List<Invoices>>($"api/Invoices/Search?query={query}");
        }

        public async Task<Invoices?> GetLastInvoicesAsync()
        {
            return await _httpClient.GetFromJsonAsync<Invoices>($"api/Invoices/Last");
        }

        public async Task<List<Invoices>?> GetInvoicesByDateAsync(DateTime? startDate, DateTime? endDate)
        {
            var url = $"api/Invoices/ByDate";
            var parameters = new List<string>();
            if (startDate.HasValue)
            {
                parameters.Add($"startDate={startDate:yyyy-MM-dd}");
            }
            if (endDate.HasValue)
            {
                parameters.Add($"endDate={endDate:yyyy-MM-dd}");
            }
            if (parameters.Count > 0)
            {
                url += "?" + string.Join("&", parameters);
            }
            return await _httpClient.GetFromJsonAsync<List<Invoices>>(url);
        }
        public async Task<byte[]> GetInvoicesByExportAsync(DateTime? startDate, DateTime? endDate)
        {
           var url = $"api/Invoices/Export";
            var parameters = new List<string>();
            if(startDate.HasValue)
            {
                parameters.Add($"startDate={startDate:yyyy-MM-dd}");
            }
            if(endDate.HasValue)
            {
                parameters.Add($"endDate={endDate:yyyy-MM-dd}");
            }
            if (parameters.Count > 0)
            {
                url += "?" + string.Join("&", parameters);
            }
            return await _httpClient.GetByteArrayAsync(url);
        }

        public async Task<string> GenerateUniqueCode()
        {
            Invoices? lastInvoice = await GetLastInvoicesAsync();
            int newNumber = 1;
            int currentYear = DateTime.Now.Year;

            if (lastInvoice != null && !string.IsNullOrEmpty(lastInvoice.UniqueCode))
            {
                var parts = lastInvoice.UniqueCode.Split('-');
                if (parts.Length == 3 && parts[1] == currentYear.ToString())
                {
                    if (int.TryParse(parts[2], out int lastNumber))
                    {
                        newNumber = lastNumber + 1;
                    }
                }
            }

            return $"QR-{currentYear}-{newNumber:D6}";
        }
    }
}
