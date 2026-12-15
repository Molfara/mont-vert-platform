using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using MontVert.IdentiteAcces.Contracts;

namespace MontVert.IdentiteAcces.Endpoints;

/// <summary>Ce que l'interface doit savoir de l'utilisateur connecté (DTO minimal).</summary>
internal sealed record UtilisateurConnecte(
    string Identifiant, string Nom, IReadOnlyList<string> Roles, string? Specialite, IReadOnlyList<string> Permissions);

internal static class IdentiteAccesEndpoints
{
    public static void Map(RouteGroupBuilder group)
    {
        group.MapGet("/connexion", Connexion).AllowAnonymous();
        group.MapPost("/deconnexion", Deconnexion).AllowAnonymous();
        group.MapGet("/moi", Moi);
    }

    /// <summary>Redirige vers la page de connexion du fournisseur d'identité.</summary>
    private static ChallengeHttpResult Connexion(string? retour) =>
        TypedResults.Challenge(
            new AuthenticationProperties { RedirectUri = EstUrlLocale(retour) ? retour : "/" },
            [OpenIdConnectDefaults.AuthenticationScheme]);

    /// <summary>Ferme la session locale puis la session Keycloak.</summary>
    private static IResult Deconnexion(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return TypedResults.Redirect("/");
        }

        return TypedResults.SignOut(
            new AuthenticationProperties { RedirectUri = "/" },
            [CookieAuthenticationDefaults.AuthenticationScheme, OpenIdConnectDefaults.AuthenticationScheme]);
    }

    private static Ok<UtilisateurConnecte> Moi(ClaimsPrincipal utilisateur)
    {
        var prenom = utilisateur.FindFirstValue("given_name");
        var nom = utilisateur.FindFirstValue("family_name");
        var identifiant = utilisateur.FindFirstValue(TypesDeClaim.Identifiant) ?? "";
        return TypedResults.Ok(new UtilisateurConnecte(
            identifiant,
            string.Join(' ', new[] { prenom, nom }.Where(s => !string.IsNullOrWhiteSpace(s))) is { Length: > 0 } complet ? complet : identifiant,
            utilisateur.FindAll(TypesDeClaim.Role).Select(c => c.Value).Distinct().Order().ToList(),
            utilisateur.Specialite(),
            utilisateur.FindAll(TypesDeClaim.Permission).Select(c => c.Value).Distinct().Order().ToList()));
    }

    /// <summary>Empêche les redirections ouvertes : seul un chemin local (« /… », pas « //… ») est accepté.</summary>
    private static bool EstUrlLocale(string? url) =>
        !string.IsNullOrEmpty(url) && url[0] == '/' && (url.Length == 1 || (url[1] != '/' && url[1] != '\\'));
}
