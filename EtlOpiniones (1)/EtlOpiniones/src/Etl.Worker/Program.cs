using Etl.Application;
using Etl.Infrastructure;
using Etl.Worker;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);
// Orden de configuración (la última gana): appsettings.json -> appsettings.{Env}.json
// -> user-secrets (Development) -> variables de entorno -> argumentos.

builder.Services.AddSerilog((services, logger) => logger
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<Worker>();

await builder.Build().RunAsync();
