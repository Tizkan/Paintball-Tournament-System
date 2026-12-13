using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Captain;

public class CaptainTeamAthleteTests
{
    [Fact]
    public async Task TC_126_MyTeam_FirstVisit_AutoCreatesDefaultTeamAndCaptainAthlete()
    {
        await using var db = CreateDb();
        var cap = SeedUser(db, "cap_new", "Pass@123", Role.Captain, fullName: "Nguyễn Văn An");
        var ctrl = CreateCaptainController(db, cap.Id, cap.FullName);

        var view = Assert.IsType<ViewResult>(await ctrl.MyTeam());
        var vm = Assert.IsType<CaptainDashboardVM>(view.Model);
        Assert.Contains("Nguyễn Văn An", vm.TeamName);
        Assert.Single(vm.Athletes);
    }

    [Fact]
    public async Task TC_127_CreateTeam_WhenAlreadyHasTeam_Blocked()
    {
        await using var db = CreateDb();
        var cap = SeedUser(db, "cap1", "Pass@123", Role.Captain);
        db.Teams.Add(new Team { Name = "Team 1", CaptainId = cap.Id });
        await db.SaveChangesAsync();

        var ctrl = CreateCaptainController(db, cap.Id);
        await ctrl.CreateTeam(new CreateTeamVM { Name = "Team 2" });
        Assert.Single(db.Teams);
        Assert.Contains("đã có đội tuyển rồi", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_128_EditTeam_ValidAndInvalidModel()
    {
        await using var db = CreateDb();
        var cap = SeedUser(db, "cap1", "Pass@123", Role.Captain);
        var team = new Team { Name = "Old", CaptainId = cap.Id };
        db.Teams.Add(team);
        await db.SaveChangesAsync();

        var ctrl = CreateCaptainController(db, cap.Id);
        await ctrl.EditTeam(new EditTeamVM { TeamId = team.Id, Name = "Sói Xám Paintball", Contact = "0988777666" });
        Assert.Equal("Sói Xám Paintball", (await db.Teams.FindAsync(team.Id))!.Name);

        ctrl.ModelState.AddModelError("Name", "Required");
        await ctrl.EditTeam(new EditTeamVM { TeamId = team.Id, Name = "" });
        Assert.Contains("không hợp lệ", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_129_AddAthlete_ValidAndInvalid()
    {
        await using var db = CreateDb();
        var cap = SeedUser(db, "cap1", "Pass@123", Role.Captain);
        var team = new Team { Name = "T1", CaptainId = cap.Id };
        db.Teams.Add(team);
        await db.SaveChangesAsync();

        var ctrl = CreateCaptainController(db, cap.Id);
        await ctrl.AddAthlete(new AddAthleteVM { TeamId = team.Id, FullName = "Phạm Tuấn", Contact = "0911" });
        Assert.Single(db.Athletes);

        ctrl.ModelState.AddModelError("FullName", "Required");
        await ctrl.AddAthlete(new AddAthleteVM { TeamId = team.Id, FullName = "" });
        Assert.Single(db.Athletes);
    }

    [Fact]
    public async Task TC_130_EditAthlete_FirstAthlete_SyncsCaptainFullName()
    {
        await using var db = CreateDb();
        var cap = SeedUser(db, "cap1", "Pass@123", Role.Captain, fullName: "An Old");
        var team = new Team { Name = "T1", CaptainId = cap.Id, Athletes = new List<Athlete> { new() { FullName = "An Old" }, new() { FullName = "Player 2" } } };
        db.Teams.Add(team);
        await db.SaveChangesAsync();

        var firstId = team.Athletes.OrderBy(a => a.Id).First().Id;
        await CreateCaptainController(db, cap.Id).EditAthlete(new EditAthleteVM { Id = firstId, FullName = "An Pro" });
        Assert.Equal("An Pro", (await db.Users.FindAsync(cap.Id))!.FullName);
    }

    [Fact]
    public async Task TC_131_EditAthlete_NonFirstAthlete_DoesNotChangeCaptainFullName()
    {
        await using var db = CreateDb();
        var cap = SeedUser(db, "cap1", "Pass@123", Role.Captain, fullName: "An Keep");
        var team = new Team { Name = "T1", CaptainId = cap.Id, Athletes = new List<Athlete> { new() { FullName = "An Keep" }, new() { FullName = "Player 2" } } };
        db.Teams.Add(team);
        await db.SaveChangesAsync();

        var secondId = team.Athletes.OrderBy(a => a.Id).Last().Id;
        await CreateCaptainController(db, cap.Id).EditAthlete(new EditAthleteVM { Id = secondId, FullName = "Player 2 Pro" });
        Assert.Equal("An Keep", (await db.Users.FindAsync(cap.Id))!.FullName);
    }

    [Fact]
    public async Task TC_132_DeleteAthlete_ValidAndMissing()
    {
        await using var db = CreateDb();
        var cap = SeedUser(db, "cap1", "Pass@123", Role.Captain);
        var team = new Team { Name = "T1", CaptainId = cap.Id, Athletes = new List<Athlete> { new() { FullName = "P1" } } };
        db.Teams.Add(team);
        await db.SaveChangesAsync();

        var ctrl = CreateCaptainController(db, cap.Id);
        await ctrl.DeleteAthlete(team.Athletes.First().Id);
        Assert.Empty(db.Athletes);

        await ctrl.DeleteAthlete(999999);
        Assert.Contains("Không tìm thấy", ctrl.TempData["ErrorMsg"]?.ToString());
    }

}
