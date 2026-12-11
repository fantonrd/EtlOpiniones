namespace Etl.Application.Options;

public sealed class EtlOptions
{
    public const string SectionName = "Etl";

    /// <summary>Carpeta donde se escriben los archivos staging (.jsonl).</summary>
    public string StagingPath { get; set; } = "staging";

    /// <summary>Minutos entre ejecuciones del ciclo ETL.</summary>
    public int IntervalMinutes { get; set; } = 60;

    /// <summary>Si es true ejecuta un solo ciclo y detiene el servicio (útil para pruebas).</summary>
    public bool RunOnce { get; set; }

    /// <summary>Máximo de fuentes extraídas en paralelo.</summary>
    public int MaxDegreeOfParallelism { get; set; } = 3;
}
