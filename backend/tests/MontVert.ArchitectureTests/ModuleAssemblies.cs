using System.Reflection;

namespace MontVert.ArchitectureTests;

/// <summary>Charge les assemblies de chaque module par convention de nommage.</summary>
internal static class ModuleAssemblies
{
    public static readonly string[] Modules =
    [
        "Admission", "DossierPatient", "Consultation", "Restauration", "Logistique",
        "IdentiteAcces", "Audit",
    ];

    public static Assembly Core(string module) => Assembly.Load($"MontVert.{module}.Core");

    public static Assembly Contracts(string module) => Assembly.Load($"MontVert.{module}.Contracts");

    /// <summary>Namespaces internes (Core) d'un module : MontVert.{Module} sauf MontVert.{Module}.Contracts.</summary>
    public static string CoreNamespace(string module) => $"MontVert.{module}";

    public static IEnumerable<object[]> AllModules() => Modules.Select(m => new object[] { m });
}
