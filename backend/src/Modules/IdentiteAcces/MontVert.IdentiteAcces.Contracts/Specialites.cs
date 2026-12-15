namespace MontVert.IdentiteAcces.Contracts;

/// <summary>
/// Spécialités du rôle Médecin (attribut du compte, claim « specialite »).
/// Règle (docs/securite/matrice-acces-par-role.md) : une section de spécialité n'est modifiable que par
/// les médecins de cette spécialité ; les données générales (allergies) par tout médecin.
/// </summary>
public static class Specialites
{
    public const string Generaliste = "generaliste";
    public const string Cardiologue = "cardiologue";
    public const string ChirurgienOrthopediste = "chirurgien-orthopediste";
}
