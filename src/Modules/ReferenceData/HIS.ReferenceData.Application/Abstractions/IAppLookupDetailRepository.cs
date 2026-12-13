using HIS.Application.Common.Abstractions;
using HIS.ReferenceData.Domain;
namespace HIS.ReferenceData.Application.Abstractions;

public interface IAppLookupDetailRepository : IBaseRepository<AppLookupDetail>
{
    Task<IEnumerable<AppLookupDetail>> GetByMasterIdAsync(Guid masterID, CancellationToken cancellationToken = default);
    Task<IEnumerable<AppLookupDetail>> GetByLookupCodeAsync(string lookupCode, CancellationToken cancellationToken = default);
    Task<AppLookupDetail?> GetByValueCodeAsync(Guid masterID, string valueCode, CancellationToken cancellationToken = default);
    Task<AppLookupDetail?> GetDefaultValueAsync(Guid masterID, CancellationToken cancellationToken = default);
    Task<bool> ValueCodeExistsAsync(Guid masterID, string valueCode, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<AppLookupDetail>> GetOrderedByMasterIdAsync(Guid masterID, CancellationToken cancellationToken = default);
}