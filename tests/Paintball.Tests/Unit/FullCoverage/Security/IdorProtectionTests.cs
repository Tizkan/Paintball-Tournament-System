using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Paintball.Web.Controllers;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Security;

public class IdorProtectionTests
{
    [Fact]
    public async Task TC_038_IDOR_CaptainA_CannotEditCaptainBTeam()
    {
        await using var db = CreateDb();
        var capA = SeedUser(db, "capA", "Pass@123", Role.Captain);
        var capB = SeedUser(db, "capB", "Pass@123", Role.Captain);
        var teamB = new Team { Name = "Team B", CaptainId = capB.Id };
        db.Teams.Add(teamB);
        await db.SaveChangesAsync();

        var ctrl = CreateCaptainController(db, capA.Id);
        await ctrl.EditTeam(new EditTeamVM { TeamId = teamB.Id, Name = "Hacked" });
        Assert.Equal("Team B", (await db.Teams.FindAsync(teamB.Id))!.Name);
        Assert.NotNull(ctrl.TempData["ErrorMsg"]);
    }

    [Fact]
    public async Task TC_039_IDOR_CaptainA_CannotAddAthleteToCaptainBTeam()
    {
        await using var db = CreateDb();
        var capA = SeedUser(db, "capA", "Pass@123", Role.Captain);
        var capB = SeedUser(db, "capB", "Pass@123", Role.Captain);
        var teamB = new Team { Name = "Team B", CaptainId = capB.Id };
        db.Teams.Add(teamB);
        await db.SaveChangesAsync();

        var ctrl = CreateCaptainController(db, capA.Id);
        await ctrl.AddAthlete(new AddAthleteVM { TeamId = teamB.Id, FullName = "Intruder" });
        Assert.Empty(db.Athletes.Where(a => a.TeamId == teamB.Id));
    }

    [Fact]
    public async Task TC_040_IDOR_CaptainA_CannotEditCaptainBAthlete()
    {
        await using var db = CreateDb();
        var capA = SeedUser(db, "capA", "Pass@123", Role.Captain);
        var capB = SeedUser(db, "capB", "Pass@123", Role.Captain);
        var teamB = new Team { Name = "Team B", CaptainId = capB.Id };
        db.Teams.Add(teamB);
        await db.SaveChangesAsync();
        var athB = new Athlete { TeamId = teamB.Id, FullName = "Player B" };
        db.Athletes.Add(athB);
        await db.SaveChangesAsync();

        var ctrl = CreateCaptainController(db, capA.Id);
        await ctrl.EditAthlete(new EditAthleteVM { Id = athB.Id, FullName = "Hacked Player" });
        Assert.Equal("Player B", (await db.Athletes.FindAsync(athB.Id))!.FullName);
    }

    [Fact]
    public async Task TC_041_IDOR_CaptainA_CannotDeleteCaptainBAthlete()
    {
        await using var db = CreateDb();
        var capA = SeedUser(db, "capA", "Pass@123", Role.Captain);
        var capB = SeedUser(db, "capB", "Pass@123", Role.Captain);
        var teamB = new Team { Name = "Team B", CaptainId = capB.Id };
        db.Teams.Add(teamB);
        await db.SaveChangesAsync();
        var athB = new Athlete { TeamId = teamB.Id, FullName = "Player B" };
        db.Athletes.Add(athB);
        await db.SaveChangesAsync();

        var ctrl = CreateCaptainController(db, capA.Id);
        await ctrl.DeleteAthlete(athB.Id);
        Assert.NotNull(await db.Athletes.FindAsync(athB.Id));
    }

