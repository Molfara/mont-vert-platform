using MontVert.IdentiteAcces.Contracts;

namespace MontVert.IdentiteAcces.Autorisation;

/// <summary>
/// Source de vérité « rôle → permissions ».
/// Doit rester identique à docs/securite/matrice-acces-par-role.md (sections VALIDÉES uniquement).
/// </summary>
internal static class MatriceAcces
{
    private static readonly Dictionary<string, string[]> PermissionsParRole = new()
    {
        [Roles.Medecin] =
        [
            Permissions.DossierPatient.LirePatients, Permissions.DossierPatient.CreerPatient,
            Permissions.DossierPatient.LireAllergies, Permissions.DossierPatient.DeclarerAllergie,
        ],
        [Roles.Infirmier] =
        [
            Permissions.DossierPatient.LirePatients,
            Permissions.DossierPatient.LireAllergies, Permissions.DossierPatient.DeclarerAllergie,
        ],
        [Roles.Accueil] =
        [
            Permissions.DossierPatient.LirePatients, Permissions.DossierPatient.CreerPatient,
            Permissions.DossierPatient.LireAllergies, Permissions.DossierPatient.DeclarerAllergie,
        ],
        // Décision validée : la DSI lit le dossier patient, sans le modifier.
        [Roles.Dsi] = [Permissions.DossierPatient.LirePatients, Permissions.DossierPatient.LireAllergies],
        // Cuisine : passera par une vue minimale du module Restauration (à construire), pas par Dossier Patient.
    };

    public static IEnumerable<string> PermissionsDe(IEnumerable<string> roles) =>
        roles.SelectMany(r => PermissionsParRole.TryGetValue(r, out var p) ? p : []).Distinct();

    /// <summary>Toutes les permissions déclarées dans Contracts (une policy est créée pour chacune).</summary>
    public static IEnumerable<string> ToutesLesPermissions() =>
        typeof(Permissions).GetNestedTypes()
            .SelectMany(t => t.GetFields())
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!);
}
