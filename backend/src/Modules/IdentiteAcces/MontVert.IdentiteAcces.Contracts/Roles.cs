namespace MontVert.IdentiteAcces.Contracts;

/// <summary>
/// Rôles métier, tels qu'émis par le fournisseur d'identité (realm roles Keycloak).
/// Repris des groupes AD existants (GG_*) — voir docs/securite/matrice-acces-par-role.md.
/// </summary>
public static class Roles
{
    public const string Medecin = "medecin";
    public const string Infirmier = "infirmier";
    public const string Accueil = "accueil";
    public const string Cuisine = "cuisine";
    public const string Entretien = "entretien";
    public const string Rh = "rh";
    public const string ParcAuto = "parc-auto";
    public const string Dsi = "dsi";
    public const string Direction = "direction";
    public const string Dpo = "dpo";
}
