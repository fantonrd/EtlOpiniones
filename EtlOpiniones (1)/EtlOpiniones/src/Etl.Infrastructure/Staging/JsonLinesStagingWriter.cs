using System.Text;
using System.Text.Json;
using Etl.Application.Abstractions;
using Etl.Application.Models;
using Etl.Application.Options;
using Etl.Domain.Entities;
using Microsoft.Extensions.Options;

namespace Etl.Infrastructure.Staging;

/// <summary>
/// Persiste cada extracción como archivo JSON Lines (1 registro por línea) en la carpeta staging.
/// Escribe a un .tmp y renombra al final: la etapa T nunca lee un archivo a medio escribir.
/// </summary>
public sealed class JsonLinesStagingWriter(IOptions<EtlOptions> options) : IStagingWriter
{
    private readonly EtlOptions _o = options.Value;

    public async Task<StagingOutput> WriteAsync(
        string sourceName, string runId, IAsyncEnumerable<RawRecord> records, CancellationToken ct)
    {
        Directory.CreateDirectory(_o.StagingPath);
        var finalPath = Path.Combine(_o.StagingPath, $"{sourceName}_{runId}.jsonl");
        var tempPath = finalPath + ".tmp";
        long count = 0;

        try
        {
            await using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true))
            await using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
            {
                await foreach (var record in records.WithCancellation(ct))
                {
                    await writer.WriteLineAsync(JsonSerializer.Serialize(record));
                    count++;
                }
            }

            File.Move(tempPath, finalPath, overwrite: true);
            return new StagingOutput(finalPath, count);
        }
        catch
        {
            if (File.Exists(tempPath)) File.Delete(tempPath);
            throw;
        }
    }
}
