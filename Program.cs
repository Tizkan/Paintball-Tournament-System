using System.Diagnostics;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Services;

var builder = WebApplication.CreateBuilder(args);
var appStartedAtUtc = DateTime.UtcNow;

builder.Services.AddControllersWithViews();

// Cho phép cấu hình linh hoạt HTTPS/Cookie theo môi trường (Production HTTPS vs Docker HTTP nội bộ)
var requireHttps = builder.Configuration.GetValue<bool?>("Security:RequireHttps")
    ?? !builder.Environment.IsDevelopment();
var cookieSecurePolicy = requireHttps
    ? CookieSecurePolicy.Always
    : CookieSecurePolicy.SameAsRequest;

// ── Database ────────────────────────────────────────────────────────────────
var cs = builder.Configuration.GetConnectionString("Default")
         ?? throw new InvalidOperationException(
             "Thiếu ConnectionStrings:Default. Hãy cấu hình bằng User Secrets hoặc biến môi trường ConnectionStrings__Default.");
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseMySql(cs, new MySqlServerVersion(new Version(8, 0, 36))));

// ── Bảo mật & Services ──────────────────────────────────────────────────────
builder.Services.AddScoped<IPasswordHasher<UserAccount>, PasswordHasher<UserAccount>>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddDataProtection();
builder.Services.AddHttpClient("GmailApi", client => client.Timeout = TimeSpan.FromSeconds(20));
builder.Services.AddHttpClient("AiAssistant", client => client.Timeout = TimeSpan.FromSeconds(18));
builder.Services.AddScoped<IEmailSender, GmailApiEmailSender>();
builder.Services.AddScoped<IAiAssistantService, AiAssistantService>();

// ── Cookie Authentication (bảo mật) ─────────────────────────────────────────
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath        = "/Account/Login";
        o.LogoutPath       = "/Account/Logout";
        o.AccessDeniedPath = "/Account/AccessDenied";

        o.Cookie.HttpOnly  = true;
        o.Cookie.SecurePolicy = cookieSecurePolicy;
        o.Cookie.SameSite  = SameSiteMode.Strict;
        o.Cookie.Name      = "__PaintballAuth";

        o.ExpireTimeSpan   = TimeSpan.FromHours(8);
        o.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

// ── Anti-forgery (CSRF) ─────────────────────────────────────────────────────
builder.Services.AddAntiforgery(o =>
{
    o.Cookie.HttpOnly  = true;
    o.Cookie.SecurePolicy = cookieSecurePolicy;
    o.Cookie.SameSite  = SameSiteMode.Strict;
});

var app = builder.Build();

// ── Auto-Migrate & Seed Admin (cấu hình theo môi trường / Docker) ───────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<UserAccount>>();
    var startupLogger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");

    var autoMigrate = app.Configuration.GetValue<bool>("Database:AutoMigrate");
    if (autoMigrate)
    {
        for (var attempt = 1; attempt <= 5; attempt++)
        {
            try
            {
                db.Database.Migrate();
                startupLogger.LogInformation("Database migrations applied successfully.");
                break;
            }
            catch (Exception ex) when (attempt < 5)
            {
                startupLogger.LogWarning(ex, "Database migration attempt {Attempt}/5 failed; retrying in 2s...", attempt);
                Thread.Sleep(2000);
            }
        }
    }

    var shouldSeedAdmin = app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Database:SeedDefaultAdmin");
    if (shouldSeedAdmin && db.Database.CanConnect())
    {
        const string loginId = "admin";
        if (!db.Users.Any(user => user.LoginId == loginId))
        {
            var adminPassword = app.Configuration["Database:DefaultAdminPassword"] ?? "Admin@123";
            var admin = new UserAccount
            {
                FullName  = "Quản trị viên",
                LoginId   = loginId,
                Email     = "admin@paintball.vn",
                Role      = Role.Admin,
                Status    = AccountStatus.Active,
                CreatedAt = DateTime.UtcNow
            };
            admin.PasswordHash = hasher.HashPassword(admin, adminPassword);
            db.Users.Add(admin);
            db.SaveChanges();
            startupLogger.LogInformation("Seeded default admin account.");
        }
    }
}

// ── Middleware Pipeline ──────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    if (requireHttps) app.UseHsts();
}

// Monitoring cơ bản: ghi log thời gian phản hồi HTTP cho các request động
app.Use(async (ctx, next) =>
{
    var path = ctx.Request.Path.Value ?? "/";
    var isStaticAsset = path.StartsWith("/css/", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("/js/", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("/lib/", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("/videos/", StringComparison.OrdinalIgnoreCase)
        || path.Equals("/favicon.ico", StringComparison.OrdinalIgnoreCase);

    if (isStaticAsset)
    {
        await next();
        return;
    }

    var sw = Stopwatch.StartNew();
    await next();
    sw.Stop();

    var reqLogger = ctx.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("RequestMonitor");
    reqLogger.LogInformation("HTTP {Method} {Path} responded {StatusCode} in {ElapsedMs}ms",
        ctx.Request.Method, path, ctx.Response.StatusCode, sw.ElapsedMilliseconds);
});

// Header bảo mật
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["X-Content-Type-Options"]    = "nosniff";
    ctx.Response.Headers["X-Frame-Options"]           = "DENY";
    ctx.Response.Headers["X-XSS-Protection"]          = "1; mode=block";
    ctx.Response.Headers["Referrer-Policy"]           = "strict-origin-when-cross-origin";
    await next();
});

if (requireHttps)
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.Use(async (ctx, next) =>
{
    var mustChange = ctx.User.Identity?.IsAuthenticated == true && ctx.User.HasClaim("MustChangePassword", "true");
    var isPasswordRoute = ctx.Request.Path.StartsWithSegments("/Account/ChangePassword") || ctx.Request.Path.StartsWithSegments("/Account/Logout");
    if (mustChange && !isPasswordRoute)
    {
        ctx.Response.Redirect("/Account/ChangePassword");
        return;
    }
    await next();
});
app.UseAuthorization();

// ── Monitoring Endpoint: /health ────────────────────────────────────────────
app.MapGet("/health", async (AppDbContext db, IWebHostEnvironment env) =>
{
    var dbConnected = false;
    try
    {
        dbConnected = await db.Database.CanConnectAsync();
    }
    catch
    {
        dbConnected = false;
    }

    var payload = new
    {
        status = dbConnected ? "Healthy" : "Unhealthy",
        service = "Paintball League Web",
        environment = env.EnvironmentName,
        database = dbConnected ? "Connected" : "Disconnected",
        uptimeSeconds = (long)(DateTime.UtcNow - appStartedAtUtc).TotalSeconds,
        timestampUtc = DateTime.UtcNow
    };

    return dbConnected
        ? Results.Ok(payload)
        : Results.Json(payload, statusCode: StatusCodes.Status503ServiceUnavailable);
}).AllowAnonymous();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
