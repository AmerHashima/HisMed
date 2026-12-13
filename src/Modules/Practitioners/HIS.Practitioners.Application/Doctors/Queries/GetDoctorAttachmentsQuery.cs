using HIS.Practitioners.Contracts.Doctors;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Queries;

public record GetDoctorAttachmentsQuery(Guid DoctorId) : IRequest<IEnumerable<DoctorAttachmentDto>>;
