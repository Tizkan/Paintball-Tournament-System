using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Paintball.Web.Services;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.EndToEnd;

public class EndToEndFlowTests
{
    [Fact]
    public async Task TC_157_E2E_FullTournamentLifecycle()
    {
        await using var db = CreateDb();
        db.GmailIntegrations.Add(new GmailIntegration { Id = 1, SenderEmail = "a@gmail.com", ProtectedRefreshToken = "tok" });
        await db.SaveChangesAsync();

        // 1. Submit request
        await CreateTournamentRequestsController(db).Create(new SubmitTournamentRequestVM
        {
            OrganizerName = "BTC E2E", OrganizerEmail = "e2e@test.com", OrganizerLoginId = "org_e2e",
            TournamentName = "Cup E2E", RegistrationStart = DateTime.Now.AddDays(-1), RegistrationEnd = DateTime.Now.AddDays(5),
            MaxTeams = 4, PointsWin = 3, PointsDraw = 1, PointsLoss = 0, CourtName = "Sân E2E", Province = "HCM", CourtAddress = "Q7"
        });
        var req = await db.TournamentRequests.SingleAsync();

        // 2. Admin approves
        await CreateAdminController(db).ApproveTournamentRequest(req.Id);
        var tour = await db.Tournaments.Include(t => t.Courts).SingleAsync();
        var org = await db.Users.SingleAsync(u => u.Role == Role.Organizer && u.TournamentId == tour.Id);
        var refU = await db.Users.SingleAsync(u => u.Role == Role.Referee && u.TournamentId == tour.Id);

        // 3. 4 Captains register
        for (var i = 1; i <= 4; i++)
        {
            var cap = SeedUser(db, $"cap_e2e_{i}", "Pass@1234", Role.Captain, fullName: $"Cap {i}");
            var capCtrl = CreateCaptainController(db, cap.Id, cap.FullName);
            await capCtrl.MyTeam();
            await capCtrl.RegisterTournament(tour.Id);
        }

        // 4. Organizer approves all 4 teams -> 6 matches generated
        var orgCtrl = CreateOrganizerController(db, org.Id);
        foreach (var regId in await db.Registrations.Select(r => r.Id).ToListAsync())
            await orgCtrl.DecideRegistration(regId, true);
        Assert.Equal(6, await db.Matches.CountAsync());

        // 5. Organizer schedules & publishes first match
        var firstMatch = await db.Matches.FirstAsync();
        await orgCtrl.UpdateMatchSchedule(new EditScheduleTimeVM
        {
            Id = firstMatch.Id, CourtId = tour.Courts.First().Id, Day = new DateOnly(2026, 7, 1),
            StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 0), MainRefereeId = refU.Id, Published = true
        });

        // 6. Referee enters score & submits; Organizer approves
        await CreateRefereeController(db, refU.Id).EnterScore(new EnterScoreVM { MatchId = firstMatch.Id, ScoreA = 4, ScoreB = 1, SubmitForApproval = true });
        await orgCtrl.ApproveResult(firstMatch.Id);

