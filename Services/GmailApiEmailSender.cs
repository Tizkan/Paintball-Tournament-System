using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Data;

namespace Paintball.Web.Services;

public sealed class GmailApiEmailSender : IEmailSender
{
    private readonly IHttpClientFactory _clients;
    private readonly AppDbContext _db;
    private readonly IDataProtector _protector;
    private readonly IConfiguration _configuration;

    public GmailApiEmailSender(IHttpClientFactory clients, AppDbContext db, IDataProtectionProvider protection, IConfiguration configuration)
    {
        _clients = clients;
        _db = db;
        _protector = protection.CreateProtector("Paintball.GmailRefreshToken.v1");
        _configuration = configuration;
    }

    public async Task SendAsync(string email, string subject, string body)
    {
        var integration = await _db.GmailIntegrations.SingleOrDefaultAsync(x => x.Id == 1)
            ?? throw new InvalidOperationException("Admin chưa kết nối Gmail gửi thư.");
        var clientId = _configuration["GoogleOAuth:ClientId"];
        var clientSecret = _configuration["GoogleOAuth:ClientSecret"];
        if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            throw new InvalidOperationException("Thiếu Google OAuth Client ID/Secret.");

        string refreshToken;
        try { refreshToken = _protector.Unprotect(integration.ProtectedRefreshToken); }
        catch (CryptographicException) { throw new InvalidOperationException("Không giải mã được token Gmail; hãy kết nối Gmail lại."); }

        var http = _clients.CreateClient("GmailApi");
        using var tokenResponse = await http.PostAsync("https://oauth2.googleapis.com/token", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = clientId,
            ["client_secret"] = clientSecret,
            ["refresh_token"] = refreshToken,
            ["grant_type"] = "refresh_token"
        }));
        if (!tokenResponse.IsSuccessStatusCode)
            throw new EmailDeliveryException($"Google không cấp được access token: {await GetGoogleErrorAsync(tokenResponse)}");
        using var tokenJson = await JsonDocument.ParseAsync(await tokenResponse.Content.ReadAsStreamAsync());
        var accessToken = tokenJson.RootElement.GetProperty("access_token").GetString();
        if (string.IsNullOrWhiteSpace(accessToken)) throw new InvalidOperationException("Google trả về access token rỗng.");

        var rawMessage = BuildRawMessage(integration.SenderEmail, email, subject, body);
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://gmail.googleapis.com/gmail/v1/users/me/messages/send");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Content = JsonContent.Create(new { raw = rawMessage });
        using var response = await http.SendAsync(request);
        if (!response.IsSuccessStatusCode)
            throw new EmailDeliveryException($"Gmail API trả lỗi {(int)response.StatusCode}: {await GetGoogleErrorAsync(response)}");
    }

    private static async Task<string> GetGoogleErrorAsync(HttpResponseMessage response)
    {
        try
        {
            using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            if (document.RootElement.TryGetProperty("error", out var error))
            {
                if (error.ValueKind == JsonValueKind.Object && error.TryGetProperty("message", out var message))
                    return message.GetString() ?? "Google từ chối yêu cầu.";
                if (error.ValueKind == JsonValueKind.String) return error.GetString() ?? "Google từ chối yêu cầu.";
            }
            if (document.RootElement.TryGetProperty("error_description", out var description))
                return description.GetString() ?? "Google từ chối yêu cầu.";
        }
        catch (JsonException) { }
        return "Google từ chối yêu cầu; hãy kiểm tra Gmail API và quyền gmail.send.";
    }

    private static string BuildRawMessage(string from, string to, string subject, string body)
    {
        var encodedSubject = Convert.ToBase64String(Encoding.UTF8.GetBytes(subject));
        var encodedBody = Convert.ToBase64String(Encoding.UTF8.GetBytes(body));
        var mime = $"From: {from}\r\nTo: {to}\r\nSubject: =?UTF-8?B?{encodedSubject}?=\r\nMIME-Version: 1.0\r\nContent-Type: text/plain; charset=UTF-8\r\nContent-Transfer-Encoding: base64\r\n\r\n{encodedBody}";
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(mime)).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }
}
