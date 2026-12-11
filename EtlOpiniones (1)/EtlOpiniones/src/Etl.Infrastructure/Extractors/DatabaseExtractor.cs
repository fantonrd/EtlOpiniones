using System.Data;
using System.Runtime.CompilerServices;
using Etl.Application.Abstractions;
using Etl.Domain.Entities;
using Etl.Infrastructure.Options;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Etl.Infrastructure.Extractors;

/// <summary>Consulta reseñas desde una BD relacional (SQL Server) con ADO.NET y lectura en streaming.</summary>
public sealed class DatabaseExtractor(
    IOptions<DatabaseSourceOptions> options,
    IConfiguration configuration,
    ILogger<DatabaseExtractor> logger) : IExtractor
{
    private readonly DatabaseSourceOptions _o = options.Value;

    public string Name => "database";
    public bool IsEnabled => _o.Enabled;

    public async IAsyncEnumerable<RawRecord> ExtractAsync([EnumeratorCancellation] CancellationToken ct)
    {
        var connectionString = configuration.GetConnectionString(_o.ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Falta la cadena de conexión '{_o.ConnectionStringName}'. Defínala en user-secrets o variables de entorno.");

        if (string.IsNullOrWhiteSpace(_o.Query))
            throw new InvalidOperationException("Etl:Sources:Database:Query no está configurado.");

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(ct);
        logger.LogInformation("[database] Conexión abierta a {Server}/{Database}", connection.DataSource, connection.Database);

        await using var command = new SqlCommand(_o.Query, connection) { CommandTimeout = _o.CommandTimeoutSeconds };
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleResult, ct);
        var extractedAt = DateTime.UtcNow;

        while (await reader.ReadAsync(ct))
        {
            yield return new RawRecord(
                Source: Name,
                ExternalId: Convert.ToString(reader.GetValue(0)) ?? string.Empty,
                Author: reader.IsDBNull(1) ? null : reader.GetString(1),
                Text: reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                Rating: reader.IsDBNull(3) ? null : Convert.ToInt32(reader.GetValue(3)),
                OccurredAtUtc: reader.IsDBNull(4) ? null : DateTime.SpecifyKind(reader.GetDateTime(4), DateTimeKind.Utc),
                ExtractedAtUtc: extractedAt);
        }
    }
}
