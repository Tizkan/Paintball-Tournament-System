using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using Paintball.Web.Controllers;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Services;
using Xunit;

namespace Paintball.Tests.Unit.Controllers;

public class AdminControllerTests
{
    private sealed class DummyEmailSender : IEmailSender
    {
        public Task SendAsync(string email, string subject, string body) => Task.CompletedTask;
    }

    private sealed class DummyWebHostEnvironment : IWebHostEnvironment
    {
        public string WebRootPath { get; set; } = "";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string ApplicationName { get; set; } = "Paintball";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = "";
        public string EnvironmentName { get; set; } = "Development";
    }

    private static AdminController CreateController(AppDbContext db)
    {
        var controller = new AdminController(
            db,
            new PasswordHasher<UserAccount>(),
            NullLogger<AdminController>.Instance,
            new DummyEmailSender(),
            new DummyWebHostEnvironment());
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        controller.TempData = new TempDataDictionary(controller.HttpContext, new EmptyTempDataProvider());
        return controller;
    }

    private sealed class EmptyTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }

    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public void TournamentRequests_RedirectsToTournamentsAction()
    {
        using var db = CreateDbContext();
        var controller = CreateController(db);

        var result = controller.TournamentRequests();

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Tournaments", redirect.ActionName);
    }

    [Fact]
    public async Task ApproveTournamentRequest_WithoutGmailIntegration_RedirectsToTournaments()
    {
        await using var db = CreateDbContext();
        var controller = CreateController(db);

        var result = await controller.ApproveTournamentRequest(9999);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Tournaments", redirect.ActionName);
    }
}
