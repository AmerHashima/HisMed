using MediatR;

namespace HIS.Practitioners.Application.Doctors.Commands;

public record DeleteDoctorAttachmentCommand(Guid Id) : IRequest<bool>;
