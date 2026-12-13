using HIS.Contracts.Querying;
using HIS.Patients.Contracts.Patients;
using MediatR;

namespace HIS.Patients.Application.Patients.Queries;

public record GetPatientDataQuery(QueryRequest QueryRequest) : IRequest<PagedResult<PatientDto>>;