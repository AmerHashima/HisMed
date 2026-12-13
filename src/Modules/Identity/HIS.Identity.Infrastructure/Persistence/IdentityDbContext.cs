using HIS.Identity.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Identity.Infrastructure.Persistence;

/// <summary>
/// Sessions, owned by Identity alone. Users are still in the shared HISDbContext, so UserId is a plain
/// reference here without a foreign key.
/// </summary>
public sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options)
{
    public const string Schema = "identity";

    public DbSet<UserSession> Sessions => Set<UserSession>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<UserSession>(entity =>
        {
            entity.ToTable("UserSessions");
            entity.HasKey(session => session.Id);
            entity.Property(session => session.Id).ValueGeneratedNever();
            entity.Property(session => session.RevokeReason).HasMaxLength(200);
            entity.Property(session => session.IpAddress).HasMaxLength(64);
            entity.Property(session => session.UserAgent).HasMaxLength(512);
            entity.HasIndex(session => new { session.UserId, session.RevokedAt });
            entity.HasMany(session => session.RefreshTokens).WithOne()
                .HasForeignKey(token => token.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("RefreshTokens");
            entity.HasKey(token => token.Id);
            entity.Property(token => token.Id).ValueGeneratedNever();
            entity.Property(token => token.TokenHash).HasMaxLength(64).IsRequired();
            entity.Property(token => token.RowVersion).IsRowVersion();
            entity.HasIndex(token => token.TokenHash).IsUnique();
        });
    }
}
