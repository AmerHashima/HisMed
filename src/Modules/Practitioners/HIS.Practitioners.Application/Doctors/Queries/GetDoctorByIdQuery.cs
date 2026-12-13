using HIS.Practitioners.Contracts.Doctors;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Queries;

public record GetDoctorByIdQuery(Guid Id) : IRequest<DoctorDto?>;