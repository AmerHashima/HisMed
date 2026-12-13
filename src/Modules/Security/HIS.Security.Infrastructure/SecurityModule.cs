using System.Security.Claims;
using HIS.Contracts;
using HIS.Infrastructure.Common;
using HIS.Infrastructure.Common.Modules;
using HIS.Infrastructure.Common.Web;
using HIS.Security.Application.AccessControl.Commands;
using HIS.Security.Application.AccessControl.Queries;
using HIS.Security.Application.Abstractions;
using HIS.Security.Application.Mappings;
using HIS.Security.Contracts;
using HIS.Security.Infrastructure.Persistence.Repositories;
using HIS.Security.Infrastructure.Persistence;
using HIS.Security.Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace HIS.Security.Infrastructure;

public static class SecurityModule
{
    public static IServiceCollection AddSecurityModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleApplication(typeof(RoleProfile).Assembly);
        services.AddModuleModel<SecurityModelConfiguration>();
        services.AddModuleDbContext<SecurityDbContext>(configuration, SecurityDbContext.Schema);
        services.AddScoped<ISecurityDbContext>(provider => provider.GetRequiredService<SecurityDbContext>());
        services.AddModuleSeeder<RoleSeeder>();
        services.AddModuleSeeder<PermissionSeeder>();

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

        var group = endpoints.MapGroup("/api/security").WithTags("Security");

        group.MapGet("/me/permissions", GetCurrentUserSecurity)
            .WithName("GetCurrentUserSecurity")
            .RequireAuthorization()
            .Produces<ApiResponse<CurrentUserSecurity>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);

        group.MapGet("/permissions", GetCatalog)
            .RequireAuthorization(Permissions.RolesView);

        group.MapGet("/roles/{roleId:guid}/permissions", GetRolePermissions)
            .RequireAuthorization(Permissions.RolesView);
        group.MapPut("/roles/{roleId:guid}/permissions", ReplaceRolePermissions)
            .ValidateBody<ReplaceRolePermissionsRequest>()
            .RequireAuthorization(Permissions.RolesAssignPermissions);

        group.MapGet("/users/{userId:guid}/permissions", GetUserPermissions)
            .RequireAuthorization(Permissions.UserPermissionsManage);
        group.MapPut("/users/{userId:guid}/permissions", ReplaceUserPermissions)
            .ValidateBody<ReplaceUserPermissionsRequest>()
            .RequireAuthorization(Permissions.UserPermissionsManage);

        return endpoints;
    }

    private static IResult GetCatalog() => ApiHttpResponses.Ok(
        PermissionCatalog.All.Select(permission => new PermissionDto(
            permission.Code, permission.ModuleCode, permission.NameEn, permission.NameAr)).ToArray(),
        "Permissions retrieved successfully");

    private static async Task<IResult> GetRolePermissions(Guid roleId, ISender sender, CancellationToken cancellationToken) =>
        ApiHttpResponses.From(await sender.Send(new GetRolePermissionsQuery(roleId), cancellationToken));

    private static async Task<IResult> ReplaceRolePermissions(
        Guid roleId, ReplaceRolePermissionsRequest request, ISender sender, CancellationToken cancellationToken) =>
        ApiHttpResponses.From(await sender.Send(new ReplaceRolePermissionsCommand(roleId, request), cancellationToken));

    private static async Task<IResult> GetUserPermissions(Guid userId, ISender sender, CancellationToken cancellationToken) =>
        ApiHttpResponses.From(await sender.Send(new GetUserPermissionsQuery(userId), cancellationToken));

    private static async Task<IResult> ReplaceUserPermissions(
        Guid userId, ReplaceUserPermissionsRequest request, ISender sender, CancellationToken cancellationToken) =>
        ApiHttpResponses.From(await sender.Send(new ReplaceUserPermissionsCommand(userId, request), cancellationToken));

    private static async Task<IResult> GetCurrentUserSecurity(
        ClaimsPrincipal principal,
        IUserPermissionService permissionService,
        UserRoleReader currentRole,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        if (principal.GetUserId() is not { } userId)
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
