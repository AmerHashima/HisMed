using HIS.Application.Common.Abstractions;
using HIS.Patients.Domain;
namespace HIS.Patients.Application.Abstractions;

public interface IPatientAddressRepository : IBaseRepository<PatientAddress>
{
    Task<IEnumerable<PatientAddress>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
}
