using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Trazza.Platform.Tests.Integration;

public class ApiAcceptanceTests(TrazzaApiFactory factory) : IClassFixture<TrazzaApiFactory>
{
    [Fact]
    public async Task OpenApiDocument_IsPublished()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(document.RootElement.GetProperty("paths").TryGetProperty("/api/v1/authentication/sign-in", out _));
        var expectedVersion = typeof(Program).Assembly.GetName().Version!.ToString(3);
        Assert.Equal(expectedVersion, document.RootElement.GetProperty("info").GetProperty("version").GetString());
    }

    [Theory]
    [InlineData("/swagger/index.html")]
    [InlineData("/scalar/v1")]
    public async Task InteractiveDocumentation_IsAvailable(string path)
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/users/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("en-US", "The email or password is incorrect.")]
    [InlineData("es-419", "El correo o la contraseña son incorrectos.")]
    public async Task SignIn_WithUnknownUser_ReturnsLocalizedProblem(string language, string expectedDetail)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.AcceptLanguage.ParseAdd(language);

        var response = await client.PostAsJsonAsync("/api/v1/authentication/sign-in",
            new { email = "nobody@trazza.pe", password = "Wrong-password-1" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains(expectedDetail, await response.Content.ReadAsStringAsync());
    }
}
