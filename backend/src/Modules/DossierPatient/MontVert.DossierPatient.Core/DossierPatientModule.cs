using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MontVert.BuildingBlocks.Modules;
using MontVert.DossierPatient.Application;
using MontVert.DossierPatient.Contracts;
using MontVert.DossierPatient.Endpoints;
using MontVert.DossierPatient.Infrastructure;

namespace MontVert.DossierPatient;

/// <summary>Seul type public du module DossierPatient. Tout le reste doit être internal.</summary>
public sealed class DossierPatientModule : IModule
{
    public string Name => "dossier-patient";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MontVert")
            ?? throw new InvalidOperationException("Chaîne de connexion « MontVert » manquante.");

        services.AddDbContext<DossierPatientDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__ef_migrations_history", DossierPatientDbContext.Schema)));

        services.AddScoped<IDossierPatientService, DossierPatientService>();
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/" + Name).WithTags("DossierPatient");
        group.MapGet("/status", () => Results.Ok(new { module = "DossierPatient", status = "ok" }));
        DossierPatientEndpoints.Map(group);
    }

    public async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DossierPatientDbContext>();
        await db.Database.MigrateAsync(cancellationToken);
    }
}
