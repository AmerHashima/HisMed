using HIS.Infrastructure.Common.Persistence;
using HIS.Security.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Security.Infrastructure.Persistence;

internal sealed class SecurityModelConfiguration : IModuleModelConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>();
    }
}
