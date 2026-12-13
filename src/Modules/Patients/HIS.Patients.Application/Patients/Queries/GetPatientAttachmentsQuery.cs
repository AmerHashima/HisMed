using HIS.Patients.Contracts.Patients;
using MediatR;

namespace HIS.Patients.Application.Patients.Queries;

public record GetPatientAttachmentsQuery(Guid PatientId) : IRequest<IEnumerable<PatientAttachmentDto>>;
