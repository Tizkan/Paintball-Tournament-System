using System.Net;
using Paintball.Tests.Automation.Shared;
using Xunit;

namespace Paintball.Tests.Automation.Public;

[Collection(LiveAppCollection.Name)]
public class PublicPagesAutoTests(LiveAppFixture app)
{
    [Fact]
    public async Task Auto_01_HomePage_Returns200WithSecurityHeaders()
    {
        using var client = app.CreateClient();
        var resp = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.Equal("nosniff", resp.Headers.GetValues("X-Content-Type-Options").First());
        Assert.Equal("DENY", resp.Headers.GetValues("X-Frame-Options").First());
        Assert.Equal("strict-origin-when-cross-origin", resp.Headers.GetValues("Referrer-Policy").First());
    }

    [Fact]
    public async Task Auto_02_StaticInfoPages_PrivacyAndSafetyReturn200()
    {
        using var client = app.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Home/Privacy")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Home/Safety")).StatusCode);
    }

    [Fact]
    public async Task Auto_03_PublicShortcutRoutes_RedirectToExpectedAnchors()
    {
        using var client = app.CreateClient();
        var expected = new Dictionary<string, string>
        {
            ["/Public"] = "/#tournaments",
            ["/Public/Standings"] = "/#standings",
            ["/Schedules"] = "/#schedule",
            ["/Teams"] = "/#teams"
        };
        foreach (var (path, target) in expected)
        {
            var resp = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
            Assert.Equal(target, resp.Headers.Location?.OriginalString);
        }
    }

    [Fact]
    public async Task Auto_48_HealthEndpoint_Returns200WithHealthyDatabaseStatus()
    {
        using var client = app.CreateClient();
        var resp = await client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var body = await resp.Content.ReadAsStringAsync();
        Assert.Contains("\"status\":\"Healthy\"", body);
        Assert.Contains("\"database\":\"Connected\"", body);
    }
}
