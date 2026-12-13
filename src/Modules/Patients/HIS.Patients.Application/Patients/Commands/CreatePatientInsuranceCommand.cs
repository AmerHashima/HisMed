using HIS.Patients.Contracts.Patients;
using MediatR;

namespace HIS.Patients.Application.Patients.Commands;

public record CreatePatientInsuranceCommand(CreatePatientInsuranceDto Insurance) : IRequest<PatientInsuranceDto>;
