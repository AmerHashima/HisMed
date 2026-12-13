using System.Security.Claims;
using HIS.Security.Contracts;
using HIS.Security.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace HIS.Security.Infrastructure;

public sealed class HasPermissionAttribute(string permission) : AuthorizeAttribute(permission);

public sealed record PermissionRequirement(string Permission) : IAuthorizationRequirement;

public sealed class DynamicPermissionPolicyProvider(IOptions<AuthorizationOptions> options)
    : DefaultAuthorizationPolicyProvider(options)
{
    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName) =>
        await base.GetPolicyAsync(policyName)
        ?? new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddRequirements(new PermissionRequirement(policyName))
            .Build();
}

internal sealed class PermissionAuthorizationHandler(IUserPermissionService permissions)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (!TryGetUserId(context.User, out var userId))
            return;

        if (await permissions.HasPermissionAsync(userId, requirement.Permission, CancellationToken.None))
            context.Succeed(requirement);
    }

    private static bool TryGetUserId(ClaimsPrincipal principal, out Guid userId) =>
        Guid.TryParse(
            principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue("sub"),
            out userId);
}

internal sealed class UserPermissionService(UserRoleReader roles) : IUserPermissionService
{
    public async Task<IReadOnlySet<string>> GetPermissionsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var roleName = (await roles.FindAsync(userId, cancellationToken))?.RoleName;

        if (string.IsNullOrWhiteSpace(roleName))
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (roleName.Equals("System Admin", StringComparison.OrdinalIgnoreCase) ||
            roleName.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            return Permissions.All;

        return RoleDefaults(roleName);
    }

    public async Task<bool> HasPermissionAsync(
        Guid userId,
        string permission,
        CancellationToken cancellationToken = default) =>
        (await GetPermissionsAsync(userId, cancellationToken)).Contains(permission);

    private static IReadOnlySet<string> RoleDefaults(string roleName)
    {
        var permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (roleName.Contains("Doctor", StringComparison.OrdinalIgnoreCase))
        {
            permissions.UnionWith([
                Permissions.LookupsView,
                Permissions.PatientsView,
                Permissions.AppointmentsView,
                Permissions.ClinicalView,
                Permissions.ClinicalManage
            ]);
        }
        else if (roleName.Contains("Reception", StringComparison.OrdinalIgnoreCase))
        {
            permissions.UnionWith([
                Permissions.LookupsView,
                Permissions.PatientsView,
                Permissions.PatientsManage,
                Permissions.AppointmentsView,
                Permissions.AppointmentsManage
            ]);
        }
        else if (roleName.Contains("Nurse", StringComparison.OrdinalIgnoreCase))
        {
            permissions.UnionWith([
                Permissions.LookupsView,
                Permissions.PatientsView,
                Permissions.AppointmentsView,
                Permissions.ClinicalView
            ]);
        }

        return permissions;
    }
}
