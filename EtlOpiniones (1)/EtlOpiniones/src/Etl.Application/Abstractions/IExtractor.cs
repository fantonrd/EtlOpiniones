using Etl.Domain.Entities;

namespace Etl.Application.Abstractions;

/// <summary>Contrato común de todas las fuentes de datos (patrón Strategy).</summary>
public interface IExtractor
{
    /// <summary>Nombre corto de la fuente; se usa en logs y en el nombre del archivo staging.</summary>
    string Name { get; }

    /// <summary>Permite activar/desactivar la fuente desde appsettings.json.</summary>
    bool IsEnabled { get; }

    /// <summary>Extrae registros en streaming: no carga toda la fuente en memoria.</summary>
    IAsyncEnumerable<RawRecord> ExtractAsync(CancellationToken cancellationToken);
}
