using MontVert.BuildingBlocks.Events;

namespace MontVert.Admission.Contracts;

/// <summary>Publié à la sortie du patient. Logistique passe alors la chambre à « à nettoyer ».</summary>
public sealed record PatientSorti(Guid PatientId, Guid SejourId, Guid? ChambreId) : IntegrationEvent;
