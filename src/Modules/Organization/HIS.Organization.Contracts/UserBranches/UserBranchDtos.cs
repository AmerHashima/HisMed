namespace HIS.Organization.Contracts.UserBranches;

public sealed record UserBranchDto(Guid BranchId, string Code, string Name, string? NameAr, bool IsDefault);

/// <param name="AllBranches">The user holds the permission to work everywhere, so the list is every active branch.</param>
public sealed record UserBranchesDto(Guid UserId, bool AllBranches, IReadOnlyCollection<UserBranchDto> Branches);

public sealed record ReplaceUserBranchesRequest(IReadOnlyCollection<Guid> BranchIds, Guid? DefaultBranchId);
