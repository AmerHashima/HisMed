namespace HIS.Organization.Contracts;

/// <summary>Lets other modules check a branch reference without touching the Organization tables.</summary>
public interface IBranchReferenceService
{
    Task<bool> ExistsAsync(Guid branchId, CancellationToken cancellationToken = default);
}

/// <summary>The branches a user may work in.</summary>
public sealed record BranchScope(bool All, IReadOnlyCollection<Guid> BranchIds)
{
    /// <summary>Records saved without a branch belong to nobody in particular and stay visible to everyone.</summary>
    public bool Includes(Guid? branchId) => All || branchId is not { } id || BranchIds.Contains(id);
}

/// <summary>
/// Branch ids sent by a client are not proof of access. Modules filter and check their records with this scope.
/// </summary>
public interface IBranchAccessService
{
    Task<BranchScope> GetScopeAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<BranchScope> GetCurrentScopeAsync(CancellationToken cancellationToken = default);
}
