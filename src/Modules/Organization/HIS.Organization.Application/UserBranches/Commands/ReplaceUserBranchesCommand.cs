using HIS.Application.Common;
using HIS.Organization.Contracts.UserBranches;

namespace HIS.Organization.Application.UserBranches.Commands;

public sealed record ReplaceUserBranchesCommand(Guid UserId, ReplaceUserBranchesRequest Request) : ICommand;
