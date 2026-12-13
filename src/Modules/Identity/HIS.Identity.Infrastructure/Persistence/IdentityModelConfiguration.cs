using HIS.Identity.Domain;
using HIS.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HIS.Identity.Infrastructure.Persistence;

internal sealed class IdentityModelConfiguration : IModuleModelConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SystemUser>();
    }
}
