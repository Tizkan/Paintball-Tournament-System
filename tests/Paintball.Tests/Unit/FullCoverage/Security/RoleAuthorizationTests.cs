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

public class RoleAuthorizationTests
{
    [Fact]
    public void TC_031_AdminController_RestrictedToAdminRoleOnly()
    {
        var attr = typeof(AdminController).GetCustomAttribute<AuthorizeAttribute>();
        Assert.Equal("Admin", attr?.Roles);
    }

    [Fact]
    public void TC_032_OrganizerAndAdminControllers_ExcludeRefereeRole()
    {
        Assert.Equal("Admin", typeof(AdminController).GetCustomAttribute<AuthorizeAttribute>()?.Roles);
        Assert.Equal("Organizer", typeof(OrganizerController).GetCustomAttribute<AuthorizeAttribute>()?.Roles);
    }

    [Fact]
    public void TC_033_GmailOAuthController_RestrictedToAdminRoleOnly()
    {
        var attr = typeof(GmailOAuthController).GetCustomAttribute<AuthorizeAttribute>();
        Assert.Equal("Admin", attr?.Roles);
    }

    [Fact]
    public void TC_034_RoleControllers_StrictRoleSeparationFromAdmin()
    {
        Assert.Equal("Captain", typeof(CaptainController).GetCustomAttribute<AuthorizeAttribute>()?.Roles);
        Assert.Equal("Referee", typeof(RefereeController).GetCustomAttribute<AuthorizeAttribute>()?.Roles);
        Assert.Equal("Organizer", typeof(OrganizerController).GetCustomAttribute<AuthorizeAttribute>()?.Roles);
    }

    [Fact]
    public void TC_035_OrganizerAndRefereeControllers_ExcludeCaptainRole()
    {
        Assert.Equal("Organizer", typeof(OrganizerController).GetCustomAttribute<AuthorizeAttribute>()?.Roles);
        Assert.Equal("Referee", typeof(RefereeController).GetCustomAttribute<AuthorizeAttribute>()?.Roles);
    }

    [Fact]
    public void TC_036_CaptainAndRefereeControllers_ExcludeOrganizerRole()
    {
        Assert.Equal("Captain", typeof(CaptainController).GetCustomAttribute<AuthorizeAttribute>()?.Roles);
        Assert.Equal("Referee", typeof(RefereeController).GetCustomAttribute<AuthorizeAttribute>()?.Roles);
    }

    [Fact]
    public void TC_037_DisabledEndpoints_ReturnForbidResult()
    {
        using var db = CreateDb();
        var admin = CreateAdminController(db);
        var org = CreateOrganizerController(db, 2);

        Assert.IsType<ForbidResult>(admin.CreateTournament(new CreateTournamentVM()));
        Assert.IsType<ForbidResult>(org.UpdateCourt());
        Assert.IsType<ForbidResult>(org.SaveScore(1, 2, 1));
    }

    [Fact]
    public void TC_049_CriticalPostActions_HaveValidateAntiForgeryToken()
    {
        var postMethods = new[]
        {
            typeof(AdminController).GetMethod(nameof(AdminController.DeleteTournament)),
            typeof(OrganizerController).GetMethod(nameof(OrganizerController.Finish)),
            typeof(CaptainController).GetMethod(nameof(CaptainController.RegisterTournament)),
            typeof(RefereeController).GetMethod(nameof(RefereeController.EnterScore), new[] { typeof(EnterScoreVM) })
        };
        foreach (var m in postMethods)
            Assert.NotNull(m?.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
    }

    [Fact]
    public async Task TC_050_InvalidIds_HandledWithoutNullReferenceException()
    {
        await using var db = CreateDb();
        var admin = CreateAdminController(db);
        var refCtrl = CreateRefereeController(db, 10);
        var capCtrl = CreateCaptainController(db, 11);

        Assert.IsType<RedirectToActionResult>(await admin.DeleteTournament(0));
        Assert.IsType<RedirectToActionResult>(await admin.GenerateTournamentGroups(-1));
        Assert.IsType<RedirectToActionResult>(await refCtrl.EnterScore(999999));
        Assert.IsType<RedirectToActionResult>(await capCtrl.DeleteAthlete(-1));
    }

}
