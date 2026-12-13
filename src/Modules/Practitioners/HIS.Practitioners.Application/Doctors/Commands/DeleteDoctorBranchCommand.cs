using MediatR;

namespace HIS.Practitioners.Application.Doctors.Commands;

public record DeleteDoctorBranchCommand(Guid Id) : IRequest<bool>;
