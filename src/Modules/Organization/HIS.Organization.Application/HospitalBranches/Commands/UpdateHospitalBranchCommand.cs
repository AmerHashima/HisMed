using HIS.Organization.Contracts.HospitalBranches;
using MediatR;

namespace HIS.Organization.Application.HospitalBranches.Commands;

public record UpdateHospitalBranchCommand(UpdateHospitalBranchDto HospitalBranch) : IRequest<HospitalBranchDto>;