    [Fact]
    public async Task TC_042_IDOR_RefereeA_CannotOpenRefereeBMatch()
    {
        await using var db = CreateDb();
        var refA = SeedUser(db, "refA", "Pass@123", Role.Referee);
        var refB = SeedUser(db, "refB", "Pass@123", Role.Referee);
        var tA = new Team { Name = "Team A", CaptainId = refA.Id };
        var tB = new Team { Name = "Team B", CaptainId = refB.Id };
        var tour = new Tournament { Name = "T1" };
        var grp = new TournamentGroup { Name = "Bảng A", Tournament = tour };
        var match = new Match { Group = grp, TeamA = tA, TeamB = tB, MainRefereeId = refB.Id };
        db.AddRange(tA, tB, tour, grp, match);
        await db.SaveChangesAsync();

        var ctrl = CreateRefereeController(db, refA.Id);
        var res = await ctrl.EnterScore(match.Id);
        Assert.IsType<RedirectToActionResult>(res);
        Assert.Contains("không thể mở", ctrl.TempData["ErrorMsg"]?.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task TC_043_IDOR_RefereeA_CannotPostScoreForUnassignedOrOtherMatch()
    {
        await using var db = CreateDb();
        var refA = SeedUser(db, "refA", "Pass@123", Role.Referee);
        var refB = SeedUser(db, "refB", "Pass@123", Role.Referee);
        var tA = new Team { Name = "Team A", CaptainId = refA.Id };
        var tB = new Team { Name = "Team B", CaptainId = refB.Id };
        var tour = new Tournament { Name = "T1" };
        var grp = new TournamentGroup { Name = "Bảng A", Tournament = tour };
        var m1 = new Match { Group = grp, TeamA = tA, TeamB = tB, MainRefereeId = refB.Id };
        var m2 = new Match { Group = grp, TeamA = tA, TeamB = tB, MainRefereeId = null };
        db.AddRange(tA, tB, tour, grp, m1, m2);
        await db.SaveChangesAsync();

        var ctrl = CreateRefereeController(db, refA.Id);
        await ctrl.EnterScore(new EnterScoreVM { MatchId = m1.Id, ScoreA = 5, ScoreB = 0 });
        await ctrl.EnterScore(new EnterScoreVM { MatchId = m2.Id, ScoreA = 5, ScoreB = 0 });
        Assert.Empty(db.MatchResults);
    }

    [Fact]
    public async Task TC_044_IDOR_Organizer1_CannotAccessTournament2Registration()
    {
        await using var db = CreateDb();
        var org1 = SeedUser(db, "org1", "Pass@123", Role.Organizer);
        var org2 = SeedUser(db, "org2", "Pass@123", Role.Organizer);
        var tour1 = new Tournament { Name = "T1", OrganizerUserId = org1.Id };
        var tour2 = new Tournament { Name = "T2", OrganizerUserId = org2.Id };
        var team = new Team { Name = "Team X", CaptainId = org2.Id };
        var reg2 = new Registration { Tournament = tour2, Team = team, Status = RegistrationStatus.Pending };
        db.AddRange(tour1, tour2, team, reg2);
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org1.Id);
        Assert.IsType<NotFoundResult>(await ctrl.TeamDetails(reg2.Id));
        Assert.IsType<NotFoundResult>(await ctrl.DecideRegistration(reg2.Id, true));
        Assert.IsType<NotFoundResult>(await ctrl.DeleteTeam(reg2.Id));
    }

    [Fact]
    public async Task TC_045_IDOR_Organizer1_CannotModifyTournament2AthletesOrTeam()
    {
        await using var db = CreateDb();
        var org1 = SeedUser(db, "org1", "Pass@123", Role.Organizer);
        var org2 = SeedUser(db, "org2", "Pass@123", Role.Organizer);
        var tour1 = new Tournament { Name = "T1", OrganizerUserId = org1.Id };
        var tour2 = new Tournament { Name = "T2", OrganizerUserId = org2.Id };
        var team = new Team { Name = "Team X", CaptainId = org2.Id };
        var ath = new Athlete { Team = team, FullName = "Ath X" };
        var reg2 = new Registration { Tournament = tour2, Team = team };
        db.AddRange(tour1, tour2, team, ath, reg2);
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org1.Id);
        Assert.IsType<NotFoundResult>(await ctrl.UpdateAthlete(ath.Id, "Hack", null));
        Assert.IsType<NotFoundResult>(await ctrl.DeleteAthlete(ath.Id));
        Assert.IsType<NotFoundResult>(await ctrl.UpdateTeam(reg2.Id, "Hack", null));
    }

