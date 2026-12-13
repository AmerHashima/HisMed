using HIS.Patients.Contracts.Patients;
using MediatR;

namespace HIS.Patients.Application.Patients.Commands;

public record UpdatePatientCommand(UpdatePatientDto Patient) : IRequest<PatientDto>;