using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MontVert.BuildingBlocks.Modules;

namespace MontVert.Admission;

/// <summary>Seul type public du module Admission. Tout le reste doit être internal.</summary>
public sealed class AdmissionModule : IModule
{
    public string Name => "admission";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/" + Name).WithTags("Admission");
        group.MapGet("/status", () => Results.Ok(new { module = "Admission", status = "ok" }));
    }
}
