using System.Net.Http.Headers;
using System.Net.Http.Json;
using HIS.Contracts;
using HIS.Identity.Contracts.Auth;
using HIS.Infrastructure.Common.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace HIS.IntegrationTests;

/// <summary>Runs the API on in-memory databases only. Tests must never reach the developer's own database.</summary>
public sealed class HisApiFactory : WebApplicationFactory<Program>
{
    public const string Password = "Passw0rd!";
    public static readonly Guid AdminRoleId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public static readonly Guid ReceptionistRoleId = Guid.Parse("20000000-0000-0000-0000-000000000004");

    private readonly string _databases = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=tests-must-not-connect");
        builder.ConfigureServices(services =>
        {
            var contexts = services
                .Where(service => service.ServiceType == typeof(ModuleDbContext))
                .Select(service => ((ModuleDbContext)service.ImplementationInstance!).ContextType)
                .Append(typeof(HISDbContext))
                .ToArray();
            foreach (var context in contexts)
            {
                typeof(HisApiFactory)
                    .GetMethod(nameof(UseInMemory), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                    .MakeGenericMethod(context)
                    .Invoke(this, [services]);
            }
        });
    }

    private void UseInMemory<TContext>(IServiceCollection services) where TContext : DbContext
    {
        foreach (var service in services.Where(service =>
                     service.ServiceType == typeof(DbContextOptions<TContext>) ||
                     service.ServiceType == typeof(IDbContextOptionsConfiguration<TContext>)).ToArray())
            services.Remove(service);
        services.AddDbContext<TContext>((provider, options) => options
            .UseInMemoryDatabase($"{typeof(TContext).Name}-{_databases}")
            .AddInterceptors(provider.GetRequiredService<AuditStampInterceptor>()));
    }

    /// <summary>The first account of an installation is registered; later ones are created by the administrator.</summary>
    public async Task<AuthResponseDto> RegisterAdminAsync()
    {
        var response = await CreateClient().PostAsJsonAsync("/api/auth/register", NewAccount("admin", AdminRoleId));
        return await ReadAsync<AuthResponseDto>(response);
    }

    public async Task<AuthResponseDto> LoginAsync(string username, string password = Password) =>
        await ReadAsync<AuthResponseDto>(await CreateClient().PostAsJsonAsync("/api/auth/login", new { username, password }));

    public HttpClient CreateClient(AuthResponseDto session)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.Token);
        return client;
    }

    public static object NewAccount(string username, Guid roleId) => new
    {
        username,
        password = Password,
        confirmPassword = Password,
        firstName = "Test",
        lastName = "User",
        roleId
    };

    public static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, $"{(int)response.StatusCode}: {body}");
        return System.Text.Json.JsonSerializer.Deserialize<ApiResponse<T>>(body, System.Text.Json.JsonSerializerOptions.Web)!.Data!;
    }
}
