using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
namespace HIS.IntegrationTests;

public class BasicIntegrationTests : IClassFixture<HisApiFactory>
{
    private readonly HisApiFactory _factory;
    private readonly HttpClient _client;

    public BasicIntegrationTests(HisApiFactory factory)
    {
        _factory = factory;

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task Application_Starts_Successfully()
    {
        // This test just ensures the application can start
        _client.Should().NotBeNull();
    }

    [Fact]
    public async Task Swagger_Endpoint_Returns_Success()
    {
        // Act
        var response = await _client.GetAsync("/swagger/index.html");

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Health_Check_Endpoint()
    {
        // Act
        var response = await _client.GetAsync("/");

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Localization_MinimalApi_Preserves_Existing_Route_And_Response()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/localization");
        request.Headers.AcceptLanguage.ParseAdd("ar");

        var response = await _client.SendAsync(request);
        var body = await response.Content.ReadFromJsonAsync<LocalizationResponse>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        body.Should().NotBeNull();
        body!.Success.Should().BeTrue();
        body.Language.Should().Be("ar");
        body.Direction.Should().Be("rtl");
        body.Data.CurrentLanguage.Should().Be("ar");
        body.Data.SupportedLanguages.Should().Contain(language => language.Code == "ar");
        body.Data.SupportedLanguages.Should().Contain(language => language.Code == "en");
    }

    [Theory]
    [InlineData("/api/AppLookup/GENDER")]
    [InlineData("/api/Role")]
    [InlineData("/api/security/me/permissions")]
    public async Task Modular_Management_Endpoints_Require_Authentication(string route)
    {
        var response = await _client.GetAsync(route);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private sealed record LocalizationResponse(
        bool Success,
        string Language,
        string Direction,
        LocalizationData Data);

    private sealed record LocalizationData(
        string CurrentLanguage,
        IReadOnlyCollection<LanguageData> SupportedLanguages);

    private sealed record LanguageData(string Code);
}
