using HIS.Practitioners.Contracts.Doctors;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Queries;

public record GetDoctorListQuery(
    bool ActiveOnly = true,
    Guid? SpecialtyId = null,
    Guid? BranchId = null
) : IRequest<IEnumerable<DoctorDto>>;