using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
var cookieSecurePolicy = builder.Environment.IsDevelopment()
    ? CookieSecurePolicy.SameAsRequest
    : CookieSecurePolicy.Always;

// ── Database ────────────────────────────────────────────────────────────────
var cs = builder.Configuration.GetConnectionString("Default")
         ?? throw new InvalidOperationException(
             "Thiếu ConnectionStrings:Default. Hãy cấu hình bằng User Secrets hoặc biến môi trường ConnectionStrings__Default.");
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseMySql(cs, new MySqlServerVersion(new Version(8, 0, 36))));

// ── Bảo mật: Password Hasher & Auth Service ─────────────────────────────────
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

        // Bảo vệ cookie
        o.Cookie.HttpOnly  = true;                       // Chặn JavaScript đọc cookie
        o.Cookie.SecurePolicy = cookieSecurePolicy;
        o.Cookie.SameSite  = SameSiteMode.Strict;        // Chặn CSRF qua cross-site
        o.Cookie.Name      = "__PaintballAuth";

        o.ExpireTimeSpan   = TimeSpan.FromHours(8);
        o.SlidingExpiration = true;                      // Gia hạn khi còn hoạt động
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

// ── Seed Admin mặc định (chỉ dev, chỉ khi tài khoản chưa tồn tại) ──────────
using (var scope = app.Services.CreateScope())
{
    var db     = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<UserAccount>>();

    if (app.Environment.IsDevelopment() && db.Database.CanConnect())
    {
        const string loginId = "admin";
        if (!db.Users.Any(user => user.LoginId == loginId))
        {
            var admin = new UserAccount
            {
                FullName  = "Quản trị viên",
                LoginId   = loginId,
                Email     = "admin@paintball.vn",
                Role      = Role.Admin,
                Status    = AccountStatus.Active,
                CreatedAt = DateTime.UtcNow
            };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");
            db.Users.Add(admin);
            db.SaveChanges();
        }
    }
}

// ── Middleware Pipeline ──────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Header bảo mật
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["X-Content-Type-Options"]    = "nosniff";
    ctx.Response.Headers["X-Frame-Options"]           = "DENY";
    ctx.Response.Headers["X-XSS-Protection"]          = "1; mode=block";
    ctx.Response.Headers["Referrer-Policy"]           = "strict-origin-when-cross-origin";
    await next();
});

app.UseHttpsRedirection();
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

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
