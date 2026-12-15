using System.Text.Json.Serialization;
using MontVert.Api;
using MontVert.BuildingBlocks.Events;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddInProcessEventBus();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

foreach (var module in ModuleCatalog.All)
{
    module.RegisterServices(builder.Services, builder.Configuration);
}

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.MapGet("/api/modules", () => ModuleCatalog.All.Select(m => m.Name));

foreach (var module in ModuleCatalog.All)
{
    module.MapEndpoints(app);
}

foreach (var module in ModuleCatalog.All)
{
    await module.InitializeAsync(app.Services, app.Lifetime.ApplicationStopping);
}

app.Run();

/// <summary>Exposé pour les tests d'intégration (WebApplicationFactory).</summary>
public partial class Program;
