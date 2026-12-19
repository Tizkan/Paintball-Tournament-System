using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Admin;

public class AdminScheduleAndCourtTests
{
    [Fact]
    public async Task TC_089_CreateMatch_Valid_CreatesSlotAndMatch()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "T1" };
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var court = new Court { Name = "S1", Tournament = tour, Available = true };
        var tA = new Team { Name = "A", CaptainId = 1 };
        var tB = new Team { Name = "B", CaptainId = 2 };
        db.AddRange(tour, grp, court, tA, tB);
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.CreateMatch(new CreateScheduleMatchVM
        {
            TournamentId = tour.Id, GroupId = grp.Id, CourtId = court.Id,
            TeamAId = tA.Id, TeamBId = tB.Id, Day = new DateOnly(2026, 7, 1),
            StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 0)
        });
        Assert.Single(db.Matches);
        Assert.Single(db.TimeSlots);
    }

    [Fact]
    public async Task TC_090_CreateMatch_SameTeamAAndTeamB_Blocked()
    {
        await using var db = CreateDb();
        var ctrl = CreateAdminController(db);
        await ctrl.CreateMatch(new CreateScheduleMatchVM { TeamAId = 1, TeamBId = 1, StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 0) });
        Assert.Contains("không được trùng nhau", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_091_CreateAndUpdateMatch_EndBeforeOrEqualStart_Blocked()
    {
        await using var db = CreateDb();
        var ctrl = CreateAdminController(db);
        await ctrl.CreateMatch(new CreateScheduleMatchVM { TeamAId = 1, TeamBId = 2, StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(9, 0) });
        Assert.Contains("sau giờ bắt đầu", ctrl.TempData["ErrorMsg"]?.ToString());

        await ctrl.UpdateMatchTime(new EditScheduleTimeVM { Id = 1, StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(10, 0) });
        Assert.Contains("sau giờ bắt đầu", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_092_CreateMatch_OverlappingCourtSlot_Blocked()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "T1" };
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var court = new Court { Name = "S1", Tournament = tour };
        var t1 = new Team { Name = "1", CaptainId = 1 };
        var t2 = new Team { Name = "2", CaptainId = 2 };
        var t3 = new Team { Name = "3", CaptainId = 3 };
        var t4 = new Team { Name = "4", CaptainId = 4 };
        db.AddRange(tour, grp, court, t1, t2, t3, t4,
            new TimeSlot { Tournament = tour, Court = court, Day = new DateOnly(2026, 7, 1), StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 0) });
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.CreateMatch(new CreateScheduleMatchVM
        {
            TournamentId = tour.Id, GroupId = grp.Id, CourtId = court.Id,
            TeamAId = t3.Id, TeamBId = t4.Id, Day = new DateOnly(2026, 7, 1),
            StartTime = new TimeOnly(8, 30), EndTime = new TimeOnly(9, 30)
        });
        Assert.Empty(db.Matches);
        Assert.Contains("trùng khung giờ", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_093_CreateMatch_OverlappingTeamSchedule_Blocked()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "T1" };
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var c1 = new Court { Name = "S1", Tournament = tour };
        var c2 = new Court { Name = "S2", Tournament = tour };
        var t1 = new Team { Name = "1", CaptainId = 1 };
        var t2 = new Team { Name = "2", CaptainId = 2 };
        var t3 = new Team { Name = "3", CaptainId = 3 };
        var slot = new TimeSlot { Tournament = tour, Court = c1, Day = new DateOnly(2026, 7, 1), StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 0) };
        db.AddRange(tour, grp, c1, c2, t1, t2, t3, slot, new Match { Group = grp, TeamA = t1, TeamB = t2, Slot = slot });
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.CreateMatch(new CreateScheduleMatchVM
        {
            TournamentId = tour.Id, GroupId = grp.Id, CourtId = c2.Id,
            TeamAId = t1.Id, TeamBId = t3.Id, Day = new DateOnly(2026, 7, 1),
            StartTime = new TimeOnly(8, 30), EndTime = new TimeOnly(9, 30)
        });
        Assert.Single(db.Matches);
        Assert.Contains("trùng khung giờ", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_094_CreateMatch_BackToBackSlotsOnSameCourt_Allowed()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "T1" };
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var c1 = new Court { Name = "S1", Tournament = tour };
        var t1 = new Team { Name = "1", CaptainId = 1 };
        var t2 = new Team { Name = "2", CaptainId = 2 };
        db.AddRange(tour, grp, c1, t1, t2,
            new TimeSlot { Tournament = tour, Court = c1, Day = new DateOnly(2026, 7, 1), StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 0) });
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.CreateMatch(new CreateScheduleMatchVM
        {
            TournamentId = tour.Id, GroupId = grp.Id, CourtId = c1.Id,
            TeamAId = t1.Id, TeamBId = t2.Id, Day = new DateOnly(2026, 7, 1),
            StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(10, 0)
        });
        Assert.Single(db.Matches);
    }

    [Fact]
    public async Task TC_095_FinalizedMatch_CannotUpdateTimeOrDelete()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "T1" };
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var t1 = new Team { Name = "1", CaptainId = 1 };
        var t2 = new Team { Name = "2", CaptainId = 2 };
        var m = new Match { Group = grp, TeamA = t1, TeamB = t2, Result = new MatchResult { ScoreA = 3, ScoreB = 1, Status = ResultStatus.Final } };
        db.AddRange(tour, grp, t1, t2, m);
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.UpdateMatchTime(new EditScheduleTimeVM { Id = m.Id, Day = new DateOnly(2026, 7, 1), StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 0) });
        Assert.Contains("chốt kết quả", ctrl.TempData["ErrorMsg"]?.ToString());

        await ctrl.DeleteMatch(m.Id);
        Assert.NotNull(await db.Matches.FindAsync(m.Id));
    }

    [Fact]
    public async Task TC_096_TogglePublishMatch_WithoutSlotOrReferee_ShouldBlockPublishing()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "T1" };
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var t1 = new Team { Name = "1", CaptainId = 1 };
        var t2 = new Team { Name = "2", CaptainId = 2 };
        var m = new Match { Group = grp, TeamA = t1, TeamB = t2, SlotId = null, MainRefereeId = null, Published = false };
        db.AddRange(tour, grp, t1, t2, m);
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.TogglePublishMatch(m.Id);
        // Real bug check: Admin.TogglePublishMatch does not check SlotId/MainRefereeId before setting Published=true!
        Assert.False((await db.Matches.FindAsync(m.Id))!.Published);
    }

    [Fact]
    public async Task TC_097_CreateCourt_Valid_SavesCourt()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "T1" };
        db.Tournaments.Add(tour);
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.CreateCourt(new CreateCourtVM { TournamentId = tour.Id, Name = "Sân B", Province = "Hà Nội", Address = "Mỹ Đình", Available = true });
        Assert.Single(db.Courts);
    }

    [Fact]
    public async Task TC_098_CreateCourt_DuplicateNameCaseInsensitive_Blocked()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "T1" };
        db.AddRange(tour, new Court { Tournament = tour, Name = "Sân B" });
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.CreateCourt(new CreateCourtVM { TournamentId = tour.Id, Name = "  sân b  ", Province = "HN", Address = "X" });
        Assert.Single(db.Courts);
        Assert.Contains("đã tồn tại", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_099_ToggleCourtAvailability_TogglesFlag()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "T1" };
        var court = new Court { Tournament = tour, Name = "S1", Available = true };
        db.AddRange(tour, court);
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.ToggleCourtAvailability(court.Id);
        Assert.False((await db.Courts.FindAsync(court.Id))!.Available);
    }

    [Fact]
    public async Task TC_100_DeleteCourt_BlockedWhenHasSlots_AllowedWhenEmpty()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "T1" };
        var cBusy = new Court { Tournament = tour, Name = "Busy" };
        var cFree = new Court { Tournament = tour, Name = "Free" };
        db.AddRange(tour, cBusy, cFree, new TimeSlot { Tournament = tour, Court = cBusy, Day = new DateOnly(2026, 7, 1), StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 0) });
        await db.SaveChangesAsync();

        var ctrl = CreateAdminController(db);
        await ctrl.DeleteCourt(cBusy.Id);
        Assert.NotNull(await db.Courts.FindAsync(cBusy.Id));

        await ctrl.DeleteCourt(cFree.Id);
        Assert.Null(await db.Courts.FindAsync(cFree.Id));
    }

}
