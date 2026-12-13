using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Admin;

public class AdminTournamentManagementTests
{
    [Fact]
    public async Task TC_073_EditTournament_Valid_UpdatesTournamentAndGroupCount()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "Old", MaxTeams = 4, GroupCount = 1, Rule = new ScoringRule { PointsWin = 3, PointsDraw = 1, PointsLoss = 0 } };
        db.Tournaments.Add(tour);
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.EditTournament(new EditTournamentVM
        {
            Id = tour.Id, Name = "New Tour", MaxTeams = 12, Status = "RegistrationOpen",
            RegistrationStart = new DateTime(2026, 6, 1), RegistrationEnd = new DateTime(2026, 6, 15),
            PointsWin = 5, PointsDraw = 2, PointsLoss = 0
        });
        var updated = await db.Tournaments.Include(t => t.Rule).FirstAsync(t => t.Id == tour.Id);
        Assert.Equal("New Tour", updated.Name);
        Assert.Equal(5, updated.Rule!.PointsWin);
        Assert.True(updated.GroupCount >= 2);
    }

    [Fact]
    public async Task TC_074_EditTournament_InvalidModelOrMissingId_SetsErrorMsg()
    {
        await using var db = CreateDb();
        var ctrl = CreateAdminController(db);
        ctrl.ModelState.AddModelError("Name", "Required");
        await ctrl.EditTournament(new EditTournamentVM { Id = 1, Name = "" });
        Assert.Contains("không hợp lệ", ctrl.TempData["ErrorMsg"]?.ToString());

        ctrl.ModelState.Clear();
        await ctrl.EditTournament(new EditTournamentVM
        {
            Id = 999999, Name = "X", MaxTeams = 4,
            RegistrationStart = new DateTime(2026, 6, 1), RegistrationEnd = new DateTime(2026, 6, 15),
            PointsWin = 3, PointsDraw = 1, PointsLoss = 0
        });
        Assert.Contains("Không tìm thấy", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_075_EditTournament_EndBeforeStartOrInvalidPoints_ShouldReject()
    {
        await using var db = CreateDb();
        var tour = new Tournament
        {
            Name = "T1", MaxTeams = 8,
            RegistrationStart = new DateTime(2026, 6, 1), RegistrationEnd = new DateTime(2026, 6, 15),
            Rule = new ScoringRule { PointsWin = 3, PointsDraw = 1, PointsLoss = 0 }
        };
        db.Tournaments.Add(tour);
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.EditTournament(new EditTournamentVM
        {
            Id = tour.Id, Name = "T1", MaxTeams = 8, Status = "RegistrationOpen",
            RegistrationStart = new DateTime(2026, 7, 10), RegistrationEnd = new DateTime(2026, 7, 1),
            PointsWin = 1, PointsDraw = 3, PointsLoss = 0
        });
        // Real bug check: EditTournament should reject EndDate < StartDate & Win < Draw
        Assert.NotNull(ctrl.TempData["ErrorMsg"]);
    }

    [Fact]
    public async Task TC_076_DeleteTournament_RemovesScopedDataKeepsTeamsAndAthletes()
    {
        await using var db = CreateDb();
        var org = SeedUser(db, "org_del", "Pass@123", Role.Organizer);
        var refU = SeedUser(db, "ref_del", "Pass@123", Role.Referee);
        var cap = SeedUser(db, "cap_keep", "Pass@123", Role.Captain);
        var team = new Team { Name = "Keep Team", CaptainId = cap.Id, Athletes = new List<Athlete> { new() { FullName = "Keep Ath" } } };
        var tour = new Tournament { Name = "Del Tour", OrganizerUserId = org.Id, RefereeUserId = refU.Id, Rule = new ScoringRule() };
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var court = new Court { Name = "S1", Tournament = tour };
        var reg = new Registration { Tournament = tour, Team = team, Status = RegistrationStatus.Approved };
        db.AddRange(team, tour, grp, court, reg);
        await db.SaveChangesAsync();
        org.TournamentId = tour.Id;
        refU.TournamentId = tour.Id;
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.DeleteTournament(tour.Id);
        Assert.Empty(db.Tournaments);
        Assert.Null(await db.Users.FindAsync(org.Id));
        Assert.Null(await db.Users.FindAsync(refU.Id));
        Assert.NotNull(await db.Teams.FindAsync(team.Id));
        Assert.Single(db.Athletes);
    }

    [Fact]
    public async Task TC_077_DeleteTournament_DeletedOrganizerCannotLogin()
    {
        await using var db = CreateDb();
        var org = SeedUser(db, "org_gone", "Pass@123", Role.Organizer);
        var tour = new Tournament { Name = "T", OrganizerUserId = org.Id };
        db.Tournaments.Add(tour);
        await db.SaveChangesAsync();
        org.TournamentId = tour.Id;
        await db.SaveChangesAsync();

        await CreateAdminController(db).DeleteTournament(tour.Id);
        var acc = CreateAccountController(db);
        var res = await acc.Login(new LoginVM { LoginId = "org_gone", Password = "Pass@123" });
        Assert.IsType<ViewResult>(res);
    }

    [Fact]
    public async Task TC_078_DeleteTournament_NotFound_SetsErrorMsg()
    {
        await using var db = CreateDb();
        var ctrl = CreateAdminController(db);
        await ctrl.DeleteTournament(999999);
        Assert.Contains("Không tìm thấy", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_079_GenerateTournamentGroups_8ApprovedTeams_Creates2Groups12Matches()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "T8", MaxTeams = 8, Status = TournamentStatus.RegistrationOpen };
        db.Tournaments.Add(tour);
        for (var i = 1; i <= 8; i++)
        {
            var t = new Team { Name = $"Team {i}", CaptainId = i };
            db.Teams.Add(t);
            db.Registrations.Add(new Registration { Tournament = tour, Team = t, Status = RegistrationStatus.Approved });
        }
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.GenerateTournamentGroups(tour.Id);
        Assert.Equal(2, db.Groups.Count(g => g.TournamentId == tour.Id));
        Assert.Equal(12, db.Matches.Count());
        Assert.Equal(8, db.Rankings.Count());
        Assert.Equal(TournamentStatus.GroupsDrawn, (await db.Tournaments.FindAsync(tour.Id))!.Status);
    }

    [Fact]
    public async Task TC_080_GenerateTournamentGroups_LessThan2Teams_Blocked()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "T1", MaxTeams = 8 };
        var t1 = new Team { Name = "Only 1", CaptainId = 1 };
        db.AddRange(tour, t1, new Registration { Tournament = tour, Team = t1, Status = RegistrationStatus.Approved });
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.GenerateTournamentGroups(tour.Id);
        Assert.Contains("ít nhất 2 đội", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_081_GenerateTournamentGroups_ExceedsMaxTeams_Blocked()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "TMax", MaxTeams = 4 };
        db.Tournaments.Add(tour);
        for (var i = 1; i <= 5; i++)
        {
            var t = new Team { Name = $"Team {i}", CaptainId = i };
            db.Teams.Add(t);
            db.Registrations.Add(new Registration { Tournament = tour, Team = t, Status = RegistrationStatus.Approved });
        }
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.GenerateTournamentGroups(tour.Id);
        Assert.Contains("vượt quá giới hạn", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_082_GenerateTournamentGroups_AlreadyHasMatches_Blocked()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "TExist", MaxTeams = 4 };
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var t1 = new Team { Name = "T1", CaptainId = 1 };
        var t2 = new Team { Name = "T2", CaptainId = 2 };
        db.AddRange(tour, grp, t1, t2,
            new Registration { Tournament = tour, Team = t1, Status = RegistrationStatus.Approved },
            new Registration { Tournament = tour, Team = t2, Status = RegistrationStatus.Approved },
            new Match { Group = grp, TeamA = t1, TeamB = t2 });
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.GenerateTournamentGroups(tour.Id);
        Assert.Contains("đã có trận đấu", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_083_GenerateTournamentGroups_Odd7Teams_BalancedGroups9Matches()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "T7", MaxTeams = 8 };
        db.Tournaments.Add(tour);
        for (var i = 1; i <= 7; i++)
        {
            var t = new Team { Name = $"Team {i}", CaptainId = i };
            db.Teams.Add(t);
            db.Registrations.Add(new Registration { Tournament = tour, Team = t, Status = RegistrationStatus.Approved });
        }
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.GenerateTournamentGroups(tour.Id);
        Assert.Equal(2, db.Groups.Count(g => g.TournamentId == tour.Id));
        Assert.Equal(9, db.Matches.Count());
    }

}
