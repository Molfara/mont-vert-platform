using MontVert.BuildingBlocks.Events;

namespace MontVert.Admission.Contracts;

/// <summary>Publié quand un patient est admis et qu'une chambre lui est affectée.
/// Consommé par Logistique (statut chambre) et Restauration (annonce du patient).</summary>
public sealed record PatientAdmis(Guid PatientId, Guid SejourId, Guid? ChambreId) : IntegrationEvent;
