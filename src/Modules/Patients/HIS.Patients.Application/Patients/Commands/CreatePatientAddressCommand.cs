using HIS.Patients.Contracts.Patients;
using MediatR;

namespace HIS.Patients.Application.Patients.Commands;

public record CreatePatientAddressCommand(CreatePatientAddressDto Address) : IRequest<PatientAddressDto>;
