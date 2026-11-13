using MontVert.DossierPatient.Contracts;

namespace MontVert.DossierPatient.Domain;

internal sealed class Allergie
{
    private Allergie() { } // EF Core

    public Guid Id { get; private set; }
    public Guid PatientId { get; private set; }
    public string Libelle { get; private set; } = null!;

    /// <summary>Libellé en majuscules sans espaces superflus : sert à empêcher les doublons (« Arachide » = « arachide »).</summary>
    public string LibelleNormalise { get; private set; } = null!;

    public CriticiteAllergie Criticite { get; private set; }
    public DateTimeOffset DeclareeLe { get; private set; }

    internal static Allergie Creer(Guid patientId, string libelle, CriticiteAllergie criticite, DateTimeOffset maintenant)
    {
        return new Allergie
        {
            Id = Guid.CreateVersion7(),
            PatientId = patientId,
            Libelle = libelle.Trim(),
            LibelleNormalise = Normaliser(libelle),
            Criticite = criticite,
            DeclareeLe = maintenant,
        };
    }

    internal static string Normaliser(string libelle) =>
        string.Join(' ', libelle.Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToUpperInvariant();
}
