using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MontVert.DossierPatient.Infrastructure;

/// <summary>Utilisé uniquement par « dotnet ef migrations add » (aucune connexion réelle n'est ouverte).</summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DossierPatientDbContext>
{
    public DossierPatientDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DossierPatientDbContext>()
            .UseNpgsql("Host=localhost;Database=design_time_only", npgsql =>
                npgsql.MigrationsHistoryTable("__ef_migrations_history", DossierPatientDbContext.Schema))
            .Options;
        return new DossierPatientDbContext(options);
    }
}
