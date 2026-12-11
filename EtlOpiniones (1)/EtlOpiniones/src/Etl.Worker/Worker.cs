using Etl.Application.Options;
using Etl.Application.Services;
using Microsoft.Extensions.Options;

namespace Etl.Worker;

public sealed class Worker(
    IServiceScopeFactory scopeFactory,
    IOptions<EtlOptions> options,
    IHostApplicationLifetime lifetime,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var etl = options.Value;
        var interval = TimeSpan.FromMinutes(Math.Max(1, etl.IntervalMinutes));
        using var timer = new PeriodicTimer(interval);

        logger.LogInformation("Worker ETL iniciado. Intervalo: {Interval}. RunOnce: {RunOnce}", interval, etl.RunOnce);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Un scope por ciclo: HttpClient/extractores se resuelven limpios en cada ejecución.
                using var scope = scopeFactory.CreateScope();
                var orchestrator = scope.ServiceProvider.GetRequiredService<ExtractionOrchestrator>();
                await orchestrator.RunAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error inesperado en el ciclo ETL; se reintentará en el próximo intervalo");
            }

            if (etl.RunOnce)
            {
                lifetime.StopApplication();
                break;
            }

            try
            {
                if (!await timer.WaitForNextTickAsync(stoppingToken)) break;
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        logger.LogInformation("Worker ETL detenido");
    }
}
