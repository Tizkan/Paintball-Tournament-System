using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Paintball.Controllers;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Xunit;

namespace Paintball.Tests.Unit.Controllers;

public class HomeControllerTests
{
    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task Index_WhenDatabaseIsEmpty_ReturnsViewWithZeroCounts()
    {
        await using var db = CreateDbContext();
        var controller = new HomeController(db, NullLogger<HomeController>.Instance);

        var result = await controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var vm = Assert.IsType<HomePageVM>(viewResult.Model);
        Assert.True(vm.DatabaseAvailable);
        Assert.Equal(0, vm.TotalTournaments);
        Assert.Equal(0, vm.TotalTeams);
        Assert.Equal(0, vm.TotalAthletes);
        Assert.Equal(0, vm.TotalMatches);
        Assert.Equal(0, vm.TotalCourts);
    }

    [Fact]
    public async Task Index_WhenDataExists_PopulatesSummaryCountsAndActiveTournament()
    {
        await using var db = CreateDbContext();
        db.Tournaments.Add(new Tournament
        {
            Name = "Paintball Open 2026",
            Description = "Annual tournament",
            Status = TournamentStatus.RegistrationOpen,
            Format = "Group + Knockout",
            MaxTeams = 8,
            RegistrationStart = DateTime.UtcNow.AddDays(-5),
            RegistrationEnd = DateTime.UtcNow.AddDays(5)
        });
        db.Courts.Add(new Court { Name = "Court A", Available = true });
        await db.SaveChangesAsync();

        var controller = new HomeController(db, NullLogger<HomeController>.Instance);

        var result = await controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var vm = Assert.IsType<HomePageVM>(viewResult.Model);
        Assert.Equal(1, vm.TotalTournaments);
        Assert.Equal(1, vm.TotalCourts);
        Assert.Equal("Paintball Open 2026", vm.TournamentName);
        Assert.Single(vm.PublicTournaments);
    }
}
