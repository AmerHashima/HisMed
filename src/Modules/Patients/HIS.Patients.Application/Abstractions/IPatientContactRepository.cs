using HIS.Application.Common.Abstractions;
using HIS.Patients.Domain;
namespace HIS.Patients.Application.Abstractions;

public interface IPatientContactRepository : IBaseRepository<PatientContact>
{
    Task<IEnumerable<PatientContact>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
}
