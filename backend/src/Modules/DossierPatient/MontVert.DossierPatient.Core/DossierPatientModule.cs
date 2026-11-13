using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MontVert.BuildingBlocks.Modules;

namespace MontVert.DossierPatient;

/// <summary>Seul type public du module DossierPatient. Tout le reste doit être internal.</summary>
public sealed class DossierPatientModule : IModule
{
    public string Name => "dossier-patient";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/" + Name).WithTags("DossierPatient");
        group.MapGet("/status", () => Results.Ok(new { module = "DossierPatient", status = "ok" }));
    }
}
