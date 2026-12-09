using Paintball.Web.Services;
using Xunit;

namespace Paintball.Tests.Unit.Services;

public class EmailDeliveryExceptionTests
{
    [Fact]
    public void Constructor_SetsExpectedMessage()
    {
        var ex = new EmailDeliveryException("SMTP connection failed");

        Assert.Equal("SMTP connection failed", ex.Message);
    }
}
