using HIS.Patients.Contracts.Patients;
using MediatR;

namespace HIS.Patients.Application.Patients.Queries;

public record GetPatientByIdQuery(Guid Id) : IRequest<PatientDto?>;