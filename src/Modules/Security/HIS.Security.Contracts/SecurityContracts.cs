namespace HIS.Security.Contracts;

public sealed record CurrentUserSecurity(
    Guid UserId,
    Guid? RoleId,
    string? RoleName,
    IReadOnlyCollection<string> Permissions);

public sealed record PermissionDto(string Code, string ModuleCode, string NameEn, string NameAr);

public sealed record RolePermissionsDto(Guid RoleId, string RoleName, bool IsAdministrator, IReadOnlyCollection<string> Permissions);

public sealed record ReplaceRolePermissionsRequest(IReadOnlyCollection<string> Permissions);

/// <param name="Effect">Allow or Deny.</param>
public sealed record UserPermissionExceptionDto(
    string PermissionCode,
    string Effect,
    DateTimeOffset? ValidFrom,
    DateTimeOffset? ValidTo);

public sealed record UserPermissionsDto(
    Guid UserId,
    string? RoleName,
    IReadOnlyCollection<UserPermissionExceptionDto> Exceptions,
    IReadOnlyCollection<string> EffectivePermissions);

public sealed record ReplaceUserPermissionsRequest(IReadOnlyCollection<UserPermissionExceptionDto> Exceptions);

public interface IUserPermissionService
{
    Task<IReadOnlySet<string>> GetPermissionsAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken = default);

    /// <summary>
    /// True when the user holds everything the role holds. Giving someone a role, or changing the account of
    /// someone who has it, needs this; otherwise user management would be a way to gain more access.
    /// </summary>
    Task<bool> CoversRoleAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default);
}
