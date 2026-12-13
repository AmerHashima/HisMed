using HIS.Clinical.Contracts.Prescriptions;
using MediatR;

namespace HIS.Clinical.Application.Prescriptions.Commands;

public record CreatePrescriptionCommand(CreatePrescriptionDto Prescription) : IRequest<PrescriptionDto>;