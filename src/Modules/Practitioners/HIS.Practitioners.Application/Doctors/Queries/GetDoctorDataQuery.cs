using HIS.Contracts.Querying;
using HIS.Practitioners.Contracts.Doctors;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Queries;

public record GetDoctorDataQuery(QueryRequest QueryRequest) : IRequest<PagedResult<DoctorDto>>;