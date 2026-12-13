using MediatR;

namespace HIS.Patients.Application.Patients.Commands;

public record DeletePatientInsuranceCommand(Guid Id) : IRequest<bool>;
