using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Xunit;
namespace Paintball.Tests.Unit.Domain;
public class TournamentRegistrationWindowTests
{
    [Fact] public void Is_open_inside_window()
    {
        var start = new DateTime(2026, 1, 1);
        var t = new Tournament { Status = TournamentStatus.RegistrationOpen, RegistrationStart = start, RegistrationEnd = start.AddDays(7) };
        Assert.True(t.IsRegistrationOpen(start.AddDays(2)));
    }
    [Fact] public void Is_closed_after_window()
    {
        var start = new DateTime(2026, 1, 1);
        var t = new Tournament { Status = TournamentStatus.RegistrationOpen, RegistrationStart = start, RegistrationEnd = start.AddDays(7) };
        Assert.False(t.IsRegistrationOpen(start.AddDays(8)));
    }
}
