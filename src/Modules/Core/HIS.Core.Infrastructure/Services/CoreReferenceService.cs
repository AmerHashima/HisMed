using HIS.Core.Contracts;
using HIS.Core.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Infrastructure.Services;

internal sealed class CoreReferenceService(CoreDbContext db) : ICoreReferenceService
{
    public Task<bool> CountryExistsAsync(string code, CancellationToken cancellationToken = default) =>
        db.Countries.AnyAsync(country => country.Code == code && country.IsActive, cancellationToken);

    public Task<bool> CurrencyExistsAsync(string code, CancellationToken cancellationToken = default) =>
        db.Currencies.AnyAsync(currency => currency.Code == code && currency.IsActive, cancellationToken);
}
