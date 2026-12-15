using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MontVert.IdentiteAcces.Contracts;

namespace MontVert.IntegrationTests;

/// <summary>
/// Schéma d'authentification réservé aux tests : remplace Keycloak.
/// L'en-tête <c>X-Test-Roles</c> (« medecin,accueil ») définit les rôles, <c>X-Test-Specialite</c> la spécialité ;
/// sans en-tête de rôles, la requête est anonyme.
/// N'existe que dans le projet de tests, jamais dans l'API.
/// </summary>
internal sealed class AuthentificationDeTest(
    IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string Schema = "Test";
    public const string EnTeteRoles = "X-Test-Roles";
    public const string EnTeteSpecialite = "X-Test-Specialite";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(EnTeteRoles, out var valeur))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var roles = valeur.ToString().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var claims = roles.Select(r => new Claim(TypesDeClaim.Role, r))
            .Append(new Claim(TypesDeClaim.Identifiant, "test." + string.Join('-', roles)));
        if (Request.Headers.TryGetValue(EnTeteSpecialite, out var specialite))
        {
            claims = claims.Append(new Claim(TypesDeClaim.Specialite, specialite.ToString()));
        }

        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Schema, TypesDeClaim.Identifiant, TypesDeClaim.Role));
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, Schema)));
    }
}
