using MontVert.BuildingBlocks.Events;

namespace MontVert.DossierPatient.Contracts;

/// <summary>Publié quand une allergie est déclarée (RM1 : visible en cuisine et par l'infirmier en moins de 5 min).
/// Consommé par Restauration.</summary>
public sealed record AllergieDeclaree(
    Guid PatientId,
    Guid AllergieId,
    string Libelle,
    CriticiteAllergie Criticite) : IntegrationEvent;
