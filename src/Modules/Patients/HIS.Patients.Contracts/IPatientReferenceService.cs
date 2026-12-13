namespace HIS.Patients.Contracts;

/// <summary>Lets other modules check a patient reference without touching the Patients tables.</summary>
public interface IPatientReferenceService
{
    Task<bool> ExistsAsync(Guid patientId, CancellationToken cancellationToken = default);
}
