namespace Etl.Infrastructure.Options;

public sealed class CsvSourceOptions
{
    public const string SectionName = "Etl:Sources:Csv";
    public bool Enabled { get; set; } = true;
    public string Path { get; set; } = "data/encuestas.csv";
    public string Delimiter { get; set; } = ",";
}

public sealed class DatabaseSourceOptions
{
    public const string SectionName = "Etl:Sources:Database";
    public bool Enabled { get; set; } = true;

    /// <summary>Nombre de la cadena en ConnectionStrings:*. El valor real NO vive en el repo.</summary>
    public string ConnectionStringName { get; set; } = "ReviewsDb";

    /// <summary>Query de solo lectura. Debe devolver, en este orden: Id, Author, Text, Rating, CreatedAt.</summary>
    public string Query { get; set; } = string.Empty;

    public int CommandTimeoutSeconds { get; set; } = 120;
}

public sealed class ApiSourceOptions
{
    public const string SectionName = "Etl:Sources:Api";
    public bool Enabled { get; set; } = true;
    public string BaseUrl { get; set; } = string.Empty;
    public string Endpoint { get; set; } = "comments";
    public string ApiKeyHeader { get; set; } = "X-API-Key";

    /// <summary>Se inyecta por variable de entorno o user-secrets; nunca se versiona.</summary>
    public string? ApiKey { get; set; }

    public string PageParam { get; set; } = "_page";
    public string PageSizeParam { get; set; } = "_limit";
    public int PageSize { get; set; } = 100;
    public int MaxPages { get; set; } = 1000;
}
