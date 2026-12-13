using Microsoft.EntityFrameworkCore;

namespace HIS.Infrastructure.Common.Persistence;

/// <summary>A module's part of the shared <see cref="HISDbContext"/> model.</summary>
public interface IModuleModelConfiguration
{
    void Configure(ModelBuilder modelBuilder);
}
