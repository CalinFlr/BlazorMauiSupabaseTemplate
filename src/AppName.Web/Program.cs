using AppName.Application;
using AppName.Application.Abstractions;
using AppName.Infrastructure;
using AppName.UI.Pages.Home;
using AppName.UI.Services;
using AppName.Web.Services;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<AppName.UI.Routes>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var config = builder.Configuration;

// Architecture layers
builder.Services
    .AddApplication()
    .AddInfrastructure(config);

// Auth state provider
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(
    sp => sp.GetRequiredService<CustomAuthStateProvider>());

// Current user provider (shared UI service)
builder.Services.AddScoped<CurrentUserProvider>();
builder.Services.AddScoped<ICurrentUserProvider>(sp => sp.GetRequiredService<CurrentUserProvider>());

// Blazored.LocalStorage (required by WebSecureStorageService)
builder.Services.AddBlazoredLocalStorage();

// Platform services (Web implementations)
builder.Services.AddScoped<IAuthService, WebAuthService>();
builder.Services.AddScoped<ISecureStorageService, WebSecureStorageService>();
builder.Services.AddSingleton<IConnectivityService, WebConnectivityService>();

// Localization
builder.Services.AddLocalization();
builder.Services.AddScoped<LocalizationService>();

// UI services
builder.Services.AddSingleton<ToastService>();
builder.Services.AddSingleton<ThemeService>();

// ViewModels
builder.Services.AddTransient<HomeViewModel>();

await builder.Build().RunAsync();
