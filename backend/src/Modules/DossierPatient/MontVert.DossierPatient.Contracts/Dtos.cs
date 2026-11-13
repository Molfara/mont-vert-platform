namespace MontVert.DossierPatient.Contracts;

/// <summary>Identité minimale d'un patient, telle que les autres modules peuvent la lire.</summary>
public sealed record PatientResume(Guid Id, string Nom, string Prenom, DateOnly DateNaissance);

public sealed record AllergieDto(Guid Id, string Libelle, CriticiteAllergie Criticite, DateTimeOffset DeclareeLe);
