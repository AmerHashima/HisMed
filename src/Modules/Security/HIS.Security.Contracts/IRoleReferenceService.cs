namespace HIS.Security.Contracts;

/// <summary>Lets other modules check a role reference without touching the Security tables.</summary>
public interface IRoleReferenceService
{
    Task<bool> ExistsAsync(Guid roleId, CancellationToken cancellationToken = default);
}
