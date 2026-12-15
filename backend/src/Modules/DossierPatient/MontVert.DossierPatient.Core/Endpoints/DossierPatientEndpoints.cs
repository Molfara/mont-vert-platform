using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using MontVert.BuildingBlocks.Events;
using MontVert.DossierPatient.Application;
using MontVert.DossierPatient.Contracts;
using MontVert.DossierPatient.Domain;
using MontVert.DossierPatient.Infrastructure;
using MontVert.IdentiteAcces.Contracts;

namespace MontVert.DossierPatient.Endpoints;

internal sealed record CreerPatientRequest(string? Nom, string? Prenom, DateOnly? DateNaissance);

internal sealed record DeclarerAllergieRequest(string? Libelle, CriticiteAllergie? Criticite);

internal sealed record PatientDetail(
    Guid Id,
    string Nom,
    string Prenom,
    DateOnly DateNaissance,
    IReadOnlyList<AllergieDto> Allergies);

internal static class DossierPatientEndpoints
{
    private const int LongueurMax = 150;

    public static void Map(RouteGroupBuilder group)
    {
        // Droits par rôle : voir docs/securite/matrice-acces-par-role.md (module IdentiteAcces).
        group.MapGet("/patients", RechercherPatients)
            .RequireAuthorization(Permissions.DossierPatient.LirePatients);
        group.MapPost("/patients", CreerPatient)
            .RequireAuthorization(Permissions.DossierPatient.CreerPatient);
        group.MapGet("/patients/{patientId:guid}", ObtenirPatient).WithName("ObtenirPatient")
            .RequireAuthorization(Permissions.DossierPatient.LirePatients);
        group.MapPost("/patients/{patientId:guid}/allergies", DeclarerAllergie)
            .RequireAuthorization(Permissions.DossierPatient.DeclarerAllergie);
    }

    // TODO (F1.3 / RM4) : journaliser chaque accès dans le module Audit quand il sera implémenté.
    private static async Task<Ok<List<PatientResume>>> RechercherPatients(
        string? recherche, DossierPatientDbContext db, CancellationToken ct)
    {
        var query = db.Patients.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var motif = $"%{recherche.Trim()}%";
            query = query.Where(p => EF.Functions.ILike(p.Nom, motif) || EF.Functions.ILike(p.Prenom, motif));
        }

        var patients = await query
            .OrderBy(p => p.Nom).ThenBy(p => p.Prenom)
            .Take(50)
            .Select(p => new PatientResume(p.Id, p.Nom, p.Prenom, p.DateNaissance))
            .ToListAsync(ct);
        return TypedResults.Ok(patients);
    }

    private static async Task<Results<CreatedAtRoute<PatientResume>, ValidationProblem>> CreerPatient(
        CreerPatientRequest request, DossierPatientDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var erreurs = new Dictionary<string, string[]>();
        Obligatoire(erreurs, "nom", request.Nom);
        Obligatoire(erreurs, "prenom", request.Prenom);
        var aujourdhui = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        if (request.DateNaissance is null)
        {
            erreurs["dateNaissance"] = ["La date de naissance est obligatoire."];
        }
        else if (request.DateNaissance > aujourdhui)
        {
            erreurs["dateNaissance"] = ["La date de naissance ne peut pas être dans le futur."];
        }
        else if (request.DateNaissance < aujourdhui.AddYears(-130))
        {
            erreurs["dateNaissance"] = ["La date de naissance n'est pas plausible."];
        }

        if (erreurs.Count > 0)
        {
            return TypedResults.ValidationProblem(erreurs);
        }

        var patient = Patient.Creer(request.Nom!, request.Prenom!, request.DateNaissance!.Value, clock.GetUtcNow());
        db.Patients.Add(patient);
        await db.SaveChangesAsync(ct);

        var resume = new PatientResume(patient.Id, patient.Nom, patient.Prenom, patient.DateNaissance);
        return TypedResults.CreatedAtRoute(resume, "ObtenirPatient", new { patientId = patient.Id });
    }

    private static async Task<Results<Ok<PatientDetail>, NotFound>> ObtenirPatient(
        Guid patientId, ClaimsPrincipal utilisateur, DossierPatientDbContext db, CancellationToken ct)
    {
        var patient = await db.Patients
            .AsNoTracking()
            .Include(p => p.Allergies)
            .SingleOrDefaultAsync(p => p.Id == patientId, ct);
        if (patient is null)
        {
            return TypedResults.NotFound();
        }

        // Moindre privilège : les allergies ne sont renvoyées qu'aux rôles autorisés à les lire.
        var allergies = utilisateur.APermission(Permissions.DossierPatient.LireAllergies)
            ? AllergieOrdering.LesPlusGravesDabord(
                patient.Allergies.Select(a => new AllergieDto(a.Id, a.Libelle, a.Criticite, a.DeclareeLe)))
            : [];
        return TypedResults.Ok(new PatientDetail(patient.Id, patient.Nom, patient.Prenom, patient.DateNaissance, allergies));
    }

    private static async Task<Results<Created<AllergieDto>, ValidationProblem, NotFound, Conflict<ProblemDetailsLite>>> DeclarerAllergie(
        Guid patientId,
        DeclarerAllergieRequest request,
        DossierPatientDbContext db,
        IEventBus eventBus,
        TimeProvider clock,
        CancellationToken ct)
    {
        var erreurs = new Dictionary<string, string[]>();
        Obligatoire(erreurs, "libelle", request.Libelle);
        if (request.Criticite is null || !Enum.IsDefined(request.Criticite.Value))
        {
            erreurs["criticite"] = ["La criticité est obligatoire (Faible, Elevee ou Vitale)."];
        }

        if (erreurs.Count > 0)
        {
            return TypedResults.ValidationProblem(erreurs);
        }

        var patient = await db.Patients
            .Include(p => p.Allergies)
            .SingleOrDefaultAsync(p => p.Id == patientId, ct);
        if (patient is null)
        {
            return TypedResults.NotFound();
        }

        Allergie allergie;
        try
        {
            allergie = patient.DeclarerAllergie(request.Libelle!, request.Criticite!.Value, clock.GetUtcNow());
        }
        catch (AllergieDejaDeclareeException ex)
        {
            return TypedResults.Conflict(new ProblemDetailsLite(ex.Message));
        }

        await db.SaveChangesAsync(ct);

        // TODO (risque R5) : passer par un outbox pour ne pas perdre l'événement si le processus s'arrête ici.
        await eventBus.PublishAsync(
            new AllergieDeclaree(patient.Id, allergie.Id, allergie.Libelle, allergie.Criticite), ct);

        var dto = new AllergieDto(allergie.Id, allergie.Libelle, allergie.Criticite, allergie.DeclareeLe);
        return TypedResults.Created($"/api/dossier-patient/patients/{patient.Id}", dto);
    }

    private static void Obligatoire(Dictionary<string, string[]> erreurs, string champ, string? valeur)
    {
        if (string.IsNullOrWhiteSpace(valeur))
        {
            erreurs[champ] = ["Ce champ est obligatoire."];
        }
        else if (valeur.Trim().Length > LongueurMax)
        {
            erreurs[champ] = [$"{LongueurMax} caractères maximum."];
        }
    }
}

internal sealed record ProblemDetailsLite(string Detail);
