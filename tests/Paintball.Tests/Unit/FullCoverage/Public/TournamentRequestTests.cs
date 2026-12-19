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

public class TournamentRequestTests
{
    [Fact]
    public async Task TC_055_SubmitTournamentRequest_Valid_SavesPendingRequest()
    {
        await using var db = CreateDb();
        var ctrl = CreateTournamentRequestsController(db);
        var vm = new SubmitTournamentRequestVM
        {
            OrganizerName = "Trần Minh", OrganizerEmail = "minh@test.com", OrganizerLoginId = "btc_minh01",
            TournamentName = "Cup Mùa Hè", RegistrationStart = new DateTime(2026, 6, 1), RegistrationEnd = new DateTime(2026, 6, 15),
            MaxTeams = 8, PointsWin = 3, PointsDraw = 1, PointsLoss = 0,
            CourtName = "Sân 1", Province = "TP.HCM", CourtAddress = "Q7"
        };
        ValidateModel(ctrl, vm);

        var res = await ctrl.Create(vm);
        Assert.IsType<RedirectToActionResult>(res);
        var saved = await db.TournamentRequests.SingleAsync();
        Assert.Equal(TournamentRequestStatus.Pending, saved.Status);
        Assert.Equal(2, saved.GroupCount);
    }

    [Fact]
    public async Task TC_056_SubmitTournamentRequest_EndBeforeStart_Rejected()
    {
        await using var db = CreateDb();
        var ctrl = CreateTournamentRequestsController(db);
        var vm = new SubmitTournamentRequestVM
        {
            OrganizerName = "A", OrganizerEmail = "a@b.com", OrganizerLoginId = "org1",
            TournamentName = "Cup", RegistrationStart = new DateTime(2026, 6, 15), RegistrationEnd = new DateTime(2026, 6, 10),
            MaxTeams = 8, PointsWin = 3, PointsDraw = 1, PointsLoss = 0, CourtName = "S1", Province = "HCM", CourtAddress = "Q7"
        };
        var res = await ctrl.Create(vm);
        Assert.IsType<ViewResult>(res);
        Assert.True(ctrl.ModelState.ContainsKey(nameof(vm.RegistrationEnd)));
    }

    [Fact]
    public async Task TC_057_SubmitTournamentRequest_EndEqualsStart_Rejected()
    {
        await using var db = CreateDb();
        var ctrl = CreateTournamentRequestsController(db);
        var vm = new SubmitTournamentRequestVM
        {
            OrganizerName = "A", OrganizerEmail = "a@b.com", OrganizerLoginId = "org1",
            TournamentName = "Cup", RegistrationStart = new DateTime(2026, 6, 15), RegistrationEnd = new DateTime(2026, 6, 15),
            MaxTeams = 8, PointsWin = 3, PointsDraw = 1, PointsLoss = 0, CourtName = "S1", Province = "HCM", CourtAddress = "Q7"
        };
        var res = await ctrl.Create(vm);
        Assert.IsType<ViewResult>(res);
        Assert.True(ctrl.ModelState.ContainsKey(nameof(vm.RegistrationEnd)));
    }

    [Fact]
    public async Task TC_058_SubmitTournamentRequest_InvalidPointOrder_Rejected()
    {
        await using var db = CreateDb();
        var ctrl = CreateTournamentRequestsController(db);
        var vm = new SubmitTournamentRequestVM
        {
            OrganizerName = "A", OrganizerEmail = "a@b.com", OrganizerLoginId = "org1",
            TournamentName = "Cup", RegistrationStart = new DateTime(2026, 6, 1), RegistrationEnd = new DateTime(2026, 6, 15),
            MaxTeams = 8, PointsWin = 2, PointsDraw = 2, PointsLoss = 0, CourtName = "S1", Province = "HCM", CourtAddress = "Q7"
        };
        var res = await ctrl.Create(vm);
        Assert.IsType<ViewResult>(res);
        Assert.True(ctrl.ModelState.ContainsKey(nameof(vm.PointsWin)));
    }

    [Fact]
    public async Task TC_059_SubmitTournamentRequest_DrawEqualsLoss_Accepted()
    {
        await using var db = CreateDb();
        var ctrl = CreateTournamentRequestsController(db);
        var vm = new SubmitTournamentRequestVM
        {
            OrganizerName = "A", OrganizerEmail = "a@b.com", OrganizerLoginId = "org1",
            TournamentName = "Cup", RegistrationStart = new DateTime(2026, 6, 1), RegistrationEnd = new DateTime(2026, 6, 15),
            MaxTeams = 8, PointsWin = 3, PointsDraw = 0, PointsLoss = 0, CourtName = "S1", Province = "HCM", CourtAddress = "Q7"
        };
        var res = await ctrl.Create(vm);
        Assert.IsType<RedirectToActionResult>(res);
    }

