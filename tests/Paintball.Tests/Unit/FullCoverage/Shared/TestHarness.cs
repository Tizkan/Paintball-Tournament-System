using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Primitives;
using Paintball.Controllers;
using Paintball.Web.Controllers;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Services;

namespace Paintball.Tests.Unit.FullCoverage.Shared;

public static class TestHarness
{
    public static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new AppDbContext(options);
    }

    public static UserAccount SeedUser(
        AppDbContext db,
        string loginId,
        string password,
        Role role,
        string? fullName = null,
        string? email = null,
        AccountStatus status = AccountStatus.Active,
        bool mustChangePassword = false,
        long? tournamentId = null)
    {
        var hasher = new PasswordHasher<UserAccount>();
        var user = new UserAccount
        {
            FullName = fullName ?? loginId,
            LoginId = loginId,
            Email = email ?? $"{loginId}@paintball.test",
            Role = role,
            Status = status,
            MustChangePassword = mustChangePassword,
            TournamentId = tournamentId,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = hasher.HashPassword(user, password);
        db.Users.Add(user);
        db.SaveChanges();
        return user;
    }

    public static DefaultHttpContext CreateHttpContext(
        long? userId = null,
        string? role = null,
        string? name = null,
        bool mustChangePassword = false,
        StubAuthenticationService? authService = null)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IAuthenticationService>(authService ?? new StubAuthenticationService());
        services.AddSingleton<IUrlHelperFactory, StubUrlHelperFactory>();
        services.AddSingleton<ITempDataDictionaryFactory, TempDataDictionaryFactory>();
        services.AddSingleton<ITempDataProvider, MemoryTempDataProvider>();

        var ctx = new DefaultHttpContext { RequestServices = services.BuildServiceProvider() };
        ctx.Request.Form = new FormCollection(new Dictionary<string, StringValues>());
        if (userId.HasValue)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, userId.Value.ToString()),
                new(ClaimTypes.Name, name ?? $"User{userId.Value}")
            };
            if (!string.IsNullOrEmpty(role)) claims.Add(new(ClaimTypes.Role, role));
            if (mustChangePassword) claims.Add(new("MustChangePassword", "true"));
            ctx.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));
        }
        return ctx;
    }

    public static void AttachContext(Controller controller, HttpContext ctx)
    {
        controller.ControllerContext = new ControllerContext { HttpContext = ctx };
        controller.TempData = new TempDataDictionary(ctx, new MemoryTempDataProvider());
        controller.Url = new StubUrlHelper();
    }

    public static void ValidateModel(Controller controller, object model)
    {
        var results = new List<ValidationResult>();
        var validationContext = new ValidationContext(model);
        Validator.TryValidateObject(model, validationContext, results, validateAllProperties: true);
        foreach (var r in results)
        {
            var memberName = r.MemberNames.FirstOrDefault() ?? string.Empty;
            controller.ModelState.AddModelError(memberName, r.ErrorMessage ?? "Invalid");
        }
    }

    public static AccountController CreateAccountController(
        AppDbContext db,
        HttpContext? ctx = null,
        StubAuthenticationService? authSvc = null)
    {
        var hasher = new PasswordHasher<UserAccount>();
        var controller = new AccountController(new AuthService(db, hasher), db, hasher);
        AttachContext(controller, ctx ?? CreateHttpContext(authService: authSvc));
        return controller;
    }

    public static AdminController CreateAdminController(
        AppDbContext db,
        long adminId = 1,
        IEmailSender? email = null,
        string envName = "Development")
    {
        var controller = new AdminController(
            db,
            new PasswordHasher<UserAccount>(),
            NullLogger<AdminController>.Instance,
            email ?? new StubEmailSender(),
            new StubWebHostEnvironment { EnvironmentName = envName });
        AttachContext(controller, CreateHttpContext(adminId, "Admin", "Admin"));
        return controller;
    }

    public static OrganizerController CreateOrganizerController(
        AppDbContext db,
        long organizerId,
        StubAuthenticationService? authSvc = null)
    {
        var controller = new OrganizerController(db);
        AttachContext(controller, CreateHttpContext(organizerId, "Organizer", "Organizer", authService: authSvc));
        return controller;
    }

    public static CaptainController CreateCaptainController(AppDbContext db, long captainId, string name = "Captain")
    {
        var controller = new CaptainController(db);
        AttachContext(controller, CreateHttpContext(captainId, "Captain", name));
        return controller;
    }

    public static RefereeController CreateRefereeController(AppDbContext db, long refereeId)
    {
        var controller = new RefereeController(db, NullLogger<RefereeController>.Instance);
        AttachContext(controller, CreateHttpContext(refereeId, "Referee", "Referee"));
        return controller;
    }

    public static TournamentRequestsController CreateTournamentRequestsController(AppDbContext db)
    {
        var controller = new TournamentRequestsController(db);
        AttachContext(controller, CreateHttpContext());
        return controller;
    }

    public static GmailOAuthController CreateGmailOAuthController(
        AppDbContext db,
        Dictionary<string, string?>? configValues = null,
        HttpContext? ctx = null)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(configValues ?? new Dictionary<string, string?>())
            .Build();
        var controller = new GmailOAuthController(
            db,
            new StubHttpClientFactory(),
            config,
            DataProtectionProvider.Create("Paintball.Tests"),
            NullLogger<GmailOAuthController>.Instance);
        AttachContext(controller, ctx ?? CreateHttpContext(1, "Admin", "Admin"));
        return controller;
    }

    public static HomeController CreateHomeController(AppDbContext db)
    {
        var controller = new HomeController(db, NullLogger<HomeController>.Instance);
        AttachContext(controller, CreateHttpContext());
        return controller;
    }

    public sealed class StubAuthenticationService : IAuthenticationService
    {
        public ClaimsPrincipal? SignedInPrincipal { get; private set; }
        public int SignInCount { get; private set; }
        public int SignOutCount { get; private set; }

        public Task<AuthenticateResult> AuthenticateAsync(HttpContext context, string? scheme)
            => Task.FromResult(AuthenticateResult.NoResult());
        public Task ChallengeAsync(HttpContext context, string? scheme, AuthenticationProperties? properties)
            => Task.CompletedTask;
        public Task ForbidAsync(HttpContext context, string? scheme, AuthenticationProperties? properties)
            => Task.CompletedTask;
        public Task SignInAsync(HttpContext context, string? scheme, ClaimsPrincipal principal, AuthenticationProperties? properties)
        {
            SignedInPrincipal = principal;
            SignInCount++;
            return Task.CompletedTask;
        }
        public Task SignOutAsync(HttpContext context, string? scheme, AuthenticationProperties? properties)
        {
            SignedInPrincipal = null;
            SignOutCount++;
            return Task.CompletedTask;
        }
    }

    public sealed class StubEmailSender : IEmailSender
    {
        public bool ShouldThrow { get; set; }
        public int SentCount { get; private set; }
        public string? LastRecipient { get; private set; }

        public Task SendAsync(string toEmail, string subject, string body)
        {
            if (ShouldThrow) throw new EmailDeliveryException("Simulated Gmail failure");
            SentCount++;
            LastRecipient = toEmail;
            return Task.CompletedTask;
        }
    }

    private sealed class StubWebHostEnvironment : IWebHostEnvironment
    {
        public string WebRootPath { get; set; } = "";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string ApplicationName { get; set; } = "Paintball";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = "";
        public string EnvironmentName { get; set; } = "Development";
    }

    private sealed class MemoryTempDataProvider : ITempDataProvider
    {
        private readonly Dictionary<string, object> _data = new();
        public IDictionary<string, object> LoadTempData(HttpContext context) => _data;
        public void SaveTempData(HttpContext context, IDictionary<string, object> values)
        {
            _data.Clear();
            foreach (var kv in values) _data[kv.Key] = kv.Value;
        }
    }

    private sealed class StubHttpClientFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new();
    }

    private sealed class StubUrlHelperFactory : IUrlHelperFactory
    {
        public IUrlHelper GetUrlHelper(ActionContext context) => new StubUrlHelper();
    }

    private sealed class StubUrlHelper : IUrlHelper
    {
        public ActionContext ActionContext { get; } = new();
        public string? Action(UrlActionContext actionContext) => "/";
        public string? Content(string? contentPath) => contentPath;
        public bool IsLocalUrl(string? url)
            => !string.IsNullOrEmpty(url) && url.StartsWith('/') && !url.StartsWith("//") && !url.StartsWith("/\\");
        public string? Link(string? routeName, object? values) => "/";
        public string? RouteUrl(UrlRouteContext routeContext) => "/";
    }
}
