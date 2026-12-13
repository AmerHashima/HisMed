using MediatR;

namespace HIS.Practitioners.Application.Doctors.Commands;

public record DeleteDoctorCommand(Guid Id) : IRequest<bool>;