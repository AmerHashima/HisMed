using HIS.Contracts.Querying;
using HIS.Organization.Contracts.HospitalBranches;
using MediatR;

namespace HIS.Organization.Application.HospitalBranches.Queries;

public record GetHospitalBranchDataQuery(QueryRequest QueryRequest) : IRequest<PagedResult<HospitalBranchDto>>;