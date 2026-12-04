using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Paintball.Web.Services;

namespace Paintball.Web.Controllers;

public class AccountController : Controller
{
    private readonly IAuthService _auth;
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<UserAccount> _hasher;

    public AccountController(IAuthService auth, AppDbContext db, IPasswordHasher<UserAccount> hasher)
    {
        _auth = auth;
        _db = db;
        _hasher = hasher;
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        return View(new LoginVM { ReturnUrl = returnUrl });
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var outcome = await _auth.LoginAsync(vm.LoginId, vm.Password);
        switch (outcome.Result)
        {
            case LoginResult.Success:
                var user = outcome.User!;
                var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new(ClaimTypes.Name, user.FullName),
                    new(ClaimTypes.Role, user.Role.ToString()),
                    new("LoginId", user.LoginId),
                    new("MustChangePassword", user.MustChangePassword ? "true" : "false")
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity),
                    new AuthenticationProperties
                    {
                        IsPersistent = false,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8),
                        AllowRefresh = true
                    });

                if (user.MustChangePassword) return RedirectToAction(nameof(ChangePassword));
                if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
                    return Redirect(vm.ReturnUrl);

                return RedirectByRole(user.Role);

            case LoginResult.TemporarilyLocked:
                ModelState.AddModelError("", "Tài khoản đã bị khóa tạm thời do đăng nhập sai quá nhiều lần. Vui lòng thử lại sau 15 phút.");
                return View(vm);

            case LoginResult.AccountLocked:
                ModelState.AddModelError("", "Tài khoản đã bị khóa. Vui lòng liên hệ ban tổ chức.");
                return View(vm);

            default:
                ModelState.AddModelError("", "Thông tin đăng nhập không chính xác.");
                return View(vm);
        }
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        return View(new RegisterVM());
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVM vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var result = await _auth.RegisterAsync(vm);
        switch (result)
        {
            case RegisterResult.Success:
                TempData["SuccessMsg"] = "Đăng ký tài khoản Đội trưởng thành công! Vui lòng đăng nhập.";
                return RedirectToAction(nameof(Login));
            case RegisterResult.LoginIdTaken:
                ModelState.AddModelError(nameof(vm.LoginId), "Tên tài khoản này đã được sử dụng.");
                return View(vm);
            case RegisterResult.EmailTaken:
                ModelState.AddModelError(nameof(vm.Email), "Email này đã được đăng ký.");
                return View(vm);
            default:
                ModelState.AddModelError("", "Không thể đăng ký tài khoản. Vui lòng thử lại.");
                return View(vm);
        }
    }

    [HttpGet, Authorize]
    public IActionResult ChangePassword() => View();

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(string newPassword, string confirmPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 10 || newPassword != confirmPassword)
        {
            ModelState.AddModelError(string.Empty, "Mật khẩu phải dài ít nhất 10 ký tự và hai ô phải khớp.");
            return View();
        }
        var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!long.TryParse(id, out var userId)) return Forbid();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId && u.Status == AccountStatus.Active);
        if (user == null) return Forbid();

        user.PasswordHash = _hasher.HashPassword(user, newPassword);
        user.MustChangePassword = false;
        await _db.SaveChangesAsync();

        var claims = User.Claims.Where(c => c.Type != "MustChangePassword").ToList();
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        TempData["SuccessMsg"] = "Đã đổi mật khẩu.";
        return RedirectByRole(user.Role);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet, AllowAnonymous]
    public IActionResult AccessDenied() => View();

    private IActionResult RedirectByRole(Role role) => role switch
    {
        Role.Admin => RedirectToAction("Index", "Admin"),
        Role.Organizer => RedirectToAction("Index", "Organizer"),
        Role.Referee => RedirectToAction("MyMatches", "Referee"),
        Role.Captain => RedirectToAction("MyTeam", "Captain"),
        _ => RedirectToAction("Index", "Home")
    };
}
