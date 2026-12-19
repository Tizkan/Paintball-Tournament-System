using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Paintball.Web.Controllers;
using Paintball.Web.Models.ViewModels;
using Paintball.Web.Services;
using Xunit;

namespace Paintball.Tests.Unit.Controllers;

public class AssistantControllerTests
{
    private sealed class FakeAiAssistantService(AssistantChatResponse response) : IAiAssistantService
    {
        public Task<AssistantChatResponse> AskAsync(AssistantChatRequest request, ClaimsPrincipal? user, CancellationToken cancellationToken = default)
            => Task.FromResult(response);
    }

    [Fact]
    public async Task Ask_EmptyMessage_ReturnsBadRequest()
    {
        var controller = new AssistantController(new FakeAiAssistantService(new AssistantChatResponse()));

        var result = await controller.Ask(new AssistantChatRequest { Message = "   " }, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Ask_ValidMessage_ReturnsOkWithResponse()
    {
        var expected = new AssistantChatResponse
        {
            Answer = "Hỗ trợ thành công",
            NeedsSupport = false,
            Source = "local"
        };
        var controller = new AssistantController(new FakeAiAssistantService(expected));

        var result = await controller.Ask(new AssistantChatRequest { Message = "Quy định an toàn" }, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsType<AssistantChatResponse>(ok.Value);
        Assert.Equal("Hỗ trợ thành công", payload.Answer);
        Assert.False(payload.NeedsSupport);
    }
}
