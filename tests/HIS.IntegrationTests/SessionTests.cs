using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using HIS.Identity.Contracts.Auth;

namespace HIS.IntegrationTests;

public class SessionTests : IDisposable
{
    private readonly HisApiFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Registration_Closes_After_The_First_Account()
    {
        await _factory.RegisterAdminAsync();

        var second = await _factory.CreateClient().PostAsJsonAsync(
            "/api/auth/register", HisApiFactory.NewAccount("intruder", HisApiFactory.AdminRoleId));

        second.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Refresh_Replaces_The_Token_And_Refuses_The_Old_One()
    {
        var session = await _factory.RegisterAdminAsync();

        var renewed = await HisApiFactory.ReadAsync<AuthResponseDto>(await RefreshAsync(session.RefreshToken));
        var replay = await RefreshAsync(session.RefreshToken);

        renewed.RefreshToken.Should().NotBe(session.RefreshToken);
        replay.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await _factory.CreateClient(renewed).GetAsync("/api/security/me/permissions")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Logout_Ends_The_Access_Token_And_The_Refresh_Token()
    {
        var session = await _factory.RegisterAdminAsync();
        var client = _factory.CreateClient(session);

        (await client.PostAsync("/api/auth/logout", null)).StatusCode.Should().Be(HttpStatusCode.OK);

        (await client.GetAsync("/api/security/me/permissions")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await RefreshAsync(session.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Changing_The_Password_Ends_Other_Sessions_Only()
    {
        var current = await _factory.RegisterAdminAsync();
        var other = await _factory.LoginAsync("admin");

        var response = await _factory.CreateClient(current).PostAsJsonAsync(
            "/api/auth/change-password", new ChangePasswordDto(HisApiFactory.Password, "N3w-Passw0rd!"));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _factory.CreateClient(current).GetAsync("/api/v1/me/branches")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _factory.CreateClient(other).GetAsync("/api/v1/me/branches")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await _factory.LoginAsync("admin", "N3w-Passw0rd!")).Token.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Repeated_Wrong_Passwords_Lock_The_Account()
    {
        await _factory.RegisterAdminAsync();
        var client = _factory.CreateClient();
        for (var attempt = 0; attempt < 5; attempt++)
            await client.PostAsJsonAsync("/api/auth/login", new { username = "admin", password = "wrong" });

        var response = await client.PostAsJsonAsync("/api/auth/login", new { username = "admin", password = HisApiFactory.Password });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private Task<HttpResponseMessage> RefreshAsync(string refreshToken) =>
        _factory.CreateClient().PostAsJsonAsync("/api/auth/refresh", new { refreshToken });
}
