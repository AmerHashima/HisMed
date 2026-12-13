using HIS.Application.Common.Abstractions;
using HIS.Organization.Domain;
namespace HIS.Organization.Application.Abstractions;

public interface ISpecialtyRepository : IBaseRepository<Specialty>
{
    Task<Specialty?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<IEnumerable<Specialty>> GetActiveSpecialtiesAsync(CancellationToken cancellationToken = default);
    Task<bool> SpecialtyCodeExistsAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default);
}