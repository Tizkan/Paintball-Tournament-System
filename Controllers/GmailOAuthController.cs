using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;

namespace Paintball.Web.Controllers;

[Authorize(Roles = "Admin")]
public sealed class GmailOAuthController : Controller
{
    private const string StateCookie = "__PaintballGoogleOAuthState";
    private const string GmailSendScope = "https://www.googleapis.com/auth/gmail.send";
    private readonly AppDbContext _db;
    private readonly IHttpClientFactory _clients;
    private readonly IConfiguration _configuration;
    private readonly IDataProtector _protector;
    private readonly ILogger<GmailOAuthController> _logger;

    public GmailOAuthController(AppDbContext db, IHttpClientFactory clients, IConfiguration configuration, IDataProtectionProvider protection, ILogger<GmailOAuthController> logger)
    {
        _db = db;
        _clients = clients;
        _configuration = configuration;
        _protector = protection.CreateProtector("Paintball.GmailRefreshToken.v1");
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.OAuthConfigured = HasOAuthConfiguration();
        ViewBag.Integration = await _db.GmailIntegrations.SingleOrDefaultAsync(x => x.Id == 1);
        return View();
    }

    [HttpGet]
    public IActionResult Connect()
    {
        if (!HasOAuthConfiguration())
        {
            TempData["ErrorMsg"] = "Chưa nhập Google OAuth Client ID, Client Secret và Redirect URI trong User Secrets.";
            return RedirectToAction(nameof(Index));
        }

        var state = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        Response.Cookies.Append(StateCookie, state, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            IsEssential = true,
            MaxAge = TimeSpan.FromMinutes(10),
            Path = "/"
        });
        var query = new Dictionary<string, string?>
        {
            ["client_id"] = _configuration["GoogleOAuth:ClientId"],
            ["redirect_uri"] = _configuration["GoogleOAuth:RedirectUri"],
            ["response_type"] = "code",
            ["scope"] = $"openid email {GmailSendScope}",
            ["access_type"] = "offline",
            ["include_granted_scopes"] = "true",
            ["prompt"] = "consent",
            ["state"] = state
        };
        return Redirect("https://accounts.google.com/o/oauth2/v2/auth?" + Microsoft.AspNetCore.WebUtilities.QueryHelpers.AddQueryString("", query).TrimStart('?'));
    }

    [AllowAnonymous, HttpGet]
    public async Task<IActionResult> Callback(string? code, string? state, string? error)
    {
        var savedState = Request.Cookies[StateCookie];
        Response.Cookies.Delete(StateCookie, new CookieOptions { Path = "/", SameSite = SameSiteMode.Lax, Secure = Request.IsHttps, HttpOnly = true });
        if (string.IsNullOrWhiteSpace(savedState) || string.IsNullOrWhiteSpace(state) ||
            !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(savedState), Encoding.UTF8.GetBytes(state)))
            return BadRequest("OAuth state is invalid or expired. Return to the admin page and reconnect Gmail.");

        if (!string.IsNullOrWhiteSpace(error) || string.IsNullOrWhiteSpace(code))
        {
            TempData["ErrorMsg"] = "Bạn đã hủy kết nối Gmail hoặc Google không trả mã xác thực.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var clientId = _configuration["GoogleOAuth:ClientId"]!;
            var clientSecret = _configuration["GoogleOAuth:ClientSecret"]!;
            var redirectUri = _configuration["GoogleOAuth:RedirectUri"]!;
            var http = _clients.CreateClient("GmailApi");
            using var tokenResponse = await http.PostAsync("https://oauth2.googleapis.com/token", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["code"] = code,
                ["redirect_uri"] = redirectUri,
                ["grant_type"] = "authorization_code"
            }));
            if (!tokenResponse.IsSuccessStatusCode) throw new InvalidOperationException("Google từ chối OAuth token exchange. Kiểm tra Redirect URI trong Google Cloud.");
            using var tokenJson = await JsonDocument.ParseAsync(await tokenResponse.Content.ReadAsStreamAsync());
            var accessToken = tokenJson.RootElement.GetProperty("access_token").GetString();
            var refreshToken = tokenJson.RootElement.TryGetProperty("refresh_token", out var refreshValue) ? refreshValue.GetString() : null;
            if (string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(refreshToken))
                throw new InvalidOperationException("Google không cấp refresh token. Hãy gỡ quyền ứng dụng trong Google Account rồi kết nối lại.");

            using var userInfoRequest = new HttpRequestMessage(HttpMethod.Get, "https://openidconnect.googleapis.com/v1/userinfo");
            userInfoRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            using var userInfoResponse = await http.SendAsync(userInfoRequest);
            if (!userInfoResponse.IsSuccessStatusCode) throw new InvalidOperationException("Không đọc được địa chỉ Gmail đã kết nối.");
            using var userInfo = await JsonDocument.ParseAsync(await userInfoResponse.Content.ReadAsStreamAsync());
            var email = userInfo.RootElement.GetProperty("email").GetString();
            var verified = userInfo.RootElement.TryGetProperty("email_verified", out var verifiedValue) && verifiedValue.GetBoolean();
            if (string.IsNullOrWhiteSpace(email) || !verified) throw new InvalidOperationException("Google không xác nhận được địa chỉ email.");

            var integration = await _db.GmailIntegrations.SingleOrDefaultAsync(x => x.Id == 1);
            if (integration == null)
            {
                integration = new GmailIntegration { Id = 1, SenderEmail = email };
                _db.GmailIntegrations.Add(integration);
            }
            integration.SenderEmail = email;
            integration.ProtectedRefreshToken = _protector.Protect(refreshToken);
            integration.ConnectedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            TempData["SuccessMsg"] = $"Đã kết nối Gmail gửi thư: {email}.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gmail OAuth connection failed");
            TempData["ErrorMsg"] = "Kết nối Gmail chưa thành công. Kiểm tra Google OAuth Client ID/Secret, Redirect URI và thử lại.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Disconnect()
    {
        var integration = await _db.GmailIntegrations.SingleOrDefaultAsync(x => x.Id == 1);
        if (integration != null)
        {
            _db.GmailIntegrations.Remove(integration);
            await _db.SaveChangesAsync();
        }
        TempData["SuccessMsg"] = "Đã ngắt kết nối Gmail khỏi ứng dụng.";
        return RedirectToAction(nameof(Index));
    }

    private bool HasOAuthConfiguration() =>
        !string.IsNullOrWhiteSpace(_configuration["GoogleOAuth:ClientId"]) &&
        !string.IsNullOrWhiteSpace(_configuration["GoogleOAuth:ClientSecret"]) &&
        !string.IsNullOrWhiteSpace(_configuration["GoogleOAuth:RedirectUri"]);
}
