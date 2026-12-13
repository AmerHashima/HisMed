using HIS.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HIS.Api.Persistence;

/// <summary>The host owns the shared database: its connection, its migrations and the startup order.</summary>
internal static class DatabaseSetup
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration) =>
        services.AddDbContext<HISDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sql =>
                {
                    sql.MigrationsAssembly(typeof(DatabaseSetup).Assembly.GetName().Name);
                    sql.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                }));

    /// <summary>Applies pending migrations (creating the database if needed), then runs every module seeder.</summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, ILogger logger)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HISDbContext>();

        // Relational migrations do not apply to the in-memory provider used by integration tests.
        if (context.Database.IsRelational())
        {
            var pendingMigrations = (await context.Database.GetPendingMigrationsAsync()).ToList();
            if (pendingMigrations.Count > 0)
            {
                logger.LogInformation("Applying {Count} pending migration(s): {Migrations}",
                    pendingMigrations.Count, string.Join(", ", pendingMigrations));
                await context.Database.MigrateAsync();
                logger.LogInformation("Database migrations applied successfully");
            }
            else
            {
                logger.LogInformation("Database is up to date - no pending migrations");
            }
        }

        foreach (var seeder in scope.ServiceProvider.GetServices<IModuleDataSeeder>())
            await seeder.SeedAsync();
    }
}
