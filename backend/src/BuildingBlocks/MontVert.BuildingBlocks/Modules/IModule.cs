using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MontVert.BuildingBlocks.Modules;

/// <summary>
/// Point d'entrée d'un module métier ou transversal.
/// Chaque module expose exactement une classe publique qui implémente cette interface ;
/// tout le reste du module est <c>internal</c>.
/// </summary>
public interface IModule
{
    /// <summary>Nom du module, utilisé pour les routes (/api/{name}) et le nom du schéma PostgreSQL.</summary>
    string Name { get; }

    void RegisterServices(IServiceCollection services, IConfiguration configuration);

    void MapEndpoints(IEndpointRouteBuilder endpoints);

    /// <summary>Appelé une fois au démarrage, après la construction de l'application
    /// (ex. appliquer les migrations du schéma du module).</summary>
    Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken) => Task.CompletedTask;
}
