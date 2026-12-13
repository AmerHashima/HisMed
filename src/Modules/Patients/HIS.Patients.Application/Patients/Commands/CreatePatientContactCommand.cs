using HIS.Patients.Contracts.Patients;
using MediatR;

namespace HIS.Patients.Application.Patients.Commands;

public record CreatePatientContactCommand(CreatePatientContactDto Contact) : IRequest<PatientContactDto>;
