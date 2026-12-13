using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Organizer;

public class OrganizerScheduleResultFinishTests
{

    private static (UserAccount org, Tournament tour) SeedOrganizerTournament(Paintball.Web.Data.AppDbContext db, int maxTeams = 4, int groupCount = 1)
    {
        var org = SeedUser(db, "org_" + Guid.NewGuid().ToString("N")[..6], "Pass@123", Role.Organizer);
        var tour = new Tournament { Name = "Tour Org", MaxTeams = maxTeams, GroupCount = groupCount, OrganizerUserId = org.Id, Status = TournamentStatus.RegistrationOpen };
        db.Tournaments.Add(tour);
        db.SaveChanges();
        org.TournamentId = tour.Id;
        db.SaveChanges();
        return (org, tour);
    }

    [Fact]
    public async Task TC_116_UpdateMatchSchedule_ValidWithReferee_PublishesMatch()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var refOk = SeedUser(db, "ref_ok", "Pass@123", Role.Referee, tournamentId: tour.Id);
        var court = new Court { Name = "S1", Tournament = tour, Available = true };
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var m = new Match { Group = grp, TeamA = new Team { Name = "A", CaptainId = 1 }, TeamB = new Team { Name = "B", CaptainId = 2 } };
        db.AddRange(court, grp, m);
        await db.SaveChangesAsync();

