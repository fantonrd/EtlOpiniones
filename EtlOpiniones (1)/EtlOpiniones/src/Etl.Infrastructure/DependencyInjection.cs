using Etl.Application.Abstractions;
using Etl.Infrastructure.Extractors;
using Etl.Infrastructure.Options;
using Etl.Infrastructure.Staging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Etl.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<CsvSourceOptions>(config.GetSection(CsvSourceOptions.SectionName));
        services.Configure<DatabaseSourceOptions>(config.GetSection(DatabaseSourceOptions.SectionName));
        services.Configure<ApiSourceOptions>(config.GetSection(ApiSourceOptions.SectionName));

        services.AddSingleton<IStagingWriter, JsonLinesStagingWriter>();

        // ── Para agregar una fuente nueva: crear la clase IExtractor + registrarla aquí. Nada más cambia. ──
        services.AddTransient<IExtractor, CsvExtractor>();
        services.AddTransient<IExtractor, DatabaseExtractor>();

        services.AddHttpClient<ApiExtractor>((sp, client) =>
            {
                var o = sp.GetRequiredService<IOptions<ApiSourceOptions>>().Value;
                if (!string.IsNullOrWhiteSpace(o.BaseUrl))
                    client.BaseAddress = new Uri(o.BaseUrl.TrimEnd('/') + "/");
                if (!string.IsNullOrWhiteSpace(o.ApiKey))
                    client.DefaultRequestHeaders.Add(o.ApiKeyHeader, o.ApiKey);
            })
            .AddStandardResilienceHandler(); // reintentos con backoff, circuit breaker y timeouts
        services.AddTransient<IExtractor>(sp => sp.GetRequiredService<ApiExtractor>());

        return services;
    }
}
