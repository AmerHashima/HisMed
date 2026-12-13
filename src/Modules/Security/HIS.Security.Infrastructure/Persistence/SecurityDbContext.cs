using HIS.Security.Application.Abstractions;
using HIS.Security.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Security.Infrastructure.Persistence;

/// <summary>
/// Owned by Security alone. Roles are still in the shared HISDbContext, so RoleId and UserId are plain
/// references here without a foreign key.
/// </summary>
public sealed class SecurityDbContext(DbContextOptions<SecurityDbContext> options) : DbContext(options), ISecurityDbContext
{
    public const string Schema = "security";
    private const int CodeLength = 100;

    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.ToTable("Permissions");
            entity.HasKey(permission => permission.Code);
            entity.Property(permission => permission.Code).HasMaxLength(CodeLength);
            entity.Property(permission => permission.NameAr).HasMaxLength(200).IsRequired();
            entity.Property(permission => permission.NameEn).HasMaxLength(200).IsRequired();
            entity.Property(permission => permission.ModuleCode).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.ToTable("RolePermissions");
            entity.HasKey(grant => new { grant.RoleId, grant.PermissionCode });
            entity.Property(grant => grant.PermissionCode).HasMaxLength(CodeLength);
            entity.HasOne<Permission>().WithMany()
                .HasForeignKey(grant => grant.PermissionCode)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<UserPermission>(entity =>
        {
            entity.ToTable("UserPermissions", table => table.HasCheckConstraint(
                "CK_UserPermissions_Period", "[ValidTo] IS NULL OR [ValidFrom] IS NULL OR [ValidTo] > [ValidFrom]"));
            entity.HasKey(exception => new { exception.UserId, exception.PermissionCode });
            entity.Property(exception => exception.PermissionCode).HasMaxLength(CodeLength);
            entity.Property(exception => exception.Effect).HasConversion<string>().HasMaxLength(10);
            entity.HasOne<Permission>().WithMany()
                .HasForeignKey(exception => exception.PermissionCode)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
