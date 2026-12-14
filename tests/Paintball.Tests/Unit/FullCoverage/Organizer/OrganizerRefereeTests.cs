using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Organizer;

public class OrganizerRefereeTests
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
    public async Task TC_109_AddReferee_Valid_CreatesScopedReferee()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);

        await CreateOrganizerController(db, org.Id).AddReferee("TT Bình", "ref_binh01", "RefPass123", "b@t.com");
        var r = await db.Users.SingleAsync(u => u.LoginId == "ref_binh01");
        Assert.Equal(Role.Referee, r.Role);
        Assert.Equal(tour.Id, r.TournamentId);
    }

    [Fact]
    public async Task TC_110_AddReferee_ShortPasswordOrEmpty_Blocked()
    {
        await using var db = CreateDb();
        var (org, _) = SeedOrganizerTournament(db);
        var ctrl = CreateOrganizerController(db, org.Id);

        await ctrl.AddReferee("TT", "ref_short", "1234567", null);
        Assert.DoesNotContain(db.Users, u => u.LoginId == "ref_short");
        Assert.Contains("tối thiểu 8 ký tự", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_111_AddReferee_DuplicateLoginId_Blocked()
    {
        await using var db = CreateDb();
        var (org, _) = SeedOrganizerTournament(db);
        SeedUser(db, "ref_dup", "Pass@1234", Role.Referee);
        var ctrl = CreateOrganizerController(db, org.Id);

        await ctrl.AddReferee("TT Dup", "ref_dup", "ValidPass123", null);
        Assert.Contains("đã tồn tại", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_112_DeleteReferee_Unassigned_Succeeds()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var refU = SeedUser(db, "ref_free", "Pass@1234", Role.Referee, tournamentId: tour.Id);

        await CreateOrganizerController(db, org.Id).DeleteReferee(refU.Id);
        Assert.Null(await db.Users.FindAsync(refU.Id));
    }

    [Fact]
    public async Task TC_113_DeleteReferee_AssignedToMatch_Blocked()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var refU = SeedUser(db, "ref_busy", "Pass@1234", Role.Referee, tournamentId: tour.Id);
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var t1 = new Team { Name = "1", CaptainId = 1 };
        var t2 = new Team { Name = "2", CaptainId = 2 };
        db.AddRange(grp, t1, t2, new Match { Group = grp, TeamA = t1, TeamB = t2, MainRefereeId = refU.Id });
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org.Id);
        await ctrl.DeleteReferee(refU.Id);
        Assert.NotNull(await db.Users.FindAsync(refU.Id));
        Assert.Contains("đang được phân công", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_114_AssignReferee_ActiveAllowed_LockedBlocked()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var refOk = SeedUser(db, "ref_ok", "Pass@123", Role.Referee, tournamentId: tour.Id);
        var refLock = SeedUser(db, "ref_lk", "Pass@123", Role.Referee, status: AccountStatus.Locked, tournamentId: tour.Id);
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var m = new Match { Group = grp, TeamA = new Team { Name = "A", CaptainId = 1 }, TeamB = new Team { Name = "B", CaptainId = 2 } };
        db.AddRange(grp, m);
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org.Id);
        await ctrl.AssignReferee(m.Id, refOk.Id);
        Assert.Equal(refOk.Id, (await db.Matches.FindAsync(m.Id))!.MainRefereeId);

        await ctrl.AssignReferee(m.Id, refLock.Id);
        Assert.Equal(refOk.Id, (await db.Matches.FindAsync(m.Id))!.MainRefereeId);
    }

    [Fact]
    public async Task TC_115_AssignReferee_UnassignPublishedMatch_UnpublishesMatch()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var refOk = SeedUser(db, "ref_ok", "Pass@123", Role.Referee, tournamentId: tour.Id);
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var m = new Match { Group = grp, TeamA = new Team { Name = "A", CaptainId = 1 }, TeamB = new Team { Name = "B", CaptainId = 2 }, MainRefereeId = refOk.Id, Published = true };
        db.AddRange(grp, m);
        await db.SaveChangesAsync();

        await CreateOrganizerController(db, org.Id).AssignReferee(m.Id, null);
        var updated = await db.Matches.FindAsync(m.Id);
        Assert.Null(updated!.MainRefereeId);
        Assert.False(updated.Published);
    }

}
