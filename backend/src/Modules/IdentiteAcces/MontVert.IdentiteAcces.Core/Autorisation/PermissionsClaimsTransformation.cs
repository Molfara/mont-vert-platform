using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using MontVert.IdentiteAcces.Contracts;

namespace MontVert.IdentiteAcces.Autorisation;

/// <summary>Ajoute à l'utilisateur authentifié les permissions correspondant à ses rôles.</summary>
internal sealed class PermissionsClaimsTransformation : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated != true || principal.HasClaim(c => c.Type == TypesDeClaim.Permission))
        {
            return Task.FromResult(principal);
        }

        var roles = principal.FindAll(TypesDeClaim.Role).Select(c => c.Value);
        var identite = new ClaimsIdentity(
            MatriceAcces.PermissionsDe(roles).Select(p => new Claim(TypesDeClaim.Permission, p)),
            authenticationType: "MontVert.Permissions");
        var resultat = new ClaimsPrincipal(principal.Identities.Append(identite));
        return Task.FromResult(resultat);
    }
}
