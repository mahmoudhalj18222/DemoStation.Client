using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;

namespace DemoStation.Client.Data
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly ILocalStorageService _localStorage;
        private readonly HttpClient _httpClient;

        public CustomAuthenticationStateProvider(ILocalStorageService localStorage, HttpClient httpClient)
        {
            _localStorage = localStorage;
            _httpClient = httpClient;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");

            if (string.IsNullOrWhiteSpace(token))
            {
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", token);

            var claims = ParseClaimsFromJwt(token);
            var identity = new ClaimsIdentity(claims, "jwt");
            var user = new ClaimsPrincipal(identity);

            return new AuthenticationState(user);
        }

        public void NotifyUserAuthentication(string token)
        {
            var claims = ParseClaimsFromJwt(token);
            var identity = new ClaimsIdentity(claims, "jwt");
            var user = new ClaimsPrincipal(identity);

            var authState = Task.FromResult(new AuthenticationState(user));
            NotifyAuthenticationStateChanged(authState);
        }

        public void NotifyUserLogout()
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;
            var anonymousUser = new ClaimsPrincipal(new ClaimsIdentity());
            var authState = Task.FromResult(new AuthenticationState(anonymousUser));
            NotifyAuthenticationStateChanged(authState);
        }

        private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
        {
            var claims = new List<Claim>();

            try
            {
                var payload = jwt.Split('.')[1];
                var jsonBytes = ParseBase64WithoutPadding(payload);
                var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);

                if (keyValuePairs != null)
                {
                    foreach (var kvp in keyValuePairs)
                    {
                        // معالجة خاصة للـ Role عندما يكون Array
                        if (kvp.Key == "role" || kvp.Key == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role")
                        {
                            // التحقق إذا كانت القيمة Array
                            if (kvp.Value is JsonElement element)
                            {
                                if (element.ValueKind == JsonValueKind.Array)
                                {
                                    // معالجة Array من الـ Roles
                                    foreach (var item in element.EnumerateArray())
                                    {
                                        var roleValue = item.GetString();
                                        if (!string.IsNullOrEmpty(roleValue))
                                        {
                                            claims.Add(new Claim(ClaimTypes.Role, roleValue));
                                            claims.Add(new Claim("role", roleValue));
                                        }
                                    }
                                }
                                else if (element.ValueKind == JsonValueKind.String)
                                {
                                    // معالجة String عادية
                                    var roleValue = element.GetString();
                                    if (!string.IsNullOrEmpty(roleValue))
                                    {
                                        claims.Add(new Claim(ClaimTypes.Role, roleValue));
                                        claims.Add(new Claim("role", roleValue));
                                    }
                                }
                            }
                            else if (kvp.Value is string roleString)
                            {
                                claims.Add(new Claim(ClaimTypes.Role, roleString));
                                claims.Add(new Claim("role", roleString));
                            }
                        }
                        else if (kvp.Key == "unique_name")
                        {
                            var nameValue = kvp.Value.ToString();
                            claims.Add(new Claim(ClaimTypes.Name, nameValue!));
                            claims.Add(new Claim("name", nameValue!));
                        }
                        else if (kvp.Key == "nameid")
                        {
                            claims.Add(new Claim(ClaimTypes.NameIdentifier, kvp.Value.ToString()!));
                        }
                        else
                        {
                            claims.Add(new Claim(kvp.Key, kvp.Value.ToString()!));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing JWT: {ex.Message}");
            }

            return claims;
        }

        private byte[] ParseBase64WithoutPadding(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return Convert.FromBase64String(base64);
        }
    }
}