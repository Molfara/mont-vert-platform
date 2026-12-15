using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MontVert.BuildingBlocks.Modules;
using MontVert.IdentiteAcces.Authentification;
using MontVert.IdentiteAcces.Endpoints;

namespace MontVert.IdentiteAcces;

/// <summary>Seul type public du module IdentiteAcces. Tout le reste doit être internal.</summary>
public sealed class IdentiteAccesModule : IModule
{
    public string Name => "identite-acces";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration) =>
        ConfigurationAuthentification.Ajouter(services, configuration);

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/" + Name).WithTags("IdentiteAcces");
        group.MapGet("/status", () => Results.Ok(new { module = "IdentiteAcces", status = "ok" })).AllowAnonymous();
        IdentiteAccesEndpoints.Map(group);
    }
}
