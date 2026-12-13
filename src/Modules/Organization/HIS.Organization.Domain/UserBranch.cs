namespace HIS.Organization.Domain;

/// <summary>A branch the user may work in.</summary>
public sealed class UserBranch
{
    public Guid UserId { get; init; }
    public Guid BranchId { get; init; }
    public bool IsDefault { get; set; }
    public DateTimeOffset AssignedAt { get; init; }
    public Guid? AssignedBy { get; init; }
}
