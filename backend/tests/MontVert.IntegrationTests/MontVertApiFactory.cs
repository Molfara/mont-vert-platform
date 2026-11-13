using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using MontVert.BuildingBlocks.Events;
using MontVert.DossierPatient.Contracts;
using Testcontainers.PostgreSql;

namespace MontVert.IntegrationTests;

/// <summary>
/// Démarre l'API complète contre un PostgreSQL jetable (Docker). Un conteneur par classe de tests.
/// </summary>
public sealed class MontVertApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17").Build();

    /// <summary>Événements AllergieDeclaree reçus, pour vérifier la propagation (RM1).</summary>
    public EvenementsCaptures<AllergieDeclaree> AllergiesDeclarees { get; } = new();

    public Task InitializeAsync() => _postgres.StartAsync();

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _postgres.DisposeAsync();
        await base.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:MontVert", _postgres.GetConnectionString());
        builder.ConfigureTestServices(services =>
            services.AddSingleton<IIntegrationEventHandler<AllergieDeclaree>>(AllergiesDeclarees));
    }
}

public sealed class EvenementsCaptures<TEvent> : IIntegrationEventHandler<TEvent>
    where TEvent : IIntegrationEvent
{
    private readonly List<TEvent> _recus = [];

    public IReadOnlyList<TEvent> Recus
    {
        get { lock (_recus) { return _recus.ToList(); } }
    }

    public Task HandleAsync(TEvent @event, CancellationToken cancellationToken)
    {
        lock (_recus) { _recus.Add(@event); }
        return Task.CompletedTask;
    }
}
