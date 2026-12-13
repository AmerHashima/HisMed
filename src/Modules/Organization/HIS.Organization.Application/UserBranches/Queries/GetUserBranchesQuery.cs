using HIS.Application.Common;
using HIS.Organization.Contracts.UserBranches;

namespace HIS.Organization.Application.UserBranches.Queries;

public sealed record GetUserBranchesQuery(Guid UserId) : IQuery<UserBranchesDto>;
