using HIS.Patients.Contracts.Patients;
using MediatR;

namespace HIS.Patients.Application.Patients.Queries;

public record GetPatientAddressesQuery(Guid PatientId) : IRequest<IEnumerable<PatientAddressDto>>;
