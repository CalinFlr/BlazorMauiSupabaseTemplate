using AppName.Application.Abstractions;
using AppName.Infrastructure.Services;
using AppName.Infrastructure.Supabase;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Serilog;

namespace AppName.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration config)
    {
        // Logging — Serilog
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(config)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .CreateLogger();

        services.AddLogging(lb => lb.ClearProviders().AddSerilog(dispose: true));

        // Supabase options — validate at startup
        services.Configure<SupabaseOptions>(config.GetSection(SupabaseOptions.SectionName));
        services.AddOptions<SupabaseOptions>()
            .BindConfiguration(SupabaseOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Supabase client — initialized once as singleton
        services.AddSingleton<global::Supabase.Client>(sp =>
        {
            var opts = sp.GetRequiredService<IOptions<SupabaseOptions>>().Value;

            if (string.IsNullOrWhiteSpace(opts.Url) || string.IsNullOrWhiteSpace(opts.AnonKey))
            {
                throw new InvalidOperationException(
                    "Supabase:Url and Supabase:AnonKey must be configured. Copy appsettings.example.json.");
            }

            var client = new global::Supabase.Client(opts.Url, opts.AnonKey, new global::Supabase.SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = false,
            });

            client.InitializeAsync().GetAwaiter().GetResult();
            return client;
        });

        // Services
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddSingleton<ICacheInvalidator, MemoryCacheInvalidator>();

        // HttpClient with standard resilience (retry + circuit breaker)
        services.ConfigureHttpClientDefaults(b =>
            b.AddStandardResilienceHandler());

        // Edge functions can run several minutes; opt out of standard resilience and bump timeout.
#pragma warning disable EXTEXP0001
        services.AddHttpClient("supabase-edge")
            .RemoveAllResilienceHandlers()
            .ConfigureHttpClient(c => c.Timeout = TimeSpan.FromMinutes(3));
#pragma warning restore EXTEXP0001

        // Edge clients — Invoker (AsSelf) and any domain edge clients (AsSelfWithInterfaces).
        services.Scan(scan => scan
            .FromAssemblyOf<SupabaseOptions>()
            .AddClasses(c => c.Where(t =>
                t.Namespace is not null &&
                t.Namespace.StartsWith("AppName.Infrastructure.Supabase.EdgeClients", StringComparison.Ordinal)))
            .AsSelfWithInterfaces()
            .WithScopedLifetime());

        // Data services — auto-scan all classes in DataServices namespace
        services.Scan(scan => scan
            .FromAssemblyOf<SupabaseOptions>()
            .AddClasses(c => c.InNamespaces("AppName.Infrastructure.Supabase.DataServices"))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        return services;
    }
}
