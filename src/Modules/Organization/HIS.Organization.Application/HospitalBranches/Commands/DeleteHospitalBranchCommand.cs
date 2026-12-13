using MediatR;

namespace HIS.Organization.Application.HospitalBranches.Commands;

public record DeleteHospitalBranchCommand(Guid Id) : IRequest<bool>;