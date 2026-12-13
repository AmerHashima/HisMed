using HIS.Infrastructure.Common.Persistence;
using HIS.Security.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Security.Infrastructure.Persistence;

internal sealed class RoleSeeder(HISDbContext context) : IModuleDataSeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await context.Set<Role>().AnyAsync(cancellationToken))
            return;

        var roles = new[]
        {
            new Role
            {
                Oid = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                Name = "Admin",
                Description = "System Administrator with full access",
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Oid = Guid.Parse("20000000-0000-0000-0000-000000000002"),
                Name = "Doctor",
                Description = "Medical Doctor",
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Oid = Guid.Parse("20000000-0000-0000-0000-000000000003"),
                Name = "Nurse",
                Description = "Nursing Staff",
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Oid = Guid.Parse("20000000-0000-0000-0000-000000000004"),
                Name = "Receptionist",
                Description = "Front Desk and Reception",
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Oid = Guid.Parse("20000000-0000-0000-0000-000000000005"),
                Name = "Pharmacist",
                Description = "Pharmacy Staff",
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Oid = Guid.Parse("20000000-0000-0000-0000-000000000006"),
                Name = "Lab Technician",
                Description = "Laboratory Staff",
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Oid = Guid.Parse("20000000-0000-0000-0000-000000000007"),
                Name = "Radiologist",
                Description = "Radiology Staff",
                CreatedAt = DateTime.UtcNow
            }
        };

        context.AddRange(roles);
        await context.SaveChangesAsync(cancellationToken);
    }
}
