using System.Diagnostics;
using System.Net;
using System.Text.RegularExpressions;
using Xunit;

namespace Paintball.Tests.Automation.Shared;

[CollectionDefinition(Name)]
public sealed class LiveAppCollection : ICollectionFixture<LiveAppFixture>
{
    public const string Name = "LiveAppAutomation";
}

public sealed class LiveAppFixture : IAsyncLifetime
{
    private Process? _serverProcess;
    public string BaseUrl { get; } = "http://localhost:5199";

    public async Task InitializeAsync()
    {
        var webDll = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "bin", "Debug", "net10.0", "Paintball.dll"));
        var webRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

        var psi = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = $"\"{webDll}\" --urls {BaseUrl}",
            WorkingDirectory = webRoot,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        psi.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";

        _serverProcess = Process.Start(psi) ?? throw new InvalidOperationException("Could not start Paintball server for automation tests.");

        using var probe = CreateClient();
        for (var i = 0; i < 30; i++)
        {
            try
            {
                var r = await probe.GetAsync("/");
                if (r.StatusCode == HttpStatusCode.OK) return;
            }
            catch
            {
                // Server still starting
            }
            await Task.Delay(300);
        }

        throw new TimeoutException($"Paintball server did not become ready at {BaseUrl} within timeout.");
    }

    public Task DisposeAsync()
    {
        if (_serverProcess is { HasExited: false })
        {
            try { _serverProcess.Kill(entireProcessTree: true); } catch { }
            _serverProcess.Dispose();
        }
        return Task.CompletedTask;
    }

    public HttpClient CreateClient(bool allowAutoRedirect = false)
    {
        var handler = new HttpClientHandler
        {
            CookieContainer = new CookieContainer(),
            AllowAutoRedirect = allowAutoRedirect
        };
        return new HttpClient(handler)
        {
            BaseAddress = new Uri(BaseUrl),
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

    public static string ExtractAntiForgeryToken(string html)
    {
        var m = Regex.Match(html, @"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""");
        if (m.Success) return m.Groups[1].Value;
        m = Regex.Match(html, @"value=""([^""]+)""[^>]*name=""__RequestVerificationToken""");
        if (m.Success) return m.Groups[1].Value;
        throw new InvalidOperationException("Anti-forgery token not found in HTML response.");
    }

    public static async Task<string> ReadDecodedHtmlAsync(HttpResponseMessage response)
    {
        var raw = await response.Content.ReadAsStringAsync();
        return WebUtility.HtmlDecode(raw);
    }

    public static Task<HttpResponseMessage> PostFormAsync(HttpClient client, string url, Dictionary<string, string> fields)
        => client.PostAsync(url, new FormUrlEncodedContent(fields));

    public async Task<HttpResponseMessage> LoginAsync(HttpClient client, string loginId, string password, string? returnUrl = null)
    {
        var loginPath = string.IsNullOrEmpty(returnUrl)
            ? "/Account/Login"
            : $"/Account/Login?returnUrl={Uri.EscapeDataString(returnUrl)}";
        var getResp = await client.GetAsync(loginPath);
        var html = await getResp.Content.ReadAsStringAsync();
        var token = ExtractAntiForgeryToken(html);

        var fields = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["LoginId"] = loginId,
            ["Password"] = password
        };
        if (!string.IsNullOrEmpty(returnUrl)) fields["ReturnUrl"] = returnUrl;
        return await PostFormAsync(client, "/Account/Login", fields);
    }

    public async Task<(string LoginId, string Email, string Password)> RegisterUniqueCaptainAsync(HttpClient client)
    {
        var tag = Guid.NewGuid().ToString("N")[..8];
        var loginId = $"auto_cap_{tag}";
        var email = $"auto_cap_{tag}@paintball.test";
        var password = $"AutoPass@{tag}!";

        var getResp = await client.GetAsync("/Account/Register");
        var token = ExtractAntiForgeryToken(await getResp.Content.ReadAsStringAsync());
        var postResp = await PostFormAsync(client, "/Account/Register", new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["FullName"] = $"Auto Captain {tag}",
            ["LoginId"] = loginId,
            ["Email"] = email,
            ["PhoneNumber"] = "0901234567",
            ["Password"] = password,
            ["ConfirmPassword"] = password
        });
        Assert.Equal(HttpStatusCode.Redirect, postResp.StatusCode);
        return (loginId, email, password);
    }
}
