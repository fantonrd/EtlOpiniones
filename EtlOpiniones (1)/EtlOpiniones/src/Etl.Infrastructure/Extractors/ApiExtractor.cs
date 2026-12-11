using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Etl.Application.Abstractions;
using Etl.Domain.Entities;
using Etl.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Etl.Infrastructure.Extractors;

/// <summary>
/// Consume comentarios desde una API REST paginada con un HttpClient administrado por IHttpClientFactory
/// (reintentos y timeouts los aporta el resilience handler registrado en DependencyInjection).
/// </summary>
public sealed class ApiExtractor(HttpClient http, IOptions<ApiSourceOptions> options, ILogger<ApiExtractor> logger) : IExtractor
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);
    private readonly ApiSourceOptions _o = options.Value;

    public string Name => "api";
    public bool IsEnabled => _o.Enabled;

    public async IAsyncEnumerable<RawRecord> ExtractAsync([EnumeratorCancellation] CancellationToken ct)
    {
        var extractedAt = DateTime.UtcNow;
        long total = 0;

        for (var page = 1; page <= _o.MaxPages; page++)
        {
            // La API key viaja en el header configurado en DI, nunca en la URL ni en los logs.
            var url = $"{_o.Endpoint}?{_o.PageParam}={page}&{_o.PageSizeParam}={_o.PageSize}";
            var items = await http.GetFromJsonAsync<List<CommentDto>>(url, JsonOpts, ct);

            if (items is null || items.Count == 0) break;
            logger.LogDebug("[api] Página {Page}: {Count} comentarios", page, items.Count);

            foreach (var c in items)
            {
                total++;
                yield return new RawRecord(
                    Source: Name,
                    ExternalId: c.Id.ToString(),
                    Author: c.Email ?? c.Name,
                    Text: c.Body ?? string.Empty,
                    Rating: c.Rating,
                    OccurredAtUtc: c.CreatedAt?.ToUniversalTime(),
                    ExtractedAtUtc: extractedAt);
            }

            if (items.Count < _o.PageSize) break;
        }

        logger.LogInformation("[api] {Total} comentarios descargados", total);
    }

    private sealed class CommentDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Body { get; set; }
        public int? Rating { get; set; }
        [JsonPropertyName("createdAt")] public DateTime? CreatedAt { get; set; }
    }
}
