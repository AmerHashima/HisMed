using MediatR;

namespace HIS.Patients.Application.Patients.Commands;

public record DeletePatientAddressCommand(Guid Id) : IRequest<bool>;
