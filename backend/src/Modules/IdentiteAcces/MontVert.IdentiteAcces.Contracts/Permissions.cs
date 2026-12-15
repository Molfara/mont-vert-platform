namespace MontVert.IdentiteAcces.Contracts;

/// <summary>
/// Permissions vérifiées par les endpoints. Chaque constante est aussi le nom de la policy d'autorisation :
/// <c>.RequireAuthorization(Permissions.DossierPatient.LirePatients)</c>.
/// L'attribution aux rôles est faite uniquement dans le module IdentiteAcces (MatriceAcces).
/// </summary>
public static class Permissions
{
    public static class DossierPatient
    {
        public const string LirePatients = "dossier-patient.patients.lire";
        public const string CreerPatient = "dossier-patient.patients.creer";
        public const string LireAllergies = "dossier-patient.allergies.lire";
        public const string DeclarerAllergie = "dossier-patient.allergies.declarer";
    }
}
