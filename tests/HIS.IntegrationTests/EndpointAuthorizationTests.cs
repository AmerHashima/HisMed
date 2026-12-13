using FluentAssertions;
using HIS.Security.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace HIS.IntegrationTests;

public class EndpointAuthorizationTests(HisApiFactory factory) : IClassFixture<HisApiFactory>
{
    /// <summary>No patient, user or business data behind these.</summary>
    private static readonly string[] Anonymous =
    [
        "/", "/health", "/api/health", "/api/health/ready", "api/Health", "api/Health/detailed", "api/Health/ready", "api/Health/live",
        "/api/localization/", "/api/localization/{language}", "api/Auth/login", "api/Auth/register", "api/Auth/refresh"
    ];

    /// <summary>The signed-in user acts on their own account, so there is nothing to grant.</summary>
    private static readonly string[] OwnAccount =
        ["api/Auth/logout", "api/Auth/change-password", "/api/security/me/permissions", "/api/v1/me/branches"];

    [Fact]
    public void Every_Endpoint_Should_Require_A_Known_Permission()
    {
        var known = PermissionCatalog.All.Select(permission => permission.Code).ToHashSet();
        var endpoints = factory.Services.GetServices<EndpointDataSource>()
            .SelectMany(source => source.Endpoints)
            .OfType<RouteEndpoint>()
            .Select(endpoint => (
                Route: endpoint.RoutePattern.RawText!,
                endpoint.DisplayName,
                Policies: endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>()))
            .ToArray();

        endpoints.Should().HaveCountGreaterThan(100);
        endpoints
            .Where(endpoint => !Anonymous.Contains(endpoint.Route))
            .Where(endpoint => !(OwnAccount.Contains(endpoint.Route) && endpoint.Policies.Count != 0))
            .Where(endpoint => !endpoint.Policies.Any(data => data.Policy is not null && known.Contains(data.Policy)))
            .Select(endpoint => $"{endpoint.DisplayName} ({endpoint.Route})")
            .Should().BeEmpty();
    }

    [Fact]
    public void Permission_Codes_And_Constants_Should_Match()
    {
        var constants = typeof(Permissions).GetFields().Select(field => (string)field.GetRawConstantValue()!).ToArray();

        PermissionCatalog.All.Select(permission => permission.Code).Should().BeEquivalentTo(constants).And.OnlyHaveUniqueItems();
    }
}
