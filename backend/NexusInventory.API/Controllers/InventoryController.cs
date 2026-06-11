using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusInventory.Application.DTOs.Inventory;
using NexusInventory.Application.Features.Inventory.Items.Commands;
using NexusInventory.Application.Features.Inventory.Items.Queries;

namespace NexusInventory.API.Controllers;

[ApiController]
[Route("api/inventory/items")]
[Authorize]
public class InventoryController(IMediator mediator) : ControllerBase
{
    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue(JwtRegisteredClaimNamesExtensions.Sub)
        ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? category = null)
    {
        var items = await mediator.Send(new GetItemsQuery(category));
        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await mediator.Send(new GetItemByIdQuery(id));
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateItemRequest request)
    {
        var id = await mediator.Send(new CreateItemCommand(
            request.Name, request.Description, request.Category,
            request.Unit, request.Quantity, request.MinimumStock,
            request.Location, request.ExpirationDate, request.Notes, CurrentUserId));

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateItemRequest request)
    {
        await mediator.Send(new UpdateItemCommand(
            id, request.Name, request.Description, request.Unit,
            request.MinimumStock, request.Location, request.ExpirationDate, request.Notes));

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await mediator.Send(new DeleteItemCommand(id));
        return NoContent();
    }
}

internal static class JwtRegisteredClaimNamesExtensions
{
    public const string Sub = "sub";
}
