using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using Etl.Application.Abstractions;
using Etl.Domain.Entities;
using Etl.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Etl.Infrastructure.Extractors;

/// <summary>Lee encuestas internas desde un archivo CSV usando CsvHelper (streaming).</summary>
public sealed class CsvExtractor(IOptions<CsvSourceOptions> options, ILogger<CsvExtractor> logger) : IExtractor
{
    private readonly CsvSourceOptions _o = options.Value;

    public string Name => "csv";
    public bool IsEnabled => _o.Enabled;

    public async IAsyncEnumerable<RawRecord> ExtractAsync([EnumeratorCancellation] CancellationToken ct)
    {
        if (!File.Exists(_o.Path))
            throw new FileNotFoundException($"No se encontró el archivo CSV configurado: {_o.Path}");

        long malformed = 0, invalid = 0, valid = 0;

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = _o.Delimiter,
            HasHeaderRecord = true,
            MissingFieldFound = null,
            HeaderValidated = null,
            BadDataFound = _ => malformed++,
            // false = no lanzar excepción: se omite la fila con error de conversión y se continúa
            ReadingExceptionOccurred = args =>
            {
                invalid++;
                logger.LogWarning("[csv] Fila {Row} omitida por error de conversión: {Message}",
                    args.Exception.Context?.Parser?.Row, args.Exception.InnerException?.Message ?? args.Exception.Message);
                return false;
            }
        };

        using var reader = new StreamReader(_o.Path, Encoding.UTF8);
        using var csv = new CsvReader(reader, config);
        var extractedAt = DateTime.UtcNow;

        await foreach (var row in csv.GetRecordsAsync<SurveyCsvRow>(ct))
        {
            if (string.IsNullOrWhiteSpace(row.Comment) || string.IsNullOrWhiteSpace(row.Id))
            {
                invalid++;
                continue;
            }

            valid++;
            yield return new RawRecord(
                Source: Name,
                ExternalId: row.Id.Trim(),
                Author: row.Customer?.Trim(),
                Text: row.Comment.Trim(),
                Rating: row.Score,
                OccurredAtUtc: row.Date?.ToUniversalTime(),
                ExtractedAtUtc: extractedAt);
        }

        logger.LogInformation("[csv] Validación: {Valid} válidas, {Invalid} inválidas, {Malformed} con formato incorrecto",
            valid, invalid, malformed);
    }

    private sealed class SurveyCsvRow
    {
        [Name("id_encuesta")] public string? Id { get; set; }
        [Name("cliente")] public string? Customer { get; set; }
        [Name("comentario")] public string? Comment { get; set; }
        [Name("puntuacion")] public int? Score { get; set; }
        [Name("fecha")] public DateTime? Date { get; set; }
    }
}
