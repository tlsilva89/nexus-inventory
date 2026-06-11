using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusInventory.Application.DTOs.Inventory;
using NexusInventory.Application.Features.Inventory.Movements.Commands;
using NexusInventory.Application.Features.Inventory.Movements.Queries;

namespace NexusInventory.API.Controllers;

[ApiController]
[Route("api/movements")]
[Authorize]
public class MovementsController(IMediator mediator) : ControllerBase
{
    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? movementType,
        [FromQuery] string? category)
    {
        var movements = await mediator.Send(new GetMovementsQuery(from, to, movementType, category));
        return Ok(movements);
    }

    [HttpPost("entry")]
    public async Task<IActionResult> RegisterEntry([FromBody] RegisterEntryRequest request)
    {
        var id = await mediator.Send(new RegisterEntryCommand(
            request.Reason, request.ReferenceCode,
            request.Notes, request.Items, CurrentUserId));

        return CreatedAtAction(nameof(GetAll), new { id }, new { id });
    }

    [HttpPost("exit")]
    public async Task<IActionResult> RegisterExit([FromBody] RegisterExitRequest request)
    {
        var id = await mediator.Send(new RegisterExitCommand(
            request.Reason, request.ReferenceCode,
            request.Notes, request.Items, CurrentUserId));

        return CreatedAtAction(nameof(GetAll), new { id }, new { id });
    }
}
