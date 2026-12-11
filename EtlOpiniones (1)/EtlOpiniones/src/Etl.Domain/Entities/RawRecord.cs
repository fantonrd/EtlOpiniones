namespace Etl.Domain.Entities;

/// <summary>
/// Registro unificado de opinión de cliente. Todas las fuentes (CSV, BD, API)
/// se normalizan a este contrato para que las etapas T y L no dependan del origen.
/// </summary>
public sealed record RawRecord(
    string Source,            // "csv" | "database" | "api"
    string ExternalId,        // Id en el sistema de origen
    string? Author,           // Cliente / usuario
    string Text,              // Comentario, reseña o respuesta abierta
    int? Rating,              // Puntuación si la fuente la provee
    DateTime? OccurredAtUtc,  // Fecha original de la opinión
    DateTime ExtractedAtUtc); // Marca de tiempo de la extracción
