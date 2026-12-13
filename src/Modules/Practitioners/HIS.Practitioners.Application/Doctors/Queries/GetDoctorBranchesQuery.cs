using HIS.Practitioners.Contracts.Doctors;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Queries;

public record GetDoctorBranchesQuery(Guid DoctorId) : IRequest<IEnumerable<DoctorBranchDto>>;
