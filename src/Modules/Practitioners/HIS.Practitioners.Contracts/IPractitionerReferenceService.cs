namespace HIS.Practitioners.Contracts;

/// <summary>Lets other modules check a practitioner reference without touching the Practitioners tables.</summary>
public interface IPractitionerReferenceService
{
    Task<bool> ExistsAsync(Guid practitionerId, CancellationToken cancellationToken = default);
}
