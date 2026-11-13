using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MontVert.BuildingBlocks.Modules;

namespace MontVert.Audit;

/// <summary>Seul type public du module Audit. Tout le reste doit être internal.</summary>
public sealed class AuditModule : IModule
{
    public string Name => "audit";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/" + Name).WithTags("Audit");
        group.MapGet("/status", () => Results.Ok(new { module = "Audit", status = "ok" }));
    }
}
