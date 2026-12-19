using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Admin;

public class AdminTournamentRequestTests
{

    private static TournamentRequest SeedRequest(Paintball.Web.Data.AppDbContext db, string loginId = "btc_01", TournamentRequestStatus status = TournamentRequestStatus.Pending)
    {
        var req = new TournamentRequest
        {
            OrganizerName = "BTC Test", OrganizerEmail = "btc@test.com", OrganizerLoginId = loginId,
            TournamentName = "Giải Test", RegistrationStart = new DateTime(2026, 6, 1), RegistrationEnd = new DateTime(2026, 6, 15),
            MaxTeams = 8, GroupCount = 2, PointsWin = 3, PointsDraw = 1, PointsLoss = 0,
            CourtName = "Sân 1", Province = "HCM", CourtAddress = "Q7", Status = status
        };
        db.TournamentRequests.Add(req);
        db.SaveChanges();
        return req;
    }

    [Fact]
    public async Task TC_066_ApproveTournamentRequest_WithoutGmail_Blocked()
    {
        await using var db = CreateDb();
        var req = SeedRequest(db);
        var ctrl = CreateAdminController(db);

        await ctrl.ApproveTournamentRequest(req.Id);
        Assert.Contains("kết nối Gmail", ctrl.TempData["ErrorMsg"]?.ToString());
        Assert.Equal(TournamentRequestStatus.Pending, (await db.TournamentRequests.FindAsync(req.Id))!.Status);
    }

    [Fact]
    public async Task TC_067_ApproveTournamentRequest_WithGmail_CreatesTournamentAndAccounts()
    {
        await using var db = CreateDb();
        db.GmailIntegrations.Add(new GmailIntegration { Id = 1, SenderEmail = "admin@gmail.com", ProtectedRefreshToken = "tok" });
        await db.SaveChangesAsync();
        var req = SeedRequest(db, "btc_ok");
        var email = new StubEmailSender();
        var ctrl = CreateAdminController(db, email: email);

        await ctrl.ApproveTournamentRequest(req.Id);
        Assert.Equal(1, email.SentCount);
        Assert.Equal(TournamentRequestStatus.Approved, (await db.TournamentRequests.FindAsync(req.Id))!.Status);
        Assert.Single(db.Tournaments);
        Assert.Equal(2, db.Users.Count(u => u.Role == Role.Organizer || u.Role == Role.Referee));
    }

    [Fact]
    public async Task TC_068_ApproveTournamentRequest_DuplicateOrganizerLoginId_Blocked()
    {
        await using var db = CreateDb();
        db.GmailIntegrations.Add(new GmailIntegration { Id = 1, SenderEmail = "admin@gmail.com", ProtectedRefreshToken = "tok" });
        SeedUser(db, "btc_dup", "Pass@123", Role.Captain);
        var req = SeedRequest(db, "btc_dup");
        var ctrl = CreateAdminController(db);

        await ctrl.ApproveTournamentRequest(req.Id);
        Assert.Contains("đã được sử dụng", ctrl.TempData["ErrorMsg"]?.ToString());
        Assert.Empty(db.Tournaments);
    }

    [Fact]
    public async Task TC_069_ApproveTournamentRequest_EmailFailure_ReturnsErrorMessage()
    {
        await using var db = CreateDb();
        db.GmailIntegrations.Add(new GmailIntegration { Id = 1, SenderEmail = "admin@gmail.com", ProtectedRefreshToken = "tok" });
        await db.SaveChangesAsync();
        var req = SeedRequest(db, "btc_failmail");
        var email = new StubEmailSender { ShouldThrow = true };
        var ctrl = CreateAdminController(db, email: email, envName: "Production");

        await ctrl.ApproveTournamentRequest(req.Id);
        Assert.Contains("Không gửi được email", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_070_ApproveTournamentRequest_AlreadyApprovedOrRejected_ReturnsNotFound()
    {
        await using var db = CreateDb();
        db.GmailIntegrations.Add(new GmailIntegration { Id = 1, SenderEmail = "admin@gmail.com", ProtectedRefreshToken = "tok" });
        await db.SaveChangesAsync();
        var req1 = SeedRequest(db, "btc_a", TournamentRequestStatus.Approved);
        var req2 = SeedRequest(db, "btc_r", TournamentRequestStatus.Rejected);
        var ctrl = CreateAdminController(db);

        Assert.IsType<NotFoundResult>(await ctrl.ApproveTournamentRequest(req1.Id));
        Assert.IsType<NotFoundResult>(await ctrl.ApproveTournamentRequest(req2.Id));
    }

    [Fact]
    public async Task TC_071_RejectTournamentRequest_Pending_SetsRejected()
    {
        await using var db = CreateDb();
        var req = SeedRequest(db, "btc_rej");
        var ctrl = CreateAdminController(db);

        await ctrl.RejectTournamentRequest(req.Id);
        Assert.Equal(TournamentRequestStatus.Rejected, (await db.TournamentRequests.FindAsync(req.Id))!.Status);
    }

    [Fact]
    public async Task TC_072_RejectTournamentRequest_ApprovedOrMissing_DoesNotOverwrite()
    {
        await using var db = CreateDb();
        var req = SeedRequest(db, "btc_app", TournamentRequestStatus.Approved);
        var ctrl = CreateAdminController(db);

        await ctrl.RejectTournamentRequest(req.Id);
        await ctrl.RejectTournamentRequest(999999);
        Assert.Equal(TournamentRequestStatus.Approved, (await db.TournamentRequests.FindAsync(req.Id))!.Status);
    }

}
