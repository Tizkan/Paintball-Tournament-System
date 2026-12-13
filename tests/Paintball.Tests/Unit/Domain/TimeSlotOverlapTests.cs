using Paintball.Web.Models.Entities;
using Xunit;
namespace Paintball.Tests.Unit.Domain;
public class TimeSlotOverlapTests
{
    [Fact] public void Overlaps_when_same_day_and_times_intersect()
    {
        var d = new DateOnly(2026, 1, 1); var a = new TimeSlot { Day = d, StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 0) }; var b = new TimeSlot { Day = d, StartTime = new TimeOnly(8, 30), EndTime = new TimeOnly(9, 30) }; Assert.True(a.Overlaps(b));
    }
    [Fact] public void Does_not_overlap_on_different_day()
    {
        var a = new TimeSlot { Day = new DateOnly(2026, 1, 1), StartTime = new TimeOnly(8), EndTime = new TimeOnly(9) }; var b = new TimeSlot { Day = new DateOnly(2026, 1, 2), StartTime = new TimeOnly(8), EndTime = new TimeOnly(9) }; Assert.False(a.Overlaps(b));
    }
}
