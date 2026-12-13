using HIS.Patients.Application.Abstractions;
using HIS.Patients.Contracts;

namespace HIS.Patients.Infrastructure.Services;

internal sealed class PatientReferenceService(IPatientRepository repository) : IPatientReferenceService
{
    public Task<bool> ExistsAsync(Guid patientId, CancellationToken cancellationToken = default) =>
        repository.ExistsAsync(patientId, cancellationToken);
}
