using HIS.Application.Common;
using HIS.Organization.Contracts.HospitalBranches;

namespace HIS.Organization.Application.HospitalBranches.Commands;

public sealed record SaveBranchSettingsCommand(Guid BranchId, SaveBranchSettingsRequest Request) : ICommand<BranchSettingsDto>;
