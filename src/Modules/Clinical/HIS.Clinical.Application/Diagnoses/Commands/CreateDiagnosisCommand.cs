using HIS.Clinical.Contracts.Diagnoses;
using MediatR;

namespace HIS.Clinical.Application.Diagnoses.Commands;

public record CreateDiagnosisCommand(CreateDiagnosisDto Diagnosis) : IRequest<DiagnosisDto>;