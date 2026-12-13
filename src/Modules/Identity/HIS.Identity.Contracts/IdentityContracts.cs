namespace HIS.Identity.Contracts;

public sealed record IdentityReference(Guid Id, string Username, string FullName, Guid? RoleId, bool IsActive);

public interface IIdentityReferenceService
{
    Task<IdentityReference?> FindAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<bool> AnyInRoleAsync(Guid roleId, CancellationToken cancellationToken = default);
}

/// <summary>Lets the host reject an access token whose session was ended before the token expired.</summary>
public interface ISessionValidator
{
    Task<bool> IsActiveAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default);
}
