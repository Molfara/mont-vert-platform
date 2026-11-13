using MontVert.DossierPatient.Contracts;

namespace MontVert.DossierPatient.Domain;

/// <summary>Patient et son dossier (allergies). Racine d'agrégat : les allergies ne se modifient que par lui.</summary>
internal sealed class Patient
{
    private readonly List<Allergie> _allergies = [];

    private Patient() { } // EF Core

    public Guid Id { get; private set; }
    public string Nom { get; private set; } = null!;
    public string Prenom { get; private set; } = null!;
    public DateOnly DateNaissance { get; private set; }
    public DateTimeOffset CreeLe { get; private set; }
    public IReadOnlyList<Allergie> Allergies => _allergies;

    public static Patient Creer(string nom, string prenom, DateOnly dateNaissance, DateTimeOffset maintenant)
    {
        return new Patient
        {
            Id = Guid.CreateVersion7(),
            Nom = nom.Trim(),
            Prenom = prenom.Trim(),
            DateNaissance = dateNaissance,
            CreeLe = maintenant,
        };
    }

    /// <exception cref="AllergieDejaDeclareeException">Si la même allergie existe déjà pour ce patient.</exception>
    public Allergie DeclarerAllergie(string libelle, CriticiteAllergie criticite, DateTimeOffset maintenant)
    {
        var normalise = Allergie.Normaliser(libelle);
        if (_allergies.Any(a => a.LibelleNormalise == normalise))
        {
            throw new AllergieDejaDeclareeException(libelle.Trim());
        }

        var allergie = Allergie.Creer(Id, libelle, criticite, maintenant);
        _allergies.Add(allergie);
        return allergie;
    }
}

internal sealed class AllergieDejaDeclareeException(string libelle)
    : Exception($"L'allergie « {libelle} » est déjà déclarée pour ce patient.");
