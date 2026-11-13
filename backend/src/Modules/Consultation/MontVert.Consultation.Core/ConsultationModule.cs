using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MontVert.BuildingBlocks.Modules;

namespace MontVert.Consultation;

/// <summary>Seul type public du module Consultation. Tout le reste doit être internal.</summary>
public sealed class ConsultationModule : IModule
{
    public string Name => "consultation";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/" + Name).WithTags("Consultation");
        group.MapGet("/status", () => Results.Ok(new { module = "Consultation", status = "ok" }));
    }
}
