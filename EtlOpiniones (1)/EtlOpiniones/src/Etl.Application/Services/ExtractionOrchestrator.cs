using System.Collections.Concurrent;
using System.Diagnostics;
using Etl.Application.Abstractions;
using Etl.Application.Models;
using Etl.Application.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Etl.Application.Services;

/// <summary>
/// Caso de uso "Extraer": ejecuta en paralelo todos los IExtractor habilitados,
/// escribe cada resultado en staging y aísla los fallos por fuente.
/// </summary>
public sealed class ExtractionOrchestrator(
    IEnumerable<IExtractor> extractors,
    IStagingWriter stagingWriter,
    IOptions<EtlOptions> options,
    ILogger<ExtractionOrchestrator> logger)
{
    public async Task<IReadOnlyList<SourceResult>> RunAsync(CancellationToken ct)
    {
        var runId = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var active = extractors.Where(e => e.IsEnabled).ToList();
        var results = new ConcurrentBag<SourceResult>();
        var total = Stopwatch.StartNew();

        logger.LogInformation("Inicio de extracción {RunId}. Fuentes activas: {Sources}",
            runId, string.Join(", ", active.Select(e => e.Name)));

        await Parallel.ForEachAsync(
            active,
            new ParallelOptions
            {
                MaxDegreeOfParallelism = Math.Max(1, options.Value.MaxDegreeOfParallelism),
                CancellationToken = ct
            },
            async (extractor, token) => results.Add(await RunSourceAsync(extractor, runId, token)));

        total.Stop();
        var list = results.OrderBy(r => r.Source).ToList();

        logger.LogInformation(
            "Extracción {RunId} finalizada en {Elapsed} ms. Registros: {Total}. Fuentes OK: {Ok}/{Count}",
            runId, total.ElapsedMilliseconds, list.Sum(r => r.Records), list.Count(r => r.Success), list.Count);

        return list;
    }

    private async Task<SourceResult> RunSourceAsync(IExtractor extractor, string runId, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            logger.LogInformation("[{Source}] Extrayendo...", extractor.Name);
            var output = await stagingWriter.WriteAsync(
                extractor.Name, runId, extractor.ExtractAsync(ct), ct);
            sw.Stop();

            logger.LogInformation("[{Source}] OK: {Count} registros en {Elapsed} ms -> {File}",
                extractor.Name, output.RecordCount, sw.ElapsedMilliseconds, output.FilePath);

            return new SourceResult(extractor.Name, true, output.RecordCount, sw.Elapsed, output.FilePath, null);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw; // apagado ordenado del servicio
        }
        catch (Exception ex)
        {
            // Un fallo en una fuente NO detiene a las demás.
            sw.Stop();
            logger.LogError(ex, "[{Source}] Falló la extracción tras {Elapsed} ms", extractor.Name, sw.ElapsedMilliseconds);
            return new SourceResult(extractor.Name, false, 0, sw.Elapsed, null, ex.Message);
        }
    }
}
