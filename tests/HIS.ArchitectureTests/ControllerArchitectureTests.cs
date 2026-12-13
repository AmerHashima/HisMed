using FluentAssertions;
using HIS.Api.Controllers;
using HIS.Infrastructure.Common.Web;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace HIS.ArchitectureTests;

public class ControllerArchitectureTests
{
    private static readonly Type[] ControllerTypes = HisAssemblies.Layer("Infrastructure")
        .Select(module => module.Assembly)
        .Append(HisAssemblies.Host)
        .SelectMany(assembly => assembly.GetTypes())
        .Where(type => !type.IsAbstract && typeof(ControllerBase).IsAssignableFrom(type))
        .ToArray();

    [Fact]
    public void Host_Should_Only_Contain_The_Health_Controller()
    {
        ControllerTypes.Where(type => type.Assembly == HisAssemblies.Host)
            .Should().Equal(typeof(HealthController));
    }

    [Fact]
    public void Controllers_Should_Follow_The_Conventions()
    {
        ControllerTypes.Should().HaveCountGreaterThan(1);
        ControllerTypes.Should().OnlyContain(type =>
            type.IsPublic &&
            type.Name.EndsWith("Controller", StringComparison.Ordinal) &&
            type.Namespace!.EndsWith(".Controllers", StringComparison.Ordinal) &&
            typeof(BaseApiController).IsAssignableFrom(type));
    }

    [Fact]
    public void Controllers_Should_Have_Route_Attribute()
    {
        ControllerTypes.Should().OnlyContain(type => type.GetCustomAttribute<RouteAttribute>() != null);
    }

    [Fact]
    public void Controllers_Should_Not_Inject_DbContexts_Or_Repositories()
    {
        // The operational health endpoint probes the shared DbContext directly.
        ControllerTypes
            .Where(type => type != typeof(HealthController))
            .SelectMany(type => type.GetConstructors())
            .SelectMany(constructor => constructor.GetParameters())
            .Where(parameter =>
                parameter.ParameterType.Name.EndsWith("DbContext", StringComparison.Ordinal) ||
                parameter.ParameterType.Name.EndsWith("Repository", StringComparison.Ordinal))
            .Should().BeEmpty();
    }
}
