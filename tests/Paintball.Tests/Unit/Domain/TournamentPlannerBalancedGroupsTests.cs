using Paintball.Web.Services;
using Xunit;
namespace Paintball.Tests.Unit.Domain;
public class TournamentPlannerBalancedGroupsTests
{
    [Fact] public void Creates_four_balanced_groups_for_sixteen_teams()
    {
        var plan = TournamentPlanner.Create(16);
        Assert.Equal(4, plan.GroupCount);
        Assert.Equal(new[] { 4, 4, 4, 4 }, plan.TeamsPerGroup);
    }
    [Fact] public void Counts_group_and_knockout_matches()
    {
        var plan = TournamentPlanner.Create(16);
        Assert.Equal(24, plan.GroupMatches);
        Assert.Equal(8, plan.Qualifiers);
        Assert.Equal(8, plan.KnockoutMatches);
        Assert.Equal(32, plan.TotalMatches);
    }
    [Fact] public void Distributes_ten_teams_into_two_groups_of_five()
    {
        var plan = TournamentPlanner.Create(10);
        Assert.Equal(new[] { 5, 5 }, plan.TeamsPerGroup);
        Assert.Equal(20, plan.GroupMatches);
    }
}
