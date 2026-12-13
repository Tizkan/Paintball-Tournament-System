using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Paintball.Web.Services;
using Xunit;
using static Paintball.Tests.Unit.FullCoverage.Shared.TestHarness;

namespace Paintball.Tests.Unit.FullCoverage.Integrations;

public class TournamentPlannerTests
{
    [Fact]
    public void TC_153_TournamentPlanner_LessThan2Teams_ThrowsArgumentOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TournamentPlanner.Create(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => TournamentPlanner.Create(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => TournamentPlanner.Create(-5));
    }

    [Fact]
    public void TC_154_TournamentPlanner_PowerOfTwoTeams_CorrectGroupsAndMatches()
    {
        var p4 = TournamentPlanner.Create(4);
        Assert.Equal(1, p4.GroupCount);
        Assert.Equal(6, p4.GroupMatches);

        var p8 = TournamentPlanner.Create(8);
        Assert.Equal(2, p8.GroupCount);
        Assert.Equal(12, p8.GroupMatches);

        var p16 = TournamentPlanner.Create(16);
        Assert.Equal(4, p16.GroupCount);
        Assert.Equal(24, p16.GroupMatches);
    }

    [Fact]
    public void TC_155_TournamentPlanner_OddTeamCounts_BalancedGroups()
    {
        foreach (var n in new[] { 2, 3, 5, 7, 10, 15 })
        {
            var plan = TournamentPlanner.Create(n);
            Assert.Equal(n, plan.TeamsPerGroup.Sum());
            Assert.True(plan.TeamsPerGroup.Max() - plan.TeamsPerGroup.Min() <= 1);
            Assert.Equal(plan.TeamsPerGroup.Sum(k => k * (k - 1) / 2), plan.GroupMatches);
        }
    }

    [Fact]
    public void TC_156_TournamentPlanner_TotalMatchesAndMinimumMatchesPerTeam()
    {
        var p8 = TournamentPlanner.Create(8);
        Assert.Equal(p8.GroupMatches + p8.KnockoutMatches, p8.TotalMatches);
        Assert.Equal(p8.TeamsPerGroup.Min() - 1, p8.MinimumMatchesPerTeam);

        var p3 = TournamentPlanner.Create(3);
        Assert.Equal(p3.GroupMatches + p3.KnockoutMatches, p3.TotalMatches);
        Assert.Equal(2, p3.MinimumMatchesPerTeam);
    }

}
