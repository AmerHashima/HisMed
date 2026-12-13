using HIS.Organization.Contracts.HospitalBranches;
using MediatR;

namespace HIS.Organization.Application.HospitalBranches.Queries;

public record GetHospitalBranchListQuery(bool ActiveOnly = true) : IRequest<IEnumerable<HospitalBranchDto>>;