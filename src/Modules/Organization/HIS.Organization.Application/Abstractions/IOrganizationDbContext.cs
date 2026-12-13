using HIS.Organization.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Organization.Application.Abstractions;

public interface IOrganizationDbContext
{
    DbSet<Facility> Facilities { get; }
    DbSet<BranchSettings> BranchSettings { get; }
    DbSet<Department> Departments { get; }
    DbSet<UserBranch> UserBranches { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
