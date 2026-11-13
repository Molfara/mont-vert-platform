using Microsoft.EntityFrameworkCore;
using MontVert.DossierPatient.Domain;

namespace MontVert.DossierPatient.Infrastructure;

/// <summary>Accès au schéma PostgreSQL « dossier_patient ». Aucun autre module n'y accède (ADR-003).</summary>
internal sealed class DossierPatientDbContext(DbContextOptions<DossierPatientDbContext> options) : DbContext(options)
{
    public const string Schema = "dossier_patient";

    public DbSet<Patient> Patients => Set<Patient>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<Patient>(patient =>
        {
            patient.ToTable("patients");
            patient.HasKey(p => p.Id);
            patient.Property(p => p.Id).HasColumnName("id_patient").ValueGeneratedNever();
            patient.Property(p => p.Nom).HasColumnName("nom").HasMaxLength(150).IsRequired();
            patient.Property(p => p.Prenom).HasColumnName("prenom").HasMaxLength(150).IsRequired();
            patient.Property(p => p.DateNaissance).HasColumnName("date_naissance").IsRequired();
            patient.Property(p => p.CreeLe).HasColumnName("cree_le").IsRequired();
            patient.HasIndex(p => new { p.Nom, p.Prenom });

            patient.HasMany(p => p.Allergies)
                .WithOne()
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);
            patient.Navigation(p => p.Allergies).HasField("_allergies");
        });

        modelBuilder.Entity<Allergie>(allergie =>
        {
            allergie.ToTable("allergies", t =>
                t.HasCheckConstraint("ck_allergies_criticite", "criticite IN ('Faible', 'Elevee', 'Vitale')"));
            allergie.HasKey(a => a.Id);
            allergie.Property(a => a.Id).HasColumnName("id_allergie").ValueGeneratedNever();
            allergie.Property(a => a.PatientId).HasColumnName("id_patient");
            allergie.Property(a => a.Libelle).HasColumnName("libelle").HasMaxLength(150).IsRequired();
            allergie.Property(a => a.LibelleNormalise).HasColumnName("libelle_normalise").HasMaxLength(150).IsRequired();
            // Stocké en texte (pas un ENUM PostgreSQL) pour rester extensible sans migration de type (§6.4).
            allergie.Property(a => a.Criticite).HasColumnName("criticite").HasConversion<string>().HasMaxLength(10);
            allergie.Property(a => a.DeclareeLe).HasColumnName("declaree_le").IsRequired();
            // Filet de sécurité en base, en plus de la règle dans Patient.DeclarerAllergie.
            allergie.HasIndex(a => new { a.PatientId, a.LibelleNormalise }).IsUnique();
        });
    }
}
