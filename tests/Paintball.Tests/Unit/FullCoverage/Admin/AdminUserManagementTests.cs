using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Admin;

public class AdminUserManagementTests
{
    [Fact]
    public async Task TC_084_ToggleUserStatus_SwitchesActiveAndLocked()
    {
        await using var db = CreateDb();
        var u = SeedUser(db, "cap1", "Pass@123", Role.Captain);
        var ctrl = CreateAdminController(db);

        await ctrl.ToggleUserStatus(u.Id);
        Assert.Equal(AccountStatus.Locked, (await db.Users.FindAsync(u.Id))!.Status);
        await ctrl.ToggleUserStatus(u.Id);
        Assert.Equal(AccountStatus.Active, (await db.Users.FindAsync(u.Id))!.Status);
    }

    [Fact]
    public async Task TC_085_ToggleUserStatus_DefaultAdminSelfLock_ShouldBeBlocked()
    {
        await using var db = CreateDb();
        var admin = SeedUser(db, "admin", "Admin@123", Role.Admin);
        var ctrl = CreateAdminController(db, admin.Id);

        await ctrl.ToggleUserStatus(admin.Id);
        // Real bug check: Admin should NOT be allowed to lock default admin account
        Assert.Equal(AccountStatus.Active, (await db.Users.FindAsync(admin.Id))!.Status);
    }

    [Fact]
    public async Task TC_086_ChangeUserRole_DefaultAdmin_Blocked()
    {
        await using var db = CreateDb();
        var admin = SeedUser(db, "admin", "Admin@123", Role.Admin);
        var ctrl = CreateAdminController(db, admin.Id);

        await ctrl.ChangeUserRole(admin.Id, Role.Captain);
        Assert.Equal(Role.Admin, (await db.Users.FindAsync(admin.Id))!.Role);
        Assert.Contains("admin mặc định", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_087_ChangeUserRole_ToOrganizerWithoutTournament_Blocked()
    {
        await using var db = CreateDb();
        var cap = SeedUser(db, "cap1", "Pass@123", Role.Captain);
        var ctrl = CreateAdminController(db);

        await ctrl.ChangeUserRole(cap.Id, Role.Organizer);
        Assert.Equal(Role.Captain, (await db.Users.FindAsync(cap.Id))!.Role);
        Assert.Contains("duyệt yêu cầu tạo giải", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_088_ChangeUserRole_InvalidEnumValue_Blocked()
    {
        await using var db = CreateDb();
        var cap = SeedUser(db, "cap1", "Pass@123", Role.Captain);
        var ctrl = CreateAdminController(db);

        await ctrl.ChangeUserRole(cap.Id, (Role)999);
        Assert.Equal(Role.Captain, (await db.Users.FindAsync(cap.Id))!.Role);
        Assert.Contains("không hợp lệ", ctrl.TempData["ErrorMsg"]?.ToString());
    }

}
