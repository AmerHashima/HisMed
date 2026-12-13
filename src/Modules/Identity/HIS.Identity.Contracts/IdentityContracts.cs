namespace HIS.Identity.Contracts;
public sealed record IdentityReference(Guid Id, string Username, string FullName, Guid? RoleId, bool IsActive);
public interface IIdentityReferenceService
{
    Task<IdentityReference?> FindAsync(Guid userId, CancellationToken cancellationToken = default);
}
