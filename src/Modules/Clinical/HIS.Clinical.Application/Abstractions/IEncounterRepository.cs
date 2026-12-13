using HIS.Application.Common.Abstractions;
using HIS.Clinical.Domain;
namespace HIS.Clinical.Application.Abstractions;

public interface IEncounterRepository : IBaseRepository<Encounter>
{
    Task<IEnumerable<Encounter>> GetEncountersByPatientAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Encounter>> GetEncountersByDoctorAsync(Guid doctorId, CancellationToken cancellationToken = default);
    Task<Encounter?> GetEncounterWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Encounter?> GetByAppointmentIdAsync(Guid appointmentId, CancellationToken cancellationToken = default);
}