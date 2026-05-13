using Blazored.LocalStorage;
using DemoStation.Client;
using DemoStation.Client.Data;
using DemoStation.Client.Service;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Security.Claims;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7163") });
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://100.107.100.80/") });
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddOptions();

builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
builder.Services.AddScoped<CustomAuthenticationStateProvider>();
builder.Services.AddScoped<AuthService>();

// تسجيل HttpClient واحد فقط مع BaseAddress الصحيح للـ API


builder.Services.AddScoped<DemoStation.Client.Service.InvoicesService>();
builder.Services.AddScoped<DemoStation.Client.Service.GasStationsService>();
builder.Services.AddScoped<DemoStation.Client.Service.PriceFuelService>();
builder.Services.AddScoped<DemoStation.Client.Service.ItemServices>();
builder.Services.AddScoped<DemoStation.Client.Service.ManifestService>();
builder.Services.AddScoped<DemoStation.Client.Service.RepresentativeService>();
builder.Services.AddScoped<DemoStation.Client.Service.WorkshopService>();
builder.Services.AddScoped<DemoStation.Client.Service.DailyWorkshopService>();

await builder.Build().RunAsync();
