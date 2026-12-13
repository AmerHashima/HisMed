using HIS.Patients.Contracts.Patients;
using MediatR;

namespace HIS.Patients.Application.Patients.Queries;

public record GetPatientContactsQuery(Guid PatientId) : IRequest<IEnumerable<PatientContactDto>>;
