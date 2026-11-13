using MontVert.Api;
using MontVert.BuildingBlocks.Events;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddInProcessEventBus();

foreach (var module in ModuleCatalog.All)
{
    module.RegisterServices(builder.Services, builder.Configuration);
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/api/modules", () => ModuleCatalog.All.Select(m => m.Name));

foreach (var module in ModuleCatalog.All)
{
    module.MapEndpoints(app);
}

app.Run();

/// <summary>Exposé pour les tests d'intégration (WebApplicationFactory).</summary>
public partial class Program;
