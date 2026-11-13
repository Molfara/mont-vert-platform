using MontVert.DossierPatient.Contracts;

namespace MontVert.DossierPatient.Application;

internal static class AllergieOrdering
{
    /// <summary>Vitale → Élevée → Faible, puis par libellé : la plus dangereuse doit être lue en premier.</summary>
    public static IReadOnlyList<AllergieDto> LesPlusGravesDabord(IEnumerable<AllergieDto> allergies) =>
        allergies
            .OrderByDescending(a => a.Criticite)
            .ThenBy(a => a.Libelle, StringComparer.OrdinalIgnoreCase)
            .ToList();
}
