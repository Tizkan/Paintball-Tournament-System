using Paintball.Web.Models.Entities;
using Xunit;
namespace Paintball.Tests.Unit.Domain;
public class TournamentConfigurationTests
{
    [Fact] public void Full_when_registered_count_reaches_limit() => Assert.True(new Tournament { MaxTeams = 4 }.IsFull(4));
    [Fact] public void Complete_when_required_values_and_rule_are_valid()
    {
        var start = new DateTime(2026, 1, 1);
        var t = new Tournament { MaxTeams = 4, GroupCount = 1, RegistrationStart = start, RegistrationEnd = start.AddDays(1), Rule = new ScoringRule { PointsWin = 3, PointsDraw = 1, PointsLoss = 0 } };
        Assert.True(t.IsConfigComplete());
    }
}
