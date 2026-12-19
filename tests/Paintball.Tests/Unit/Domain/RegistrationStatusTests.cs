using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Xunit;
namespace Paintball.Tests.Unit.Domain;
public class RegistrationStatusTests
{
    [Fact] public void Approve_changes_status() { var r = new Registration(); r.Approve(); Assert.Equal(RegistrationStatus.Approved, r.Status); }
    [Fact] public void Reject_requires_reason() => Assert.Throws<ArgumentException>(() => new Registration().Reject(" "));
    [Fact] public void Reject_stores_reason() { var r = new Registration(); r.Reject("Không đủ điều kiện"); Assert.Equal(RegistrationStatus.Rejected, r.Status); Assert.Equal("Không đủ điều kiện", r.RejectReason); }
}
