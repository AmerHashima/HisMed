using HIS.Organization.Contracts.HospitalBranches;
using MediatR;

namespace HIS.Organization.Application.HospitalBranches.Commands;

public record CreateHospitalBranchCommand(CreateHospitalBranchDto HospitalBranch) : IRequest<HospitalBranchDto>;