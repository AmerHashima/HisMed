using MediatR;

namespace HIS.Patients.Application.Patients.Commands;

public record DeletePatientContactCommand(Guid Id) : IRequest<bool>;
