using HIS.Patients.Contracts.Patients;
using MediatR;

namespace HIS.Patients.Application.Patients.Queries;

public record GetPatientInsurancesQuery(Guid PatientId) : IRequest<IEnumerable<PatientInsuranceDto>>;
