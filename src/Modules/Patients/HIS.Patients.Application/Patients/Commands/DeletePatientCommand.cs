using MediatR;

namespace HIS.Patients.Application.Patients.Commands;

public record DeletePatientCommand(Guid Id) : IRequest<bool>;