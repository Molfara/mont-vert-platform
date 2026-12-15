using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MontVert.IdentiteAcces.Autorisation;
using MontVert.IdentiteAcces.Contracts;

namespace MontVert.IdentiteAcces.Authentification;

/// <summary>
/// Authentification « BFF » : le navigateur ne voit jamais de jeton, seulement un cookie de session
/// HttpOnly. Le backend dialogue en OIDC (code + PKCE) avec le fournisseur d'identité (Keycloak en dev).
/// </summary>
internal static class ConfigurationAuthentification
{
    public const string RoutePrefix = "/api/identite-acces";

    public static void Ajouter(IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection("IdentiteAcces");

        services
            .AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                // Une API ne redirige pas : elle répond 401. La connexion passe par /connexion.
                options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                options.Cookie.Name = "montvert.session";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // HTTPS en production
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true;
                options.Events.OnRedirectToLogin = ctx => Statut(ctx, StatusCodes.Status401Unauthorized);
                options.Events.OnRedirectToAccessDenied = ctx => Statut(ctx, StatusCodes.Status403Forbidden);
            })
            .AddOpenIdConnect(options =>
            {
                options.Authority = section["Authority"];
                options.ClientId = section["ClientId"];
                options.ClientSecret = section["ClientSecret"];
                options.RequireHttpsMetadata = section.GetValue("RequireHttpsMetadata", true);
                options.ResponseType = "code";
                options.UsePkce = true;
                options.SaveTokens = true; // id_token conservé pour la déconnexion côté Keycloak
                options.MapInboundClaims = false;
                options.Scope.Clear();
                options.Scope.Add("openid");
                options.Scope.Add("profile");
                options.CallbackPath = RoutePrefix + "/signin-oidc";
                options.SignedOutCallbackPath = RoutePrefix + "/signout-callback-oidc";
                options.TokenValidationParameters.NameClaimType = TypesDeClaim.Identifiant;
                options.TokenValidationParameters.RoleClaimType = TypesDeClaim.Role;
            });

        services.AddTransient<IClaimsTransformation, PermissionsClaimsTransformation>();

        services.AddAuthorization(options =>
        {
            // Par défaut, tout endpoint exige un utilisateur connecté (exceptions explicites : AllowAnonymous).
            options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
            foreach (var permission in MatriceAcces.ToutesLesPermissions())
            {
                options.AddPolicy(permission, p => p.RequireAuthenticatedUser().RequireClaim(TypesDeClaim.Permission, permission));
            }
        });
    }

    private static Task Statut(RedirectContext<CookieAuthenticationOptions> ctx, int statut)
    {
        // TODO F1.3 : journaliser les accès refusés dans le module Audit.
        ctx.Response.StatusCode = statut;
        return Task.CompletedTask;
    }
}
