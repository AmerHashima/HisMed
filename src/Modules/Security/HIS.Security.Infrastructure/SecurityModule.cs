using System.Security.Claims;
using HIS.Contracts;
using HIS.Infrastructure.Common.Modules;
using HIS.Security.Application.Abstractions;
using HIS.Security.Application.Mappings;
using HIS.Security.Contracts;
using HIS.Security.Infrastructure.Persistence.Repositories;
using HIS.Security.Infrastructure.Persistence;
using HIS.Security.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;

namespace HIS.Security.Infrastructure;

public static class SecurityModule
{
    public static IServiceCollection AddSecurityModule(this IServiceCollection services)
    {
        services.AddModuleApplication(typeof(RoleProfile).Assembly);
        services.AddModuleModel<SecurityModelConfiguration>();
        services.AddModuleSeeder<RoleSeeder>();

        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IRoleReferenceService, RoleReferenceService>();
        services.AddScoped<UserRoleReader>();
        services.AddScoped<IUserPermissionService, UserPermissionService>();
        services.AddSingleton<IAuthorizationPolicyProvider, DynamicPermissionPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
        return services;
    }

    public static IEndpointRouteBuilder MapSecurityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RoleEndpointMappings.Map(endpoints);

        endpoints.MapGet("/api/security/me/permissions", GetCurrentUserSecurity)
            .WithName("GetCurrentUserSecurity")
            .WithTags("Security")
            .RequireAuthorization()
            .Produces<ApiResponse<CurrentUserSecurity>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);

        return endpoints;
    }

    private static async Task<IResult> GetCurrentUserSecurity(
        ClaimsPrincipal principal,
        IUserPermissionService permissionService,
        UserRoleReader currentRole,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(
                principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue("sub"),
                out var userId))
            return Results.Unauthorized();

        if (await currentRole.FindAsync(userId, cancellationToken) is not { } role)
            return Results.Unauthorized();

        var permissions = await permissionService.GetPermissionsAsync(userId, cancellationToken);
        var data = new CurrentUserSecurity(userId, role.RoleId, role.RoleName, permissions.Order().ToArray());
        var response = ApiResponse<CurrentUserSecurity>.Ok(data, "Permissions retrieved successfully") with
        {
            TraceId = context.TraceIdentifier
        };
        return Results.Ok(response);
    }
}
