using MediatR;

namespace HIS.Patients.Application.Patients.Commands;

public record DeletePatientAttachmentCommand(Guid Id) : IRequest<bool>;
