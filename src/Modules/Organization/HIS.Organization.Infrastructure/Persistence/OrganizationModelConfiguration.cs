using HIS.Infrastructure.Common.Persistence;
using HIS.Organization.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Organization.Infrastructure.Persistence;

internal sealed class OrganizationModelConfiguration : IModuleModelConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HospitalBranch>();
        modelBuilder.Entity<Specialty>();
    }
}
