using MontVert.BuildingBlocks.Events;

namespace MontVert.DossierPatient.Contracts;

/// <summary>Publié quand une allergie est saisie ou modifiée (RM1 : visible en cuisine en moins de 5 min).</summary>
public sealed record AllergieDeclaree(Guid PatientId, Guid AllergieId, string Libelle, string Criticite) : IntegrationEvent;
