using HIS.Organization.Contracts.HospitalBranches;
using MediatR;

namespace HIS.Organization.Application.HospitalBranches.Queries;

public record GetHospitalBranchByIdQuery(Guid Id) : IRequest<HospitalBranchDto?>;