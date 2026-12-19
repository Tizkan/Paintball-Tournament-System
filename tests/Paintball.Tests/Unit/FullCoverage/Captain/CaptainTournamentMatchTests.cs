using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Captain;

public class CaptainTournamentMatchTests
{
    [Fact]
    public async Task TC_133_Tournaments_ReturnsTournamentListView()
    {
        await using var db = CreateDb();
        var cap = SeedUser(db, "cap1", "Pass@123", Role.Captain);
        db.Tournaments.Add(new Tournament { Name = "Cup 1", MaxTeams = 8 });
        await db.SaveChangesAsync();

        var view = Assert.IsType<ViewResult>(await CreateCaptainController(db, cap.Id).Tournaments());
        var list = Assert.IsAssignableFrom<List<CaptainTournamentRegVM>>(view.Model);
        Assert.Single(list);
    }

    [Fact]
    public async Task TC_134_RegisterTournament_Valid_CreatesPendingRegistration()
    {
        await using var db = CreateDb();
        var cap = SeedUser(db, "cap1", "Pass@123", Role.Captain);
        var team = new Team { Name = "T1", CaptainId = cap.Id };
        var tour = new Tournament { Name = "Cup 1", MaxTeams = 8, Status = TournamentStatus.RegistrationOpen, RegistrationStart = DateTime.Now.AddDays(-1), RegistrationEnd = DateTime.Now.AddDays(5) };
        db.AddRange(team, tour);
        await db.SaveChangesAsync();

        await CreateCaptainController(db, cap.Id).RegisterTournament(tour.Id);
        var reg = await db.Registrations.SingleAsync();
        Assert.Equal(RegistrationStatus.Pending, reg.Status);
    }

    [Fact]
    public async Task TC_135_RegisterTournament_Duplicate_Blocked()
    {
        await using var db = CreateDb();
        var cap = SeedUser(db, "cap1", "Pass@123", Role.Captain);
        var team = new Team { Name = "T1", CaptainId = cap.Id };
        var tour = new Tournament { Name = "Cup 1", MaxTeams = 8 };
        db.AddRange(team, tour, new Registration { Tournament = tour, Team = team, Status = RegistrationStatus.Pending });
        await db.SaveChangesAsync();

        var ctrl = CreateCaptainController(db, cap.Id);
        await ctrl.RegisterTournament(tour.Id);
        Assert.Single(db.Registrations);
        Assert.Contains("đã đăng ký giải đấu này rồi", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_136_RegisterTournament_NonExistentTournament_Blocked()
    {
        await using var db = CreateDb();
        var cap = SeedUser(db, "cap1", "Pass@123", Role.Captain);
        db.Teams.Add(new Team { Name = "T1", CaptainId = cap.Id });
        await db.SaveChangesAsync();

        var ctrl = CreateCaptainController(db, cap.Id);
        await ctrl.RegisterTournament(999999);
        Assert.Contains("không tồn tại", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_137_RegisterTournament_ExpiredOrFinishedTournament_ShouldBeBlocked()
    {
        await using var db = CreateDb();
        var cap = SeedUser(db, "cap1", "Pass@123", Role.Captain);
        var team = new Team { Name = "T1", CaptainId = cap.Id };
        var tour = new Tournament
        {
            Name = "Expired Cup", MaxTeams = 8, Status = TournamentStatus.Finished,
            RegistrationStart = DateTime.Now.AddDays(-20), RegistrationEnd = DateTime.Now.AddDays(-5)
        };
        db.AddRange(team, tour);
        await db.SaveChangesAsync();

        var ctrl = CreateCaptainController(db, cap.Id);
        await ctrl.RegisterTournament(tour.Id);
        // Real bug check: RegisterTournament should reject finished / expired tournaments!
        Assert.Empty(db.Registrations);
    }

    [Fact]
    public async Task TC_138_MyMatches_OnlyReturnsOwnTeamMatches()
    {
        await using var db = CreateDb();
        var cap1 = SeedUser(db, "cap1", "Pass@123", Role.Captain);
        var cap2 = SeedUser(db, "cap2", "Pass@123", Role.Captain);
        var cap3 = SeedUser(db, "cap3", "Pass@123", Role.Captain);
        var cap4 = SeedUser(db, "cap4", "Pass@123", Role.Captain);
        var t1 = new Team { Name = "MyTeam", CaptainId = cap1.Id };
        var t2 = new Team { Name = "Opp", CaptainId = cap2.Id };
        var t3 = new Team { Name = "Other1", CaptainId = cap3.Id };
        var t4 = new Team { Name = "Other2", CaptainId = cap4.Id };
        var tour = new Tournament { Name = "Cup" };
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        db.AddRange(t1, t2, t3, t4, tour, grp,
            new Match { Group = grp, TeamA = t1, TeamB = t2, Published = true },
            new Match { Group = grp, TeamA = t3, TeamB = t4, Published = true });
        await db.SaveChangesAsync();

        var view = Assert.IsType<ViewResult>(await CreateCaptainController(db, cap1.Id).MyMatches());
        var matches = Assert.IsAssignableFrom<IEnumerable<PublicScheduleVM>>(view.Model);
        Assert.Single(matches);
    }

}
