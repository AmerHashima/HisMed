using HIS.Organization.Application.Abstractions;
using HIS.Organization.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Organization.Infrastructure.Persistence;

/// <summary>
/// Owned by Organization alone. Branches are still in the shared HISDbContext, so BranchId and UserId are plain
/// references here without a foreign key.
/// </summary>
public sealed class OrganizationDbContext(DbContextOptions<OrganizationDbContext> options)
    : DbContext(options), IOrganizationDbContext
{
    public const string Schema = "organization";

    public DbSet<Facility> Facilities => Set<Facility>();
    public DbSet<BranchSettings> BranchSettings => Set<BranchSettings>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<UserBranch> UserBranches => Set<UserBranch>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<Facility>(entity =>
        {
            entity.ToTable("Facilities");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Code).HasMaxLength(20).IsRequired();
            entity.Property(item => item.NameEn).HasMaxLength(200).IsRequired();
            entity.Property(item => item.NameAr).HasMaxLength(200).IsRequired();
            entity.Property(item => item.CommercialRegistrationNumber).HasMaxLength(50);
            entity.Property(item => item.TaxNumber).HasMaxLength(50);
            entity.Property(item => item.HealthLicenseNumber).HasMaxLength(50);
            entity.Property(item => item.CountryCode).HasMaxLength(20).IsRequired();
            entity.Property(item => item.CurrencyCode).HasMaxLength(20).IsRequired();
            entity.Property(item => item.TimeZoneId).HasMaxLength(100).IsRequired();
            entity.Property(item => item.RowVersion).IsRowVersion();
            entity.HasIndex(item => item.Code).IsUnique();
        });

        modelBuilder.Entity<BranchSettings>(entity =>
        {
            entity.ToTable("BranchSettings");
            entity.HasKey(item => item.BranchId);
            entity.Property(item => item.BranchId).ValueGeneratedNever();
            entity.Property(item => item.CashPaymentTiming).HasConversion<string>().HasMaxLength(20);
            entity.Property(item => item.DischargeWithBalance).HasConversion<string>().HasMaxLength(20);
            entity.HasOne<Facility>().WithMany().HasForeignKey(item => item.FacilityId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Departments");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Code).HasMaxLength(20).IsRequired();
            entity.Property(item => item.NameEn).HasMaxLength(100).IsRequired();
            entity.Property(item => item.NameAr).HasMaxLength(100).IsRequired();
            entity.Property(item => item.Kind).HasConversion<string>().HasMaxLength(20);
            entity.Property(item => item.RowVersion).IsRowVersion();
            entity.HasIndex(item => new { item.BranchId, item.Code }).IsUnique();
            entity.HasOne<Department>().WithMany().HasForeignKey(item => item.ParentDepartmentId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<UserBranch>(entity =>
        {
            entity.ToTable("UserBranches");
            entity.HasKey(item => new { item.UserId, item.BranchId });
        });
    }
}
