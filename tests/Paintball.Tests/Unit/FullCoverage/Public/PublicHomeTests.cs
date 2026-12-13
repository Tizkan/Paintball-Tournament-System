using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Controllers;
using Paintball.Web.Controllers;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Public;

public class PublicHomeTests
{
    [Fact]
    public async Task TC_051_HomePages_ReturnViewResults()
    {
        await using var db = CreateDb();
        var ctrl = CreateHomeController(db);
        Assert.IsType<ViewResult>(await ctrl.Index());
        Assert.IsType<ViewResult>(ctrl.Privacy());
        Assert.IsType<ViewResult>(ctrl.Safety());
    }

    [Fact]
    public void TC_052_PublicRedirects_ReturnExpectedAnchors()
    {
        Assert.Equal("/#tournaments", Assert.IsType<RedirectResult>(new PublicController().Index()).Url);
        Assert.Equal("/#standings", Assert.IsType<RedirectResult>(new PublicController().Standings()).Url);
        Assert.Equal("/#schedule", Assert.IsType<RedirectResult>(new SchedulesController().Index()).Url);
        Assert.Equal("/#teams", Assert.IsType<RedirectResult>(new TeamsController().Index()).Url);
    }

    [Fact]
    public async Task TC_053_HomeIndex_OnlyShowsPublishedMatches()
    {
        await using var db = CreateDb();
        var cap1 = SeedUser(db, "c53_1", "Pass@123", Role.Captain);
        var cap2 = SeedUser(db, "c53_2", "Pass@123", Role.Captain);
        var tour = new Tournament { Name = "T1", Status = TournamentStatus.RegistrationOpen };
        var grp = new TournamentGroup { Name = "Bảng A", Tournament = tour };
        var tA = new Team { Name = "Alpha", CaptainId = cap1.Id };
        var tB = new Team { Name = "Beta", CaptainId = cap2.Id };
        var court = new Court { Name = "Sân 1", Tournament = tour };
        var slot1 = new TimeSlot { Tournament = tour, Court = court, Day = new DateOnly(2026, 7, 1), StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 0) };
        var slot2 = new TimeSlot { Tournament = tour, Court = court, Day = new DateOnly(2026, 7, 1), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(10, 0) };
        db.AddRange(tour, grp, tA, tB, court, slot1, slot2,
            new Match { Group = grp, TeamA = tA, TeamB = tB, Slot = slot1, Published = false },
            new Match { Group = grp, TeamA = tB, TeamB = tA, Slot = slot2, Published = true });
        await db.SaveChangesAsync();

        var ctrl = CreateHomeController(db);
        var view = Assert.IsType<ViewResult>(await ctrl.Index());
        var vm = Assert.IsType<HomePageVM>(view.Model);
        Assert.Single(vm.PublicSchedules);
    }

    [Fact]
    public async Task TC_054_HomeIndex_DraftOrPendingResultsNotCountedInStandings()
    {
        await using var db = CreateDb();
        var tour = new Tournament { Name = "T1", Status = TournamentStatus.GroupsDrawn, Rule = new ScoringRule { PointsWin = 3, PointsDraw = 1, PointsLoss = 0 } };
        var grp = new TournamentGroup { Name = "Bảng A", Tournament = tour };
        var tA = new Team { Name = "Alpha", CaptainId = 1 };
        var tB = new Team { Name = "Beta", CaptainId = 2 };
        db.AddRange(tour, grp, tA, tB,
            new RankingEntry { Group = grp, Team = tA },
            new RankingEntry { Group = grp, Team = tB },
            new Match { Group = grp, TeamA = tA, TeamB = tB, Published = true, Result = new MatchResult { ScoreA = 5, ScoreB = 0, Status = ResultStatus.PendingApproval } });
        await db.SaveChangesAsync();

        var ctrl = CreateHomeController(db);
        var view = Assert.IsType<ViewResult>(await ctrl.Index());
        var vm = Assert.IsType<HomePageVM>(view.Model);
        Assert.All(vm.PublicStandings.SelectMany(g => g.Rows), s => Assert.Equal(0, s.Points));
    }

}
