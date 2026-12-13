using HIS.Application.Common.Abstractions;
using HIS.Patients.Domain;
namespace HIS.Patients.Application.Abstractions;

public interface IPatientInsuranceRepository : IBaseRepository<PatientInsurance>
{
    Task<IEnumerable<PatientInsurance>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
}
