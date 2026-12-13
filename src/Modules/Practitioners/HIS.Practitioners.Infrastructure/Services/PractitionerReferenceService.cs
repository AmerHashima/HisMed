using HIS.Practitioners.Application.Abstractions;
using HIS.Practitioners.Contracts;

namespace HIS.Practitioners.Infrastructure.Services;

internal sealed class PractitionerReferenceService(IDoctorRepository repository) : IPractitionerReferenceService
{
    public Task<bool> ExistsAsync(Guid practitionerId, CancellationToken cancellationToken = default) =>
        repository.ExistsAsync(practitionerId, cancellationToken);
}
