using HIS.Application.Common.Abstractions;
using HIS.Organization.Domain;
namespace HIS.Organization.Application.Abstractions;

public interface IHospitalBranchRepository : IBaseRepository<HospitalBranch>
{
    Task<HospitalBranch?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<IEnumerable<HospitalBranch>> GetActiveBranchesAsync(CancellationToken cancellationToken = default);
    Task<bool> BranchCodeExistsAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default);
}