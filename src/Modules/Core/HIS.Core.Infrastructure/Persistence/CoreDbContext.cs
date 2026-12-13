using HIS.Core.Application;
using HIS.Core.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HIS.Core.Infrastructure.Persistence;

public sealed class CoreDbContext(DbContextOptions<CoreDbContext> options) : DbContext(options), ICoreDbContext
{
    public const string Schema = "core";

    public DbSet<Country> Countries => Set<Country>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Currency> Currencies => Set<Currency>();

    public DbSet<TaxCode> TaxCodes => Set<TaxCode>();
    public DbSet<NumberSequence> NumberSequences => Set<NumberSequence>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<Country>(entity =>
        {
            ConfigureList(entity, "Countries");
            entity.HasIndex(item => item.Code).IsUnique();
        });

        modelBuilder.Entity<City>(entity =>
        {
            ConfigureList(entity, "Cities");
            entity.HasIndex(item => new { item.CountryId, item.Code }).IsUnique();
            entity.HasOne<Country>().WithMany().HasForeignKey(item => item.CountryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Currency>(entity =>
        {
            ConfigureList(entity, "Currencies");
            entity.Property(item => item.Symbol).HasMaxLength(10);
            entity.HasIndex(item => item.Code).IsUnique();
        });

        modelBuilder.Entity<TaxCode>(entity =>
        {
            ConfigureList(entity, "TaxCodes");
            entity.Property(item => item.Treatment).HasConversion<string>().HasMaxLength(20);
            entity.Property(item => item.Percentage).HasPrecision(5, 2);
            entity.Property(item => item.ExemptionReasonCode).HasMaxLength(50);
            entity.HasIndex(item => new { item.CountryId, item.Code }).IsUnique();
            entity.HasOne<Country>().WithMany().HasForeignKey(item => item.CountryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<NumberSequence>(entity =>
        {
            entity.ToTable("NumberSequences");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.DocumentType).HasMaxLength(50).IsRequired();
            entity.Property(item => item.Prefix).HasMaxLength(10).IsRequired();
            entity.Property(item => item.RowVersion).IsRowVersion();

            // Unfiltered on purpose: SQL Server then also allows only one general counter (null branch) per document.
            entity.HasIndex(item => new { item.DocumentType, item.BranchId }).IsUnique().HasFilter(null);
        });
    }

    private static void ConfigureList<T>(EntityTypeBuilder<T> entity, string table) where T : CoreListEntity
    {
        entity.ToTable(table);
        entity.HasKey(item => item.Id);
        entity.Property(item => item.Code).HasMaxLength(20).IsRequired();
        entity.Property(item => item.NameEn).HasMaxLength(100).IsRequired();
        entity.Property(item => item.NameAr).HasMaxLength(100).IsRequired();
        entity.Property(item => item.RowVersion).IsRowVersion();
    }
}