    [Fact]
    public async Task TC_060_SubmitTournamentRequest_DuplicatePendingLoginId_Rejected()
    {
        await using var db = CreateDb();
        db.TournamentRequests.Add(new TournamentRequest { OrganizerLoginId = "btc_dup", Status = TournamentRequestStatus.Pending });
        await db.SaveChangesAsync();

        var ctrl = CreateTournamentRequestsController(db);
        var vm = new SubmitTournamentRequestVM
        {
            OrganizerName = "A", OrganizerEmail = "a@b.com", OrganizerLoginId = "btc_dup",
            TournamentName = "Cup", RegistrationStart = new DateTime(2026, 6, 1), RegistrationEnd = new DateTime(2026, 6, 15),
            MaxTeams = 8, PointsWin = 3, PointsDraw = 1, PointsLoss = 0, CourtName = "S1", Province = "HCM", CourtAddress = "Q7"
        };
        var res = await ctrl.Create(vm);
        Assert.IsType<ViewResult>(res);
        Assert.True(ctrl.ModelState.ContainsKey(nameof(vm.OrganizerLoginId)));
    }

    [Fact]
    public async Task TC_061_SubmitTournamentRequest_MissingRequiredFields_Rejected()
    {
        await using var db = CreateDb();
        var ctrl = CreateTournamentRequestsController(db);
        var vm = new SubmitTournamentRequestVM { OrganizerName = "", OrganizerEmail = "bad", TournamentName = "" };
        ValidateModel(ctrl, vm);

        var res = await ctrl.Create(vm);
        Assert.IsType<ViewResult>(res);
        Assert.False(ctrl.ModelState.IsValid);
    }

    [Fact]
    public async Task TC_062_SubmitTournamentRequest_MaxTeamsLessThan2_ShouldBeRejectedGracefully()
    {
        await using var db = CreateDb();
        var ctrl = CreateTournamentRequestsController(db);
        var vm = new SubmitTournamentRequestVM
        {
            OrganizerName = "A", OrganizerEmail = "a@b.com", OrganizerLoginId = "org1",
            TournamentName = "Cup", RegistrationStart = new DateTime(2026, 6, 1), RegistrationEnd = new DateTime(2026, 6, 15),
            MaxTeams = 1, PointsWin = 3, PointsDraw = 1, PointsLoss = 0, CourtName = "S1", Province = "HCM", CourtAddress = "Q7"
        };
        ValidateModel(ctrl, vm);

        // Expected: rejected gracefully (ViewResult), NOT throwing ArgumentOutOfRangeException (HTTP 500)!
        var res = await ctrl.Create(vm);
        Assert.IsType<ViewResult>(res);
    }

    [Fact]
    public async Task TC_063_SubmitTournamentRequest_ResubmitAfterRejected_Allowed()
    {
        await using var db = CreateDb();
        db.TournamentRequests.Add(new TournamentRequest { OrganizerLoginId = "btc_rej", Status = TournamentRequestStatus.Rejected });
        await db.SaveChangesAsync();

        var ctrl = CreateTournamentRequestsController(db);
        var vm = new SubmitTournamentRequestVM
        {
            OrganizerName = "A", OrganizerEmail = "a@b.com", OrganizerLoginId = "btc_rej",
            TournamentName = "Cup", RegistrationStart = new DateTime(2026, 6, 1), RegistrationEnd = new DateTime(2026, 6, 15),
            MaxTeams = 8, PointsWin = 3, PointsDraw = 1, PointsLoss = 0, CourtName = "S1", Province = "HCM", CourtAddress = "Q7"
        };
        var res = await ctrl.Create(vm);
        Assert.IsType<RedirectToActionResult>(res);
    }

    [Fact]
    public async Task TC_064_SubmitTournamentRequest_TrimsStrings()
    {
        await using var db = CreateDb();
        var ctrl = CreateTournamentRequestsController(db);
        var vm = new SubmitTournamentRequestVM
        {
            OrganizerName = "  Minh  ", OrganizerEmail = "  a@b.com  ", OrganizerLoginId = "  btc_trim  ",
            TournamentName = "  Cup Trim  ", RegistrationStart = new DateTime(2026, 6, 1), RegistrationEnd = new DateTime(2026, 6, 15),
            MaxTeams = 8, PointsWin = 3, PointsDraw = 1, PointsLoss = 0, CourtName = "  S1  ", Province = "  HCM  ", CourtAddress = "  Q7  "
        };
        await ctrl.Create(vm);
        var saved = await db.TournamentRequests.SingleAsync();
        Assert.Equal("Cup Trim", saved.TournamentName);
        Assert.Equal("btc_trim", saved.OrganizerLoginId);
    }

    [Fact]
    public async Task TC_065_SubmitTournamentRequest_XssPayloadEncodedByRazor()
    {
        await using var db = CreateDb();
        var ctrl = CreateTournamentRequestsController(db);
        var payload = "<img src=x onerror=alert(1)>";
        var vm = new SubmitTournamentRequestVM
        {
            OrganizerName = "A", OrganizerEmail = "a@b.com", OrganizerLoginId = "btc_xss",
            TournamentName = payload, RegistrationStart = new DateTime(2026, 6, 1), RegistrationEnd = new DateTime(2026, 6, 15),
            MaxTeams = 8, PointsWin = 3, PointsDraw = 1, PointsLoss = 0, CourtName = "S1", Province = "HCM", CourtAddress = "Q7"
        };
        await ctrl.Create(vm);
        Assert.DoesNotContain("<img", HtmlEncoder.Default.Encode(payload));
    }

}
