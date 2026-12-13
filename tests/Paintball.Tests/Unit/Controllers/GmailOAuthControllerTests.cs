using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Controllers;
using Paintball.Web.Data;
using Xunit;

namespace Paintball.Tests.Unit.Controllers;

public class GmailOAuthControllerTests
{
    private static GmailOAuthController Controller()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var protection = DataProtectionProvider.Create("Paintball.Tests");
        var config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        var c = new GmailOAuthController(db, new StubHttpClientFactory(), config, protection, NullLogger<GmailOAuthController>.Instance);
        c.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        return c;
    }

    [Fact] public async Task Callback_without_state_returns_bad_request()
        => Assert.IsType<BadRequestObjectResult>(await Controller().Callback("code", "state", null));

    private sealed class StubHttpClientFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new();
    }
}
