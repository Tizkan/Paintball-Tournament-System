using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Referee;

public class RefereeScoreTests
{

    private static (UserAccount refU, Match match) SeedRefereeMatch(Paintball.Web.Data.AppDbContext db, ResultStatus? status = null, int scoreA = 0, int scoreB = 0)
    {
        var refU = SeedUser(db, "ref_" + Guid.NewGuid().ToString("N")[..6], "Pass@123", Role.Referee);
        var capA = SeedUser(db, "capA_" + Guid.NewGuid().ToString("N")[..6], "Pass@123", Role.Captain);
        var capB = SeedUser(db, "capB_" + Guid.NewGuid().ToString("N")[..6], "Pass@123", Role.Captain);
        var tour = new Tournament { Name = "Cup" };
        var grp = new TournamentGroup { Name = "Bảng A", Tournament = tour };
        var tA = new Team { Name = "Alpha", CaptainId = capA.Id };
        var tB = new Team { Name = "Beta", CaptainId = capB.Id };
        var match = new Match { Group = grp, TeamA = tA, TeamB = tB, MainRefereeId = refU.Id };
        if (status.HasValue)
            match.Result = new MatchResult { ScoreA = scoreA, ScoreB = scoreB, Status = status.Value };
        db.AddRange(tour, grp, tA, tB, match);
        db.SaveChanges();
        return (refU, match);
    }

    [Fact]
    public async Task TC_139_MyMatches_ReturnsOnlyAssignedMatchesWithCorrectStatusLabels()
    {
        await using var db = CreateDb();
        var (refU, _) = SeedRefereeMatch(db, null);
        var (_, _) = SeedRefereeMatch(db, ResultStatus.Final, 3, 1); // different referee

        var view = Assert.IsType<ViewResult>(await CreateRefereeController(db, refU.Id).MyMatches());
        var list = Assert.IsAssignableFrom<List<RefereeMatchVM>>(view.Model);
        Assert.Single(list);
        Assert.Equal("Chưa nhập điểm", list[0].ResultStatus);
    }

    [Fact]
    public async Task TC_140_EnterScoreGet_NonExistentMatch_RedirectsWithError()
    {
        await using var db = CreateDb();
        var ctrl = CreateRefereeController(db, 10);
        var res = await ctrl.EnterScore(999999);
        Assert.IsType<RedirectToActionResult>(res);
        Assert.Contains("Không tìm thấy trận", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_141_EnterScorePost_SaveDraft_SetsDraftStatus()
    {
        await using var db = CreateDb();
        var (refU, m) = SeedRefereeMatch(db);
        var ctrl = CreateRefereeController(db, refU.Id);

        await ctrl.EnterScore(new EnterScoreVM { MatchId = m.Id, ScoreA = 3, ScoreB = 1, SubmitForApproval = false });
        var res = await db.MatchResults.SingleAsync(r => r.MatchId == m.Id);
        Assert.Equal(ResultStatus.Draft, res.Status);
        Assert.Equal(3, res.ScoreA);
    }

    [Fact]
    public async Task TC_142_EnterScorePost_SubmitForApproval_SetsPendingApproval()
    {
        await using var db = CreateDb();
        var (refU, m) = SeedRefereeMatch(db, ResultStatus.Draft, 3, 1);
        var ctrl = CreateRefereeController(db, refU.Id);

        await ctrl.EnterScore(new EnterScoreVM { MatchId = m.Id, ScoreA = 4, ScoreB = 2, SubmitForApproval = true });
        var res = await db.MatchResults.SingleAsync(r => r.MatchId == m.Id);
        Assert.Equal(ResultStatus.PendingApproval, res.Status);
        Assert.Equal(4, res.ScoreA);
    }

    [Fact]
    public async Task TC_143_EnterScorePost_WhenPendingApproval_Blocked()
    {
        await using var db = CreateDb();
        var (refU, m) = SeedRefereeMatch(db, ResultStatus.PendingApproval, 4, 2);
        var ctrl = CreateRefereeController(db, refU.Id);

        await ctrl.EnterScore(new EnterScoreVM { MatchId = m.Id, ScoreA = 5, ScoreB = 0, SubmitForApproval = true });
        Assert.Contains("đang chờ BTC giải duyệt", ctrl.TempData["ErrorMsg"]?.ToString());
        Assert.Equal(4, (await db.MatchResults.SingleAsync(r => r.MatchId == m.Id)).ScoreA);
    }

    [Fact]
    public async Task TC_144_EnterScorePost_WhenFinal_Blocked()
    {
        await using var db = CreateDb();
        var (refU, m) = SeedRefereeMatch(db, ResultStatus.Final, 4, 2);
        var ctrl = CreateRefereeController(db, refU.Id);

        await ctrl.EnterScore(new EnterScoreVM { MatchId = m.Id, ScoreA = 0, ScoreB = 0, SubmitForApproval = true });
        Assert.Contains("Biên bản đã khóa", ctrl.TempData["ErrorMsg"]?.ToString());
        Assert.Equal(4, (await db.MatchResults.SingleAsync(r => r.MatchId == m.Id)).ScoreA);
    }

    [Fact]
    public async Task TC_145_EnterScorePost_NegativeScore_FailsValidation()
    {
        await using var db = CreateDb();
        var (refU, m) = SeedRefereeMatch(db);
        var ctrl = CreateRefereeController(db, refU.Id);
        var vm = new EnterScoreVM { MatchId = m.Id, ScoreA = -1, ScoreB = 2 };
        ValidateModel(ctrl, vm);

        var res = await ctrl.EnterScore(vm);
        Assert.IsType<ViewResult>(res);
        Assert.Empty(db.MatchResults);
    }

    [Fact]
    public async Task TC_146_EnterScorePost_DrawScore_Accepted()
    {
        await using var db = CreateDb();
        var (refU, m) = SeedRefereeMatch(db);
        await CreateRefereeController(db, refU.Id).EnterScore(new EnterScoreVM { MatchId = m.Id, ScoreA = 2, ScoreB = 2, SubmitForApproval = true });
        var saved = await db.MatchResults.SingleAsync(r => r.MatchId == m.Id);
        Assert.Equal(2, saved.ScoreA);
        Assert.Equal(2, saved.ScoreB);
    }

    [Fact]
    public async Task TC_147_EnterScorePost_AfterReturnedToDraft_CanResubmit()
    {
        await using var db = CreateDb();
        var (refU, m) = SeedRefereeMatch(db, ResultStatus.Draft, 5, 0);
        await CreateRefereeController(db, refU.Id).EnterScore(new EnterScoreVM { MatchId = m.Id, ScoreA = 3, ScoreB = 2, SubmitForApproval = true });
        var saved = await db.MatchResults.SingleAsync(r => r.MatchId == m.Id);
        Assert.Equal(ResultStatus.PendingApproval, saved.Status);
        Assert.Equal(3, saved.ScoreA);
    }

}
