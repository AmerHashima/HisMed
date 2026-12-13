using FluentAssertions;
using HIS.Infrastructure.Common.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace HIS.IntegrationTests;

public class DatabaseModelTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public void Module_Configurations_Should_Match_The_Latest_Migration()
    {
        using var host = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<HISDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<HISDbContext>>();
                services.AddDbContext<HISDbContext>(options => options.UseInMemoryDatabase("ModelTests"));
            });
        });

        // Compares the model built from every module with the migrations snapshot; never opens a connection.
        var options = new DbContextOptionsBuilder<HISDbContext>()
            .UseSqlServer("Server=unused", sql => sql.MigrationsAssembly(typeof(Program).Assembly.GetName().Name))
            .Options;
        using var context = new HISDbContext(options, host.Services.GetServices<IModuleModelConfiguration>());

        context.Database.HasPendingModelChanges().Should().BeFalse("a model change needs its own migration");
    }
}
