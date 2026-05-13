using Blazored.LocalStorage;
using DemoStation.Core;
using System.Net.Http.Json;
using System.Text.Json;

namespace DemoStation.Client.Service
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;

        public AuthService(HttpClient httpClient, ILocalStorageService localStorage)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
        }

        public async Task<LoginResult> Login(LoginRequest loginRequest)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Auth/login", loginRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                // للتصحيح: اطبع الرد في الـ Console
                Console.WriteLine($"Response Content: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseContent, options);

                    if (loginResponse != null && !string.IsNullOrEmpty(loginResponse.Token))
                    {
                        await _localStorage.SetItemAsync("authToken", loginResponse.Token);

                        // للتصحيح: تأكد من حفظ الـ Token
                        var savedToken = await _localStorage.GetItemAsync<string>("authToken");
                        Console.WriteLine($"Token saved: {savedToken}");

                        return new LoginResult
                        {
                            Successful = true,
                            Token = loginResponse.Token,
                            User = loginResponse.User
                        };
                    }
                }

                return new LoginResult
                {
                    Successful = false,
                    Error = responseContent
                };
            }
            catch (Exception ex)
            {
                return new LoginResult
                {
                    Successful = false,
                    Error = $"Error: {ex.Message}"
                };
            }
        }

        public async Task Logout()
        {
            await _localStorage.RemoveItemAsync("authToken");
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }
    }

    public class LoginResult
    {
        public bool Successful { get; set; }
        public string? Error { get; set; }
        public string? Token { get; set; }
        public UserDto? User { get; set; }
    }
}