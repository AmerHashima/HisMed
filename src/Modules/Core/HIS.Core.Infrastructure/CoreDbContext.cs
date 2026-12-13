using HIS.Core.Application;
using HIS.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Infrastructure;

public sealed class CoreDbContext(DbContextOptions<CoreDbContext> options) : DbContext(options), ICoreDbContext
{
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Currency> Currencies => Set<Currency>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("core");

        modelBuilder.Entity<Country>(entity =>
        {
            entity.ToTable("Countries");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Code).HasMaxLength(20).IsRequired();
            entity.Property(item => item.NameEn).HasMaxLength(100);
            entity.Property(item => item.NameAr).HasMaxLength(100);
            entity.Property(item => item.RowVersion).IsRowVersion();
            entity.HasIndex(item => item.Code).IsUnique();
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.ToTable("Cities");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Code).HasMaxLength(20).IsRequired();
            entity.Property(item => item.NameEn).HasMaxLength(100);
            entity.Property(item => item.NameAr).HasMaxLength(100);
            entity.Property(item => item.RowVersion).IsRowVersion();
            entity.HasIndex(item => new { item.CountryId, item.Code }).IsUnique();
            entity.HasOne(item => item.Country).WithMany().HasForeignKey(item => item.CountryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Currency>(entity =>
        {
            entity.ToTable("Currencies");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Code).HasMaxLength(20).IsRequired();
            entity.Property(item => item.NameEn).HasMaxLength(100).IsRequired();
            entity.Property(item => item.NameAr).HasMaxLength(100);
            entity.Property(item => item.Symbol).HasMaxLength(10);
            entity.Property(item => item.RowVersion).IsRowVersion();
            entity.HasIndex(item => item.Code).IsUnique();
        });
    }
}
