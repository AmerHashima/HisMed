using FluentAssertions;
using HIS.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HIS.IntegrationTests;

/// <summary>Compares each model with its migrations snapshot; never opens a connection.</summary>
public class DatabaseModelTests(HisApiFactory factory) : IClassFixture<HisApiFactory>
{
    private const string NoServer = "Server=unused";

    [Fact]
    public void Shared_Model_Should_Match_The_Latest_Migration()
    {
        var options = new DbContextOptionsBuilder<HISDbContext>()
            .UseSqlServer(NoServer, sql => sql.MigrationsAssembly(typeof(Program).Assembly.GetName().Name))
            .Options;
        using var context = new HISDbContext(options, factory.Services.GetServices<IModuleModelConfiguration>());

        context.Database.HasPendingModelChanges().Should().BeFalse("a model change needs its own migration");
    }

    [Fact]
    public void Module_Models_Should_Match_Their_Latest_Migration()
    {
        var modules = factory.Services.GetServices<ModuleDbContext>().ToArray();

        modules.Should().NotBeEmpty();
        foreach (var module in modules)
        {
            var builder = (DbContextOptionsBuilder)Activator.CreateInstance(
                typeof(DbContextOptionsBuilder<>).MakeGenericType(module.ContextType))!;
            using var context = (DbContext)Activator.CreateInstance(module.ContextType, builder.UseSqlServer(NoServer).Options)!;

            context.Database.GetMigrations().Should().NotBeEmpty(module.ContextType.Name);
            context.Database.HasPendingModelChanges().Should().BeFalse($"{module.ContextType.Name} needs a migration");
        }
    }
}
