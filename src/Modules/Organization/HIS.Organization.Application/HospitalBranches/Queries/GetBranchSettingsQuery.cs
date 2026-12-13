using HIS.Application.Common;
using HIS.Organization.Contracts.HospitalBranches;

namespace HIS.Organization.Application.HospitalBranches.Queries;

public sealed record GetBranchSettingsQuery(Guid BranchId) : IQuery<BranchSettingsDto>;
