using HIS.Patients.Contracts.Patients;
using MediatR;

namespace HIS.Patients.Application.Patients.Commands;

public record CreatePatientAttachmentCommand(CreatePatientAttachmentDto Attachment) : IRequest<PatientAttachmentDto>;
