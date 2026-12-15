using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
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
        {
            services.AddSingleton<IIntegrationEventHandler<AllergieDeclaree>>(AllergiesDeclarees);

            // Keycloak remplacé par un schéma de test (voir AuthentificationDeTest).
            services.AddAuthentication()
                .AddScheme<AuthenticationSchemeOptions, AuthentificationDeTest>(AuthentificationDeTest.Schema, _ => { });
            services.PostConfigure<AuthenticationOptions>(o =>
            {
                o.DefaultScheme = AuthentificationDeTest.Schema;
                o.DefaultAuthenticateScheme = AuthentificationDeTest.Schema;
                o.DefaultChallengeScheme = AuthentificationDeTest.Schema;
                o.DefaultForbidScheme = AuthentificationDeTest.Schema;
            });

            // Le défi OIDC ne contacte pas Keycloak : configuration statique, et l'adresse de retour
            // retenue est exposée dans un en-tête pour vérifier la protection contre les redirections ouvertes.
            services.PostConfigure<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme, o =>
            {
                o.ConfigurationManager = new StaticConfigurationManager<OpenIdConnectConfiguration>(
                    new OpenIdConnectConfiguration { Issuer = "https://idp.test", AuthorizationEndpoint = "https://idp.test/auth" });
                o.Events.OnRedirectToIdentityProvider = ctx =>
                {
                    ctx.Response.Headers[EnTeteRetourOidc] = ctx.Properties.RedirectUri;
                    return Task.CompletedTask;
                };
            });
        });
    }

    public const string EnTeteRetourOidc = "X-Test-Retour-Oidc";

    /// <summary>Client HTTP d'un médecin de la spécialité donnée.</summary>
    public HttpClient ClientMedecin(string specialite)
    {
        var client = ClientEnTantQue(MontVert.IdentiteAcces.Contracts.Roles.Medecin);
        client.DefaultRequestHeaders.Add(AuthentificationDeTest.EnTeteSpecialite, specialite);
        return client;
    }

    /// <summary>Client HTTP authentifié avec les rôles donnés ; sans rôle, client anonyme.</summary>
    public HttpClient ClientEnTantQue(params string[] roles)
    {
        var client = CreateClient();
        if (roles.Length > 0)
        {
            client.DefaultRequestHeaders.Add(AuthentificationDeTest.EnTeteRoles, string.Join(',', roles));
        }

        return client;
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
