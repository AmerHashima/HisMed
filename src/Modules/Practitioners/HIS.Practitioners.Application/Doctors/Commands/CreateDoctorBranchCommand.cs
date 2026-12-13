using HIS.Practitioners.Contracts.Doctors;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Commands;

public record CreateDoctorBranchCommand(CreateDoctorBranchDto DoctorBranch) : IRequest<DoctorBranchDto>;
