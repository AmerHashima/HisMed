using FluentAssertions;
using System.Reflection;

namespace HIS.ArchitectureTests;

public sealed class ModularArchitectureTests
{
    // Transitional: these entities still share navigation properties inside the single HISDbContext.
    // Shrink this list as modules move to ids + Contracts; adding to it needs a documented decision
    // (docs/architecture.md).
    private static readonly Dictionary<string, string[]> AllowedDomainReferences = new()
    {
        ["Identity"] = ["ReferenceData", "Security"],
        ["Patients"] = ["ReferenceData", "Organization"],
        ["Practitioners"] = ["ReferenceData", "Organization", "Identity"],
        ["Scheduling"] = ["ReferenceData", "Organization", "Patients", "Practitioners"],
        ["Clinical"] = ["Organization", "Patients", "Practitioners", "Scheduling"]
    };

    [Fact]
    public void Expected_Modules_Are_Present()
    {
        HisAssemblies.Modules.Select(module => module.Module).Distinct().Should().BeEquivalentTo(
            "Core", "Localization", "ReferenceData", "Security", "Identity", "Organization",
            "Patients", "Practitioners", "Scheduling", "Clinical");
    }

    [Fact]
    public void SharedKernel_And_Contracts_Should_Not_Depend_On_Frameworks_Or_Other_Projects()
    {
        foreach (var name in new[] { "HIS.SharedKernel", "HIS.Contracts" })
        {
            Assembly.Load(name).GetReferencedAssemblies()
                .Select(reference => reference.Name!)
                .Should().NotContain(reference => IsFramework(reference) || reference.StartsWith("HIS."), name);
        }
    }

    [Fact]
    public void Building_Blocks_Should_Not_Depend_On_Modules()
    {
        foreach (var name in new[] { "HIS.Application.Common", "HIS.Infrastructure.Common" })
        {
            Assembly.Load(name).GetReferencedAssemblies()
                .Select(reference => reference.Name!)
                .Should().NotContain(reference => HisAssemblies.Modules.Any(module => module.ToString() == reference), name);
        }
    }

    [Fact]
    public void Domain_Should_Not_Depend_On_Frameworks_Or_Outer_Layers()
    {
        foreach (var domain in HisAssemblies.Layer("Domain"))
        {
            domain.References.Should().NotContain(
                reference => IsFramework(reference) ||
                             (reference.StartsWith("HIS.") && reference != "HIS.SharedKernel" && !reference.EndsWith(".Domain")),
                domain.ToString());
        }
    }

    [Fact]
    public void Domain_Should_Only_Reference_The_Documented_Transitional_Domains()
    {
        foreach (var domain in HisAssemblies.Layer("Domain"))
        {
            domain.ForeignReferences.Select(reference => reference.Module)
                .Should().BeSubsetOf(AllowedDomainReferences.GetValueOrDefault(domain.Module, []), domain.ToString());
        }
    }

    [Fact]
    public void Contracts_Should_Only_Depend_On_Contracts()
    {
        foreach (var contracts in HisAssemblies.Layer("Contracts"))
        {
            contracts.References.Should().NotContain(
                reference => IsFramework(reference) || (reference.StartsWith("HIS.") && !reference.EndsWith("Contracts")),
                contracts.ToString());
        }
    }

    [Fact]
    public void Application_Should_Not_Depend_On_Infrastructure_Or_Web()
    {
        foreach (var application in HisAssemblies.Layer("Application"))
        {
            application.References.Should().NotContain(
                reference => reference.Contains(".Infrastructure") ||
                             reference == "HIS.Api" ||
                             reference.StartsWith("Microsoft.AspNetCore") ||
                             reference.StartsWith("Microsoft.EntityFrameworkCore.SqlServer"),
                application.ToString());
        }
    }

    [Fact]
    public void Modules_Should_Only_Use_Other_Modules_Through_Contracts()
    {
        foreach (var assembly in HisAssemblies.Modules.Where(module => module.Layer != "Domain"))
        {
            var reachableDomains = ReachableDomains(assembly.Module);

            assembly.ForeignReferences.Should().OnlyContain(
                reference => reference.Layer == "Contracts" ||
                             (reference.Layer == "Domain" && reachableDomains.Contains(reference.Module)),
                assembly.ToString());
        }
    }

    private static HashSet<string> ReachableDomains(string module)
    {
        var reachable = new HashSet<string>();
        var pending = new Stack<string>([module]);
        while (pending.TryPop(out var current))
        {
            foreach (var next in AllowedDomainReferences.GetValueOrDefault(current, []).Where(reachable.Add))
                pending.Push(next);
        }

        return reachable;
    }

    private static bool IsFramework(string reference) =>
        reference.StartsWith("Microsoft.EntityFrameworkCore") ||
        reference.StartsWith("Microsoft.AspNetCore") ||
        reference.StartsWith("Microsoft.IdentityModel") ||
        reference.StartsWith("System.IdentityModel") ||
        reference.StartsWith("FluentValidation") ||
        reference.StartsWith("MediatR");
}
