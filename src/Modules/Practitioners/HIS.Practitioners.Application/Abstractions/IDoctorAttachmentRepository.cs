using HIS.Application.Common.Abstractions;
using HIS.Practitioners.Domain;
namespace HIS.Practitioners.Application.Abstractions;

public interface IDoctorAttachmentRepository : IBaseRepository<DoctorAttachment>
{
    Task<IEnumerable<DoctorAttachment>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default);
}
