using HIS.Application.Common.Abstractions;
using HIS.Patients.Domain;
namespace HIS.Patients.Application.Abstractions;

public interface IPatientAttachmentRepository : IBaseRepository<PatientAttachment>
{
    Task<IEnumerable<PatientAttachment>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
}
