using FluentAssertions;
using NetArchTest.Rules;

namespace HIS.ArchitectureTests;

public class DependencyTests
{
    [Theory]
    [InlineData("Handler", "Handlers")]
    [InlineData("Command", "Commands")]
    [InlineData("Query", "Queries")]
    public void Application_Types_Should_Live_In_Their_Feature_Folder(string suffix, string folder)
    {
        foreach (var application in HisAssemblies.Layer("Application"))
        {
            var misplaced = Types.InAssembly(application.Assembly)
                .That()
                .HaveNameEndingWith(suffix)
                .GetTypes()
                .Where(type => !type.Namespace!.EndsWith($".{folder}", StringComparison.Ordinal))
                .Select(type => type.FullName);

            misplaced.Should().BeEmpty(application.ToString());
        }
    }

    [Fact]
    public void Types_Should_Use_Their_Project_Namespace()
    {
        foreach (var module in HisAssemblies.Modules)
        {
            module.Assembly.GetExportedTypes()
                .Where(type => !type.Namespace!.StartsWith(module.ToString(), StringComparison.Ordinal))
                .Select(type => type.FullName)
                .Should().BeEmpty(module.ToString());
        }
    }
}
