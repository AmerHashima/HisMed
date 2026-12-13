using HIS.Application.Common.Abstractions;
using HIS.Practitioners.Domain;
namespace HIS.Practitioners.Application.Abstractions;

public interface IDoctorBranchRepository : IBaseRepository<DoctorBranch>
{
    Task<IEnumerable<DoctorBranch>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default);
}
