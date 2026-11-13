using Microsoft.EntityFrameworkCore;
using MontVert.DossierPatient.Contracts;
using MontVert.DossierPatient.Infrastructure;

namespace MontVert.DossierPatient.Application;

/// <summary>Implémentation de la façade publique, utilisée par les autres modules.</summary>
internal sealed class DossierPatientService(DossierPatientDbContext db) : IDossierPatientService
{
    public async Task<PatientResume?> GetPatientAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        return await db.Patients
            .AsNoTracking()
            .Where(p => p.Id == patientId)
            .Select(p => new PatientResume(p.Id, p.Nom, p.Prenom, p.DateNaissance))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AllergieDto>> GetAllergiesAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        var allergies = await db.Patients
            .AsNoTracking()
            .Where(p => p.Id == patientId)
            .SelectMany(p => p.Allergies)
            .Select(a => new AllergieDto(a.Id, a.Libelle, a.Criticite, a.DeclareeLe))
            .ToListAsync(cancellationToken);

        // Tri en mémoire : la criticité est stockée en texte, un ORDER BY SQL serait alphabétique.
        return AllergieOrdering.LesPlusGravesDabord(allergies);
    }
}
