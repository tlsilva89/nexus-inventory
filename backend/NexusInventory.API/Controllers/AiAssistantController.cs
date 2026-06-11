using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusInventory.Application.DTOs.Reports;
using NexusInventory.Application.Features.AiAssistant.Commands;

namespace NexusInventory.API.Controllers;

[ApiController]
[Route("api/ai")]
[Authorize]
public class AiAssistantController(IMediator mediator) : ControllerBase
{
    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] AiChatRequest request)
    {
        var response = await mediator.Send(
            new AskDataAssistantCommand(request.Question),
            HttpContext.RequestAborted);

        return Ok(response);
    }
}
