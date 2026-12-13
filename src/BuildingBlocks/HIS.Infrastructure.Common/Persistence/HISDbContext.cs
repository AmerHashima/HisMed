using HIS.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace HIS.Infrastructure.Common.Persistence;

/// <summary>
/// The single database context shared by the modules until each one owns its own.
/// It knows no entities: every module contributes its tables through <see cref="IModuleModelConfiguration"/>
/// and must only query the entities it owns.
/// </summary>
public sealed class HISDbContext(
    DbContextOptions<HISDbContext> options,
    IEnumerable<IModuleModelConfiguration> moduleConfigurations) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var configuration in moduleConfigurations)
            configuration.Configure(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
