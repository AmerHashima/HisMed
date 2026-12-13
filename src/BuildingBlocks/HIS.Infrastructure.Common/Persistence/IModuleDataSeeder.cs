namespace HIS.Infrastructure.Common.Persistence;

/// <summary>Seeds a module's own data at startup. Must be safe to run on every start.</summary>
public interface IModuleDataSeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}