        // 7. Organizer finishes tournament
        await orgCtrl.Finish();
        Assert.Equal(TournamentStatus.Finished, (await db.Tournaments.FindAsync(tour.Id))!.Status);
        Assert.Equal(AccountStatus.Locked, (await db.Users.FindAsync(org.Id))!.Status);
    }

    [Fact]
    public async Task TC_158_E2E_ReturnResultToRefereeAndResubmit()
    {
        await using var db = CreateDb();
        var org = SeedUser(db, "org_ret", "Pass@123", Role.Organizer);
        var tour = new Tournament { Name = "T", OrganizerUserId = org.Id };
        db.Tournaments.Add(tour);
        await db.SaveChangesAsync();
        org.TournamentId = tour.Id;
        var refU = SeedUser(db, "ref_ret", "Pass@123", Role.Referee, tournamentId: tour.Id);
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var m = new Match { Group = grp, TeamA = new Team { Name = "A", CaptainId = 1 }, TeamB = new Team { Name = "B", CaptainId = 2 }, MainRefereeId = refU.Id };
        db.AddRange(grp, m);
        await db.SaveChangesAsync();

        var refCtrl = CreateRefereeController(db, refU.Id);
        var orgCtrl = CreateOrganizerController(db, org.Id);

        await refCtrl.EnterScore(new EnterScoreVM { MatchId = m.Id, ScoreA = 5, ScoreB = 0, SubmitForApproval = true });
        await orgCtrl.ReturnResultToReferee(m.Id);
        await refCtrl.EnterScore(new EnterScoreVM { MatchId = m.Id, ScoreA = 2, ScoreB = 1, SubmitForApproval = true });
        await orgCtrl.ApproveResult(m.Id);

        var finalRes = await db.MatchResults.SingleAsync(r => r.MatchId == m.Id);
        Assert.Equal(ResultStatus.Final, finalRes.Status);
        Assert.Equal(2, finalRes.ScoreA);
        Assert.Equal(1, finalRes.ScoreB);
    }

    [Fact]
    public async Task TC_159_E2E_MidTournamentRefereeUnassignAndRescheduleConsistency()
    {
        await using var db = CreateDb();
        var org = SeedUser(db, "org_c", "Pass@123", Role.Organizer);
        var tour = new Tournament { Name = "T", OrganizerUserId = org.Id };
        db.Tournaments.Add(tour);
        await db.SaveChangesAsync();
        org.TournamentId = tour.Id;
        var refA = SeedUser(db, "refA_c", "Pass@123", Role.Referee, tournamentId: tour.Id);
        var refB = SeedUser(db, "refB_c", "Pass@123", Role.Referee, tournamentId: tour.Id);
        var court = new Court { Name = "S1", Tournament = tour, Available = true };
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var m = new Match { Group = grp, TeamA = new Team { Name = "A", CaptainId = 1 }, TeamB = new Team { Name = "B", CaptainId = 2 }, MainRefereeId = refA.Id, Published = true };
        db.AddRange(court, grp, m);
        await db.SaveChangesAsync();

        var orgCtrl = CreateOrganizerController(db, org.Id);
        await orgCtrl.AssignReferee(m.Id, null);
        Assert.False((await db.Matches.FindAsync(m.Id))!.Published);

        await orgCtrl.UpdateMatchSchedule(new EditScheduleTimeVM
        {
            Id = m.Id, CourtId = court.Id, Day = new DateOnly(2026, 7, 5),
            StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(11, 0), MainRefereeId = refB.Id, Published = true
        });

        var viewA = Assert.IsType<ViewResult>(await CreateRefereeController(db, refA.Id).MyMatches());
        var viewB = Assert.IsType<ViewResult>(await CreateRefereeController(db, refB.Id).MyMatches());
        Assert.Empty((IEnumerable<RefereeMatchVM>)viewA.Model!);
        Assert.Single((IEnumerable<RefereeMatchVM>)viewB.Model!);
    }

    [Fact]
    public async Task TC_160_E2E_DeleteActiveTournamentPreservesCaptainTeamsAndAthletes()
    {
        await using var db = CreateDb();
        var org = SeedUser(db, "org_d", "Pass@123", Role.Organizer);
        var cap = SeedUser(db, "cap_d", "Pass@123", Role.Captain, fullName: "Cap D");
        var tour = new Tournament { Name = "T Del", OrganizerUserId = org.Id };
        db.Tournaments.Add(tour);
        await db.SaveChangesAsync();
        org.TournamentId = tour.Id;
        var team = new Team { Name = "Team D", CaptainId = cap.Id, Athletes = new List<Athlete> { new() { FullName = "Ath D" } } };
        db.AddRange(team, new Registration { Tournament = tour, Team = team, Status = RegistrationStatus.Approved });
        await db.SaveChangesAsync();

        await CreateAdminController(db).DeleteTournament(tour.Id);
        Assert.Null(await db.Users.FindAsync(org.Id));

        var view = Assert.IsType<ViewResult>(await CreateCaptainController(db, cap.Id, cap.FullName).MyTeam());
        var vm = Assert.IsType<CaptainDashboardVM>(view.Model);
        Assert.Equal("Team D", vm.TeamName);
        Assert.Single(vm.Athletes);
    }

}