        await CreateOrganizerController(db, org.Id).UpdateMatchSchedule(new EditScheduleTimeVM
        {
            Id = m.Id, CourtId = court.Id, Day = new DateOnly(2026, 7, 2),
            StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(10, 0),
            MainRefereeId = refOk.Id, Published = true
        });
        var updated = await db.Matches.FindAsync(m.Id);
        Assert.True(updated!.Published);
        Assert.NotNull(updated.SlotId);
    }

    [Fact]
    public async Task TC_117_UpdateMatchSchedule_PublishWithoutReferee_SavesDraftOnly()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var court = new Court { Name = "S1", Tournament = tour, Available = true };
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var m = new Match { Group = grp, TeamA = new Team { Name = "A", CaptainId = 1 }, TeamB = new Team { Name = "B", CaptainId = 2 } };
        db.AddRange(court, grp, m);
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org.Id);
        await ctrl.UpdateMatchSchedule(new EditScheduleTimeVM
        {
            Id = m.Id, CourtId = court.Id, Day = new DateOnly(2026, 7, 2),
            StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(10, 0), Published = true
        });
        var updated = await db.Matches.FindAsync(m.Id);
        Assert.False(updated!.Published);
        Assert.NotNull(updated.SlotId);
    }

    [Fact]
    public async Task TC_118_UpdateMatchSchedule_PublishedOrFinal_Blocked()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var court = new Court { Name = "S1", Tournament = tour, Available = true };
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var mPub = new Match { Group = grp, TeamA = new Team { Name = "A", CaptainId = 1 }, TeamB = new Team { Name = "B", CaptainId = 2 }, Published = true };
        var mFin = new Match { Group = grp, TeamA = new Team { Name = "C", CaptainId = 3 }, TeamB = new Team { Name = "D", CaptainId = 4 }, Result = new MatchResult { Status = ResultStatus.Final } };
        db.AddRange(court, grp, mPub, mFin);
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org.Id);
        await ctrl.UpdateMatchSchedule(new EditScheduleTimeVM { Id = mPub.Id, CourtId = court.Id, StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 0) });
        Assert.Contains("đã được công bố", ctrl.TempData["ErrorMsg"]?.ToString());

        await ctrl.UpdateMatchSchedule(new EditScheduleTimeVM { Id = mFin.Id, CourtId = court.Id, StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 0) });
        Assert.Contains("chốt kết quả", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_119_UpdateMatchSchedule_UnavailableCourtOrOverlap_Blocked()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var cOff = new Court { Name = "Off", Tournament = tour, Available = false };
        var cOn = new Court { Name = "On", Tournament = tour, Available = true };
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var m = new Match { Group = grp, TeamA = new Team { Name = "A", CaptainId = 1 }, TeamB = new Team { Name = "B", CaptainId = 2 } };
        db.AddRange(cOff, cOn, grp, m, new TimeSlot { Tournament = tour, Court = cOn, Day = new DateOnly(2026, 7, 2), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(10, 0) });
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org.Id);
        await ctrl.UpdateMatchSchedule(new EditScheduleTimeVM { Id = m.Id, CourtId = cOff.Id, Day = new DateOnly(2026, 7, 2), StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 0) });
        Assert.Null((await db.Matches.FindAsync(m.Id))!.SlotId);

        await ctrl.UpdateMatchSchedule(new EditScheduleTimeVM { Id = m.Id, CourtId = cOn.Id, Day = new DateOnly(2026, 7, 2), StartTime = new TimeOnly(9, 30), EndTime = new TimeOnly(10, 30) });
        Assert.Null((await db.Matches.FindAsync(m.Id))!.SlotId);
    }

    [Fact]
    public async Task TC_120_ApproveResult_PendingApproval_SetsFinal()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var m = new Match { Group = grp, TeamA = new Team { Name = "A", CaptainId = 1 }, TeamB = new Team { Name = "B", CaptainId = 2 }, Result = new MatchResult { ScoreA = 3, ScoreB = 2, Status = ResultStatus.PendingApproval } };
        db.AddRange(grp, m);
        await db.SaveChangesAsync();

        await CreateOrganizerController(db, org.Id).ApproveResult(m.Id);
        Assert.Equal(ResultStatus.Final, (await db.Matches.Include(x => x.Result).FirstAsync(x => x.Id == m.Id)).Result!.Status);
    }

    [Fact]
    public async Task TC_121_ReturnResultToReferee_PendingApproval_SetsDraft()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var m = new Match { Group = grp, TeamA = new Team { Name = "A", CaptainId = 1 }, TeamB = new Team { Name = "B", CaptainId = 2 }, Result = new MatchResult { ScoreA = 3, ScoreB = 2, Status = ResultStatus.PendingApproval } };
        db.AddRange(grp, m);
        await db.SaveChangesAsync();

        await CreateOrganizerController(db, org.Id).ReturnResultToReferee(m.Id);
        Assert.Equal(ResultStatus.Draft, (await db.Matches.Include(x => x.Result).FirstAsync(x => x.Id == m.Id)).Result!.Status);
    }

    [Fact]
    public async Task TC_122_ApproveOrReturnResult_WhenNotPending_ReturnsNotFound()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var mDraft = new Match { Group = grp, TeamA = new Team { Name = "A", CaptainId = 1 }, TeamB = new Team { Name = "B", CaptainId = 2 }, Result = new MatchResult { Status = ResultStatus.Draft } };
        db.AddRange(grp, mDraft);
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org.Id);
        Assert.IsType<NotFoundResult>(await ctrl.ApproveResult(mDraft.Id));
        Assert.IsType<NotFoundResult>(await ctrl.ReturnResultToReferee(mDraft.Id));
    }

    [Fact]
    public async Task TC_123_Finish_FinishesTournamentLocksAccountsAndSignsOut()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var refU = SeedUser(db, "ref_fin", "Pass@123", Role.Referee, tournamentId: tour.Id);
        var auth = new StubAuthenticationService();

        var res = await CreateOrganizerController(db, org.Id, auth).Finish();
        Assert.IsType<RedirectToActionResult>(res);
        Assert.Equal(TournamentStatus.Finished, (await db.Tournaments.FindAsync(tour.Id))!.Status);
        Assert.Equal(AccountStatus.Locked, (await db.Users.FindAsync(org.Id))!.Status);
        Assert.Equal(AccountStatus.Locked, (await db.Users.FindAsync(refU.Id))!.Status);
        Assert.Equal(1, auth.SignOutCount);
    }

    [Fact]
    public async Task TC_124_AfterFinish_OrganizerAndRefereeCannotLogin()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var refU = SeedUser(db, "ref_fin2", "Pass@123", Role.Referee, tournamentId: tour.Id);
        await CreateOrganizerController(db, org.Id).Finish();

        var acc = CreateAccountController(db);
        var r1 = await acc.Login(new LoginVM { LoginId = org.LoginId, Password = "Pass@123" });
        var r2 = await acc.Login(new LoginVM { LoginId = refU.LoginId, Password = "Pass@123" });
        Assert.IsType<ViewResult>(r1);
        Assert.IsType<ViewResult>(r2);
    }

    [Fact]
    public async Task TC_125_Finish_WhenAlreadyFinished_ReturnsNotFound()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        tour.Status = TournamentStatus.Finished;
        await db.SaveChangesAsync();

        var res = await CreateOrganizerController(db, org.Id).Finish();
        Assert.IsType<NotFoundResult>(res);
    }

}
