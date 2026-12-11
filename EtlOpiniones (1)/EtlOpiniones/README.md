# EtlOpiniones – Etapa de Extracción (E de ETL) en .NET 8

Worker Service que extrae opiniones de clientes desde **CSV**, **SQL Server** y una **API REST**,
las normaliza a `RawRecord` y las deja en `staging/*.jsonl`.

## Estructura
- `src/Etl.Domain` – entidad `RawRecord`
- `src/Etl.Application` – `IExtractor`, `IStagingWriter`, `ExtractionOrchestrator`
- `src/Etl.Infrastructure` – `CsvExtractor`, `DatabaseExtractor`, `ApiExtractor`, `JsonLinesStagingWriter`
- `src/Etl.Worker` – host, `Worker`, Serilog, `appsettings.json`
- `sql/` – script de la BD de origen de prueba · `docs/` – diagramas

## Ejecutar
```bash
dotnet user-secrets set "ConnectionStrings:ReviewsDb" "<cadena>" --project src/Etl.Worker
dotnet user-secrets set "Etl:Sources:Api:ApiKey" "<clave-opcional>" --project src/Etl.Worker
DOTNET_ENVIRONMENT=Development dotnet run --project src/Etl.Worker   # un solo ciclo
```
En producción usar variables de entorno: `ConnectionStrings__ReviewsDb`, `Etl__Sources__Api__ApiKey`.

## Agregar una fuente
Crear una clase que implemente `IExtractor`, su sección en `appsettings.json` y registrarla en `Etl.Infrastructure/DependencyInjection.cs`.
