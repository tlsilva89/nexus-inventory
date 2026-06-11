using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusInventory.Application.Features.Reports.Queries;

namespace NexusInventory.API.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController(IMediator mediator) : ControllerBase
{
    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance([FromQuery] string? category = null)
    {
        var report = await mediator.Send(new GetCurrentBalanceReportQuery(category));
        return Ok(report);
    }

    [HttpGet("movements")]
    public async Task<IActionResult> GetMovements(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? category)
    {
        var dateFrom = from ?? DateTime.UtcNow.AddMonths(-1);
        var dateTo = to ?? DateTime.UtcNow;

        var report = await mediator.Send(new GetMovementReportQuery(dateFrom, dateTo, category));
        return Ok(report);
    }
}
