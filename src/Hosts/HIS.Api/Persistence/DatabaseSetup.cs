using HIS.Infrastructure.Common.Modules;
using HIS.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HIS.Api.Persistence;

/// <summary>The host owns the shared database: its connection, its migrations and the startup order.</summary>
internal static class DatabaseSetup
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration) =>
        services.AddCurrentUser().AddDbContext<HISDbContext>((provider, options) =>
            options.AddInterceptors(provider.GetRequiredService<AuditStampInterceptor>()).UseSqlServer(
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
        var provider = scope.ServiceProvider;

        await MigrateAsync(provider.GetRequiredService<HISDbContext>(), logger);
        foreach (var module in provider.GetServices<ModuleDbContext>())
            await MigrateAsync((DbContext)provider.GetRequiredService(module.ContextType), logger);

        foreach (var seeder in provider.GetServices<IModuleDataSeeder>())
            await seeder.SeedAsync();
    }

    private static async Task MigrateAsync(DbContext context, ILogger logger)
    {
        // Relational migrations do not apply to the in-memory provider used by integration tests.
        if (!context.Database.IsRelational())
            return;

        var name = context.GetType().Name;
        var pendingMigrations = (await context.Database.GetPendingMigrationsAsync()).ToList();
        if (pendingMigrations.Count == 0)
        {
            logger.LogInformation("{Context} is up to date - no pending migrations", name);
            return;
        }

        logger.LogInformation("Applying {Count} pending migration(s) to {Context}: {Migrations}",
            pendingMigrations.Count, name, string.Join(", ", pendingMigrations));
        await context.Database.MigrateAsync();
        logger.LogInformation("{Context} migrations applied successfully", name);
    }
}
