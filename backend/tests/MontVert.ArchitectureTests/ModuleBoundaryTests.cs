using NetArchTest.Rules;

namespace MontVert.ArchitectureTests;

/// <summary>
/// Garde-fous du monolithe modulaire (Dossier d'architecture §5.2, §6.3 ; risque R2 « dérive architecturale »).
/// Si un de ces tests échoue, ce n'est pas le test qu'il faut corriger, c'est la dépendance.
/// </summary>
public class ModuleBoundaryTests
{
    [Theory]
    [MemberData(nameof(ModuleAssemblies.AllModules), MemberType = typeof(ModuleAssemblies))]
    public void Core_ne_depend_pas_du_Core_d_un_autre_module(string module)
    {
        var interdits = ModuleAssemblies.Modules
            .Where(m => m != module)
            .SelectMany(CoreTypesOf)
            .ToArray();

        var result = Types.InAssembly(ModuleAssemblies.Core(module))
            .ShouldNot()
            .HaveDependencyOnAny(interdits)
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Theory]
    [MemberData(nameof(ModuleAssemblies.AllModules), MemberType = typeof(ModuleAssemblies))]
    public void Contracts_ne_dependent_d_aucun_Core(string module)
    {
        var interdits = ModuleAssemblies.Modules.SelectMany(CoreTypesOf).ToArray();

        var result = Types.InAssembly(ModuleAssemblies.Contracts(module))
            .ShouldNot()
            .HaveDependencyOnAny(interdits)
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Theory]
    [MemberData(nameof(ModuleAssemblies.AllModules), MemberType = typeof(ModuleAssemblies))]
    public void Seule_la_classe_Module_est_publique_dans_Core(string module)
    {
        // Exception unique : les migrations EF Core sont générées en public par l'outil dotnet-ef.
        // Elles restent inaccessibles aux autres modules, qui ne référencent jamais un projet Core.
        var publics = ModuleAssemblies.Core(module)
            .GetExportedTypes()
            .Where(t => t.Namespace?.EndsWith(".Migrations") != true)
            .Select(t => t.FullName ?? t.Name)
            .ToList();

        Assert.Equal(new List<string> { $"MontVert.{module}.{module}Module" }, publics);
    }

    [Fact]
    public void DossierPatient_est_source_de_verite_et_ne_connait_aucun_module_metier()
    {
        // §6.2 : « Il ne connaît pas les autres modules : c'est aux autres de l'interroger. »
        string[] metier = ["Admission", "Consultation", "Restauration", "Logistique"];
        var interdits = metier.Select(m => $"MontVert.{m}").ToArray();

        var result = Types.InAssembly(ModuleAssemblies.Core("DossierPatient"))
            .ShouldNot()
            .HaveDependencyOnAny(interdits)
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void Modules_transversaux_ne_connaissent_aucun_module_metier()
    {
        // §6.3 : les modules transversaux reçoivent des appels/événements sans savoir qui les émet.
        string[] metier = ["Admission", "DossierPatient", "Consultation", "Restauration", "Logistique"];
        var interdits = metier.Select(m => $"MontVert.{m}").ToArray();

        foreach (var transversal in new[] { "IdentiteAcces", "Audit" })
        {
            var result = Types.InAssembly(ModuleAssemblies.Core(transversal))
                .ShouldNot()
                .HaveDependencyOnAny(interdits)
                .GetResult();

            Assert.True(result.IsSuccessful, $"{transversal}: {Describe(result)}");
        }
    }

    /// <summary>
    /// Noms complets de tous les types (y compris internal) de l'assembly Core d'un module.
    /// On n'utilise pas le namespace « MontVert.{Module} » car NetArchTest compare par préfixe
    /// et attraperait aussi « MontVert.{Module}.Contracts », qui lui est autorisé.
    /// </summary>
    private static IEnumerable<string> CoreTypesOf(string module) =>
        ModuleAssemblies.Core(module)
            .GetTypes()
            .Where(t => t.FullName is not null && !t.FullName.Contains('<'))
            .Select(t => t.FullName!);

    private static string Describe(TestResult result) =>
        result.IsSuccessful
            ? "ok"
            : "Dépendances interdites : " + string.Join(", ", result.FailingTypeNames ?? []);
}
