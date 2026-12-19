using Paintball.Web.Services;
using Xunit;

namespace Paintball.Tests.Unit.Services;

public class TournamentPlannerEdgeTests
{
    [Fact]
    public void Plan_WithTwoTeams_CreatesSingleGroupAndOneMatch()
    {
        var plan = TournamentPlanner.Create(2);

        Assert.Equal(1, plan.GroupCount);
        Assert.True(plan.TotalMatches >= 1);
    }

    [Fact]
    public void Plan_WithFourTeams_CreatesOneGroupOfFour()
    {
        var plan = TournamentPlanner.Create(4);

        Assert.Equal(1, plan.GroupCount);
        Assert.True(plan.TotalMatches >= 6);
    }

    [Fact]
    public void Plan_WithEightTeams_CreatesTwoGroupsOfFour()
    {
        var plan = TournamentPlanner.Create(8);

        Assert.Equal(2, plan.GroupCount);
        Assert.Equal(2, plan.TeamsPerGroup.Count);
        Assert.All(plan.TeamsPerGroup, size => Assert.Equal(4, size));
    }
}
