namespace MontVert.DossierPatient.Contracts;

/// <summary>
/// Façade publique du module Dossier Patient : seule porte d'entrée pour les autres modules
/// (ex. Restauration lit les allergies ici, jamais par une requête SQL sur le schéma dossier_patient).
/// </summary>
public interface IDossierPatientService
{
    Task<PatientResume?> GetPatientAsync(Guid patientId, CancellationToken cancellationToken = default);

    /// <summary>Allergies du patient. Liste vide si le patient n'existe pas ou n'a aucune allergie.</summary>
    Task<IReadOnlyList<AllergieDto>> GetAllergiesAsync(Guid patientId, CancellationToken cancellationToken = default);
}
