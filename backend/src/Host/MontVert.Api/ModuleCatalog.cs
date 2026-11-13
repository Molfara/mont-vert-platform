using MontVert.Admission;
using MontVert.Audit;
using MontVert.BuildingBlocks.Modules;
using MontVert.Consultation;
using MontVert.DossierPatient;
using MontVert.IdentiteAcces;
using MontVert.Logistique;
using MontVert.Restauration;

namespace MontVert.Api;

/// <summary>Liste unique des modules chargés par l'application (composition root).</summary>
public static class ModuleCatalog
{
    public static IReadOnlyList<IModule> All { get; } =
    [
        // Transversaux
        new IdentiteAccesModule(),
        new AuditModule(),
        // Métier
        new DossierPatientModule(),
        new AdmissionModule(),
        new ConsultationModule(),
        new RestaurationModule(),
        new LogistiqueModule(),
    ];
}
