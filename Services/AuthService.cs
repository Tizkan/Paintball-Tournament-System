using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;

namespace Paintball.Web.Services;

// ─── Kết quả đăng nhập ──────────────────────────────────────────────────────
public enum LoginResult { Success, InvalidCredentials, AccountLocked, TemporarilyLocked }

public record LoginOutcome(LoginResult Result, UserAccount? User = null);

// ─── Kết quả đăng ký ────────────────────────────────────────────────────────
public enum RegisterResult { Success, LoginIdTaken, EmailTaken }

// ─── Interface ──────────────────────────────────────────────────────────────
public interface IAuthService
{
    Task<LoginOutcome> LoginAsync(string loginId, string password);
    Task<RegisterResult> RegisterAsync(RegisterVM vm);
}

// ─── Implementation ─────────────────────────────────────────────────────────
public class AuthService : IAuthService
{
    // Khóa tạm thời sau N lần sai liên tiếp
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(15);

    private readonly AppDbContext _db;
    private readonly IPasswordHasher<UserAccount> _hasher;

    public AuthService(AppDbContext db, IPasswordHasher<UserAccount> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    // ── Đăng nhập ─────────────────────────────────────────────────────────
    public async Task<LoginOutcome> LoginAsync(string loginId, string password)
    {
        // Normalize để tránh case-sensitivity
        var id = loginId.Trim().ToLowerInvariant();
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.LoginId.ToLower() == id);

        // Luôn trả về cùng một thông báo để tránh user enumeration
        if (user == null)
        {
            // Vẫn chạy hash giả để tránh timing attack
            _hasher.HashPassword(new UserAccount(), password);
            return new LoginOutcome(LoginResult.InvalidCredentials);
        }

        // Kiểm tra khóa vĩnh viễn (Admin lock)
        if (user.Status == AccountStatus.Locked)
            return new LoginOutcome(LoginResult.AccountLocked);

        // Kiểm tra khóa tạm thời (brute-force)
        if (user.IsTemporarilyLocked())
            return new LoginOutcome(LoginResult.TemporarilyLocked);

        // Xác minh mật khẩu
        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);

        if (result == PasswordVerificationResult.Failed)
        {
            user.FailedLoginCount++;
            if (user.FailedLoginCount >= MaxFailedAttempts)
                user.LockedUntil = DateTime.UtcNow.Add(LockDuration);

            await _db.SaveChangesAsync();
            return new LoginOutcome(LoginResult.InvalidCredentials);
        }

        // Đăng nhập thành công: reset bộ đếm thất bại
        user.FailedLoginCount = 0;
        user.LockedUntil = null;
        user.LastLoginAt = DateTime.UtcNow;

        // Nâng cấp hash nếu cần (rehash với thuật toán mạnh hơn)
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
            user.PasswordHash = _hasher.HashPassword(user, password);

        await _db.SaveChangesAsync();
        return new LoginOutcome(LoginResult.Success, user);
    }

    // ── Đăng ký ───────────────────────────────────────────────────────────
    public async Task<RegisterResult> RegisterAsync(RegisterVM vm)
    {
        var loginId = vm.LoginId.Trim().ToLowerInvariant();

        // Kiểm tra trùng tài khoản (case-insensitive)
        bool loginIdTaken = await _db.Users
            .AnyAsync(u => u.LoginId.ToLower() == loginId);
        if (loginIdTaken)
            return RegisterResult.LoginIdTaken;

        // Kiểm tra trùng email (nếu có)
        if (!string.IsNullOrWhiteSpace(vm.Email))
        {
            var email = vm.Email.Trim().ToLowerInvariant();
            bool emailTaken = await _db.Users
                .AnyAsync(u => u.Email != null && u.Email.ToLower() == email);
            if (emailTaken)
                return RegisterResult.EmailTaken;
        }

        var newUser = new UserAccount
        {
            FullName    = vm.FullName.Trim(),
            LoginId     = loginId,
            Email       = vm.Email?.Trim().ToLowerInvariant(),
            PhoneNumber = vm.PhoneNumber?.Trim(),
            Role        = Role.Captain,          // Mặc định: Đội trưởng
            Status      = AccountStatus.Active,
            CreatedAt   = DateTime.UtcNow
        };
        // Hash mật khẩu với ASP.NET Identity PasswordHasher (BCrypt v3)
        newUser.PasswordHash = _hasher.HashPassword(newUser, vm.Password);

        _db.Users.Add(newUser);
        await _db.SaveChangesAsync();
        return RegisterResult.Success;
    }
}
