using Etl.Application.Options;
using Etl.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Etl.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<EtlOptions>().Bind(config.GetSection(EtlOptions.SectionName));
        services.AddScoped<ExtractionOrchestrator>();
        return services;
    }
}
