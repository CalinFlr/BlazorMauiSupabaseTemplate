using AppName.Application;
using AppName.Application.Abstractions;
using AppName.Infrastructure;
using AppName.Maui.Services;
using AppName.UI.Pages.Home;
using AppName.UI.Services;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Configuration;
using System.Reflection;
using System.Runtime.Versioning;

namespace AppName.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

#pragma warning disable CA1416
        builder.Services.AddMauiBlazorWebView();
#pragma warning restore CA1416

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        // Configuration — load from embedded appsettings.json
        var assembly = Assembly.GetExecutingAssembly();
        using var appSettingsStream = assembly.GetManifestResourceStream("AppName.Maui.appsettings.json");
        if (appSettingsStream is not null)
        {
            var config = new ConfigurationBuilder()
                .AddJsonStream(appSettingsStream)
                .Build();
            builder.Configuration.AddConfiguration(config);
        }

        var configuration = builder.Configuration;

        // Architecture layers
        builder.Services
            .AddApplication()
            .AddInfrastructure(configuration);

        // Auth state provider
        builder.Services.AddAuthorizationCore();
        builder.Services.AddScoped<CustomAuthStateProvider>();
        builder.Services.AddScoped<Microsoft.AspNetCore.Components.Authorization.AuthenticationStateProvider>(
            sp => sp.GetRequiredService<CustomAuthStateProvider>());

        // Current user provider (shared UI service)
        builder.Services.AddScoped<CurrentUserProvider>();
        builder.Services.AddScoped<ICurrentUserProvider>(sp => sp.GetRequiredService<CurrentUserProvider>());

        // Platform services (MAUI implementations)
        builder.Services.AddScoped<IAuthService, MauiAuthService>();
        builder.Services.AddScoped<ISecureStorageService, MauiSecureStorageService>();
        builder.Services.AddSingleton<IConnectivityService, MauiConnectivityService>();

        // Localization
        builder.Services.AddLocalization();
        builder.Services.AddScoped<LocalizationService>();

        // UI services
        builder.Services.AddSingleton<ToastService>();
        builder.Services.AddSingleton<ThemeService>();

        // ViewModels
        builder.Services.AddTransient<HomeViewModel>();

        return builder.Build();
    }
}
