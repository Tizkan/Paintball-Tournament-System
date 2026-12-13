using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Organizer;

public class OrganizerTeamRegistrationTests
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
    public async Task TC_101_DecideRegistration_Approve_AssignsGroupAndGeneratesMatches()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db, maxTeams: 4, groupCount: 1);
        var t1 = new Team { Name = "T1", CaptainId = 10 };
        var t2 = new Team { Name = "T2", CaptainId = 11 };
        var r1 = new Registration { Tournament = tour, Team = t1, Status = RegistrationStatus.Pending };
        var r2 = new Registration { Tournament = tour, Team = t2, Status = RegistrationStatus.Pending };
        db.AddRange(t1, t2, r1, r2);
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org.Id);
        await ctrl.DecideRegistration(r1.Id, true);
        await ctrl.DecideRegistration(r2.Id, true);
        Assert.Equal(2, db.Rankings.Count());
        Assert.Single(db.Matches);
    }

    [Fact]
    public async Task TC_102_DecideRegistration_Reject_SetsRejectedWithoutRanking()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var t1 = new Team { Name = "T1", CaptainId = 10 };
        var r1 = new Registration { Tournament = tour, Team = t1, Status = RegistrationStatus.Pending };
        db.AddRange(t1, r1);
        await db.SaveChangesAsync();

        await CreateOrganizerController(db, org.Id).DecideRegistration(r1.Id, false);
        Assert.Equal(RegistrationStatus.Rejected, (await db.Registrations.FindAsync(r1.Id))!.Status);
        Assert.Empty(db.Rankings);
    }

    [Fact]
    public async Task TC_103_DecideRegistration_ApproveTwice_IsIdempotent()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var t1 = new Team { Name = "T1", CaptainId = 10 };
        var r1 = new Registration { Tournament = tour, Team = t1, Status = RegistrationStatus.Pending };
        db.AddRange(t1, r1);
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org.Id);
        await ctrl.DecideRegistration(r1.Id, true);
        await ctrl.DecideRegistration(r1.Id, true);
        Assert.Single(db.Rankings);
    }

    [Fact]
    public async Task TC_104_DecideRegistration_AtMaxTeams_Blocked()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db, maxTeams: 2);
        var t1 = new Team { Name = "T1", CaptainId = 10 };
        var t2 = new Team { Name = "T2", CaptainId = 11 };
        var t3 = new Team { Name = "T3", CaptainId = 12 };
        var r3 = new Registration { Tournament = tour, Team = t3, Status = RegistrationStatus.Pending };
        db.AddRange(t1, t2, t3,
            new Registration { Tournament = tour, Team = t1, Status = RegistrationStatus.Approved },
            new Registration { Tournament = tour, Team = t2, Status = RegistrationStatus.Approved },
            r3);
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org.Id);
        await ctrl.DecideRegistration(r3.Id, true);
        Assert.Equal(RegistrationStatus.Pending, (await db.Registrations.FindAsync(r3.Id))!.Status);
        Assert.Contains("đã đủ", ctrl.TempData["ErrorMsg"]?.ToString());
    }

    [Fact]
    public async Task TC_105_UpdateTeam_ValidAndInvalidLength()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var team = new Team { Name = "Old", CaptainId = 10 };
        var reg = new Registration { Tournament = tour, Team = team };
        db.AddRange(team, reg);
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org.Id);
        await ctrl.UpdateTeam(reg.Id, "Rồng Đỏ", "0909111222");
        Assert.Equal("Rồng Đỏ", (await db.Teams.FindAsync(team.Id))!.Name);

        await ctrl.UpdateTeam(reg.Id, new string('A', 101), null);
        Assert.Equal("Rồng Đỏ", (await db.Teams.FindAsync(team.Id))!.Name);
        Assert.NotNull(ctrl.TempData["ErrorMsg"]);
    }

    [Fact]
    public async Task TC_106_AthleteCrud_AddUpdateDelete()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var team = new Team { Name = "T1", CaptainId = 10 };
        var reg = new Registration { Tournament = tour, Team = team };
        db.AddRange(team, reg);
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org.Id);
        await ctrl.AddAthlete(reg.Id, "Lê Văn Hùng", "0912345678");
        var ath = await db.Athletes.SingleAsync();
        await ctrl.UpdateAthlete(ath.Id, "Lê Hùng Updated", "0999");
        Assert.Equal("Lê Hùng Updated", (await db.Athletes.FindAsync(ath.Id))!.FullName);
        await ctrl.DeleteAthlete(ath.Id);
        Assert.Empty(db.Athletes);
    }

    [Fact]
    public async Task TC_107_DeleteTeam_WithoutMatches_RemovesRegistration()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var team = new Team { Name = "T1", CaptainId = 10 };
        var reg = new Registration { Tournament = tour, Team = team, Status = RegistrationStatus.Pending };
        db.AddRange(team, reg);
        await db.SaveChangesAsync();

        await CreateOrganizerController(db, org.Id).DeleteTeam(reg.Id);
        Assert.Empty(db.Registrations);
    }

    [Fact]
    public async Task TC_108_DeleteTeam_WithMatches_Blocked()
    {
        await using var db = CreateDb();
        var (org, tour) = SeedOrganizerTournament(db);
        var grp = new TournamentGroup { Name = "A", Tournament = tour };
        var t1 = new Team { Name = "T1", CaptainId = 10 };
        var t2 = new Team { Name = "T2", CaptainId = 11 };
        var reg = new Registration { Tournament = tour, Team = t1, Status = RegistrationStatus.Approved };
        db.AddRange(grp, t1, t2, reg, new Match { Group = grp, TeamA = t1, TeamB = t2 });
        await db.SaveChangesAsync();

        var ctrl = CreateOrganizerController(db, org.Id);
        await ctrl.DeleteTeam(reg.Id);
        Assert.NotNull(await db.Registrations.FindAsync(reg.Id));
        Assert.Contains("đã có trận đấu", ctrl.TempData["ErrorMsg"]?.ToString());
    }

}