    [Fact]
    public async Task TC_046_IDOR_Organizer1_CannotAssignOrDeleteTournament2Referee()
    {
        await using var db = CreateDb();
        var org1 = SeedUser(db, "org1", "Pass@123", Role.Organizer);
        var org2 = SeedUser(db, "org2", "Pass@123", Role.Organizer);
        var tour1 = new Tournament { Name = "T1", OrganizerUserId = org1.Id };
        var tour2 = new Tournament { Name = "T2", OrganizerUserId = org2.Id };
        db.AddRange(tour1, tour2);
        await db.SaveChangesAsync();

        var ref2 = SeedUser(db, "ref2", "Pass@123", Role.Referee, tournamentId: tour2.Id);
        var g1 = new TournamentGroup { Name = "A", TournamentId = tour1.Id };
        var g2 = new TournamentGroup { Name = "A", TournamentId = tour2.Id };
        var tA = new Team { Name = "A", CaptainId = org1.Id };
        var tB = new Team { Name = "B", CaptainId = org2.Id };
        var m1 = new Match { Group = g1, TeamA = tA, TeamB = tB };
        var m2 = new Match { Group = g2, TeamA = tA, TeamB = tB };
        db.AddRange(g1, g2, tA, tB, m1, m2);
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org1.Id);
        Assert.IsType<NotFoundResult>(await ctrl.AssignReferee(m2.Id, ref2.Id));
        await ctrl.AssignReferee(m1.Id, ref2.Id);
        Assert.Null((await db.Matches.FindAsync(m1.Id))!.MainRefereeId);
        await ctrl.DeleteReferee(ref2.Id);
        Assert.NotNull(await db.Users.FindAsync(ref2.Id));
    }

    [Fact]
    public async Task TC_047_IDOR_Organizer1_CannotApproveOrReturnTournament2Result()
    {
        await using var db = CreateDb();
        var org1 = SeedUser(db, "org1", "Pass@123", Role.Organizer);
        var org2 = SeedUser(db, "org2", "Pass@123", Role.Organizer);
        var tour1 = new Tournament { Name = "T1", OrganizerUserId = org1.Id };
        var tour2 = new Tournament { Name = "T2", OrganizerUserId = org2.Id };
        var g2 = new TournamentGroup { Name = "A", Tournament = tour2 };
        var tA = new Team { Name = "A", CaptainId = org1.Id };
        var tB = new Team { Name = "B", CaptainId = org2.Id };
        var m2 = new Match { Group = g2, TeamA = tA, TeamB = tB, Result = new MatchResult { ScoreA = 2, ScoreB = 1, Status = ResultStatus.PendingApproval } };
        db.AddRange(tour1, tour2, g2, tA, tB, m2);
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org1.Id);
        Assert.IsType<NotFoundResult>(await ctrl.ApproveResult(m2.Id));
        Assert.IsType<NotFoundResult>(await ctrl.ReturnResultToReferee(m2.Id));
    }

    [Fact]
    public async Task TC_048_IDOR_Organizer1_CannotScheduleMatchOnTournament2Court()
    {
        await using var db = CreateDb();
        var org1 = SeedUser(db, "org1", "Pass@123", Role.Organizer);
        var org2 = SeedUser(db, "org2", "Pass@123", Role.Organizer);
        var tour1 = new Tournament { Name = "T1", OrganizerUserId = org1.Id };
        var tour2 = new Tournament { Name = "T2", OrganizerUserId = org2.Id };
        var court2 = new Court { Name = "Court T2", Tournament = tour2, Available = true };
        var g1 = new TournamentGroup { Name = "A", Tournament = tour1 };
        var tA = new Team { Name = "A", CaptainId = org1.Id };
        var tB = new Team { Name = "B", CaptainId = org2.Id };
        var m1 = new Match { Group = g1, TeamA = tA, TeamB = tB };
        db.AddRange(tour1, tour2, court2, g1, tA, tB, m1);
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org1.Id);
        await ctrl.UpdateMatchSchedule(new EditScheduleTimeVM
        {
            Id = m1.Id, CourtId = court2.Id, Day = new DateOnly(2026, 7, 1),
            StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 0)
        });
        Assert.Null((await db.Matches.FindAsync(m1.Id))!.SlotId);
    }

}
