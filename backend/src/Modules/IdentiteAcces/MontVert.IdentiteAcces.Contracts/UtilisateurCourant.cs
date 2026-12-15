using System.Security.Claims;

namespace MontVert.IdentiteAcces.Contracts;

/// <summary>Types de claims posés par le module IdentiteAcces sur l'utilisateur connecté.</summary>
public static class TypesDeClaim
{
    /// <summary>Rôle métier (claim « roles » du jeton OIDC).</summary>
    public const string Role = "roles";

    /// <summary>Permission dérivée des rôles par le module IdentiteAcces.</summary>
    public const string Permission = "permission";

    /// <summary>Spécialité du médecin (voir <see cref="Specialites"/>) ; absente pour les autres rôles.</summary>
    public const string Specialite = "specialite";

    /// <summary>Identifiant de connexion (preferred_username).</summary>
    public const string Identifiant = "preferred_username";
}

public static class UtilisateurCourantExtensions
{
    public static bool APermission(this ClaimsPrincipal utilisateur, string permission) =>
        utilisateur.HasClaim(TypesDeClaim.Permission, permission);

    public static string? Specialite(this ClaimsPrincipal utilisateur) =>
        utilisateur.FindFirst(TypesDeClaim.Specialite)?.Value;
}
