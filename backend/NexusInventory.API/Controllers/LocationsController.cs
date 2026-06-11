using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusInventory.Application.DTOs.Location;
using NexusInventory.Application.Features.Locations.Commands;
using NexusInventory.Application.Features.Locations.Queries;

namespace NexusInventory.API.Controllers;

[ApiController]
[Route("api/locations")]
[Authorize]
public class LocationsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool includeInactive = false)
    {
        var locations = await mediator.Send(new GetLocationsQuery(includeInactive));
        return Ok(locations);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLocationRequest request)
    {
        var id = await mediator.Send(new CreateLocationCommand(
            request.Name, request.Code, request.Type, request.Description));
        return CreatedAtAction(nameof(GetAll), new { id }, new { id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateLocationRequest request)
    {
        await mediator.Send(new UpdateLocationCommand(
            id, request.Name, request.Code, request.Type, request.Description));
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await mediator.Send(new DeleteLocationCommand(id));
        return NoContent();
    }
}
