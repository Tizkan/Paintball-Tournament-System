using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Xunit;
namespace Paintball.Tests.Unit.Domain;
public class MatchResultTests
{
    [Fact] public void Detects_assigned_referee() { var m = new Match { MainRefereeId = 7 }; Assert.True(m.HasMainReferee()); Assert.True(m.IsAssignedTo(7)); Assert.False(m.IsAssignedTo(8)); }
    [Fact] public void Confirm_changes_result_to_final() { var r = new MatchResult(); r.Confirm(); Assert.Equal(ResultStatus.Final, r.Status); }
}
