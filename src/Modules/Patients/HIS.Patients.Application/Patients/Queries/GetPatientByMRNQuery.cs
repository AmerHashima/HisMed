using HIS.Patients.Contracts.Patients;
using MediatR;

namespace HIS.Patients.Application.Patients.Queries;

public record GetPatientByMRNQuery(string MRN) : IRequest<PatientDto?>;