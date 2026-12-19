using Paintball.Web.Services;
using Xunit;
namespace Paintball.Tests.Unit.Domain;
public class TournamentPlannerRejectsInvalidCountTests
{
    [Fact] public void Rejects_less_than_two_teams() => Assert.Throws<ArgumentOutOfRangeException>(() => TournamentPlanner.Create(1));
}
