using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Paintball.Web.Models.ViewModels;
using Paintball.Web.Services;

namespace Paintball.Web.Controllers;

[AllowAnonymous]
public class AssistantController(IAiAssistantService assistantService) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Ask([FromBody] AssistantChatRequest? request, CancellationToken cancellationToken)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new AssistantChatResponse
            {
                Answer = "Vui lòng nhập nội dung câu hỏi.",
                NeedsSupport = false,
                Source = "local"
            });
        }

        if (request.Message.Trim().Length > 1000)
        {
            return BadRequest(new AssistantChatResponse
            {
                Answer = "Câu hỏi quá dài (tối đa 1000 ký tự). Bạn vui lòng rút gọn giúp tôi nhé.",
                NeedsSupport = false,
                Source = "local"
            });
        }

        var response = await assistantService.AskAsync(request, User, cancellationToken);
        return Ok(response);
    }
}
