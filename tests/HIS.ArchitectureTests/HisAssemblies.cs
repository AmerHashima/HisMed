using System.Reflection;

namespace HIS.ArchitectureTests;

/// <summary>The solution's assemblies, discovered from the host's output so new modules are covered automatically.</summary>
internal static class HisAssemblies
{
    private static readonly string[] BuildingBlocks =
        ["HIS.SharedKernel", "HIS.Contracts", "HIS.Application.Common", "HIS.Infrastructure.Common"];

    public static readonly Assembly Host = Assembly.Load("HIS.Api");

    public static readonly IReadOnlyCollection<ModuleAssembly> Modules = Directory
        .GetFiles(AppContext.BaseDirectory, "HIS.*.dll")
        .Select(path => Path.GetFileNameWithoutExtension(path))
        .Where(name => name != "HIS.Api" && !name.EndsWith("Tests", StringComparison.Ordinal) && !BuildingBlocks.Contains(name))
        .Select(ModuleAssembly.Load)
        .ToArray();

    public static IEnumerable<ModuleAssembly> Layer(string layer) => Modules.Where(module => module.Layer == layer);
}

internal sealed record ModuleAssembly(string Module, string Layer, Assembly Assembly)
{
    public static ModuleAssembly Load(string name)
    {
        var parts = name.Split('.');
        return new ModuleAssembly(parts[1], parts[2], Assembly.Load(name));
    }

    /// <summary>Assemblies of other modules that this one really uses.</summary>
    public IEnumerable<(string Module, string Layer)> ForeignReferences => References
        .Where(name => HisAssemblies.Modules.Any(module => module.Assembly.GetName().Name == name))
        .Select(name => name.Split('.'))
        .Select(parts => (Module: parts[1], Layer: parts[2]))
        .Where(reference => reference.Module != Module);

    public IEnumerable<string> References => Assembly.GetReferencedAssemblies().Select(reference => reference.Name!);

    public override string ToString() => $"HIS.{Module}.{Layer}";
}
