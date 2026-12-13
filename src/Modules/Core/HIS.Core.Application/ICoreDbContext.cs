using HIS.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Application;

public interface ICoreDbContext
{
    DbSet<Country> Countries { get; }
    DbSet<City> Cities { get; }
    DbSet<Currency> Currencies { get; }
    DbSet<TaxCode> TaxCodes { get; }
    DbSet<NumberSequence> NumberSequences { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
