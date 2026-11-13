using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MontVert.BuildingBlocks.Modules;

namespace MontVert.Restauration;

/// <summary>Seul type public du module Restauration. Tout le reste doit être internal.</summary>
public sealed class RestaurationModule : IModule
{
    public string Name => "restauration";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/" + Name).WithTags("Restauration");
        group.MapGet("/status", () => Results.Ok(new { module = "Restauration", status = "ok" }));
    }
}
