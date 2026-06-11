using MediatR;
using NexusInventory.Application.DTOs.Reports;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Reports.Queries;

public record GetCurrentBalanceReportQuery(string? Category = null)
    : IRequest<IEnumerable<BalanceReportItem>>;

public class GetCurrentBalanceReportQueryHandler(IMovementRepository movementRepository)
    : IRequestHandler<GetCurrentBalanceReportQuery, IEnumerable<BalanceReportItem>>
{
    public async Task<IEnumerable<BalanceReportItem>> Handle(
        GetCurrentBalanceReportQuery request,
        CancellationToken cancellationToken)
    {
        var rows = await movementRepository.GetCurrentBalanceAsync(request.Category);

        return rows.Select(r => new BalanceReportItem(
            (string)r.id,
            (string)r.name,
            (string)r.category,
            (string)r.unit,
            (decimal)r.current_quantity,
            (decimal)r.minimum_stock,
            (string?)r.location,
            r.expiration_date == null ? (DateOnly?)null : DateOnly.FromDateTime((DateTime)r.expiration_date),
            (string)r.stock_status,
            (DateTime)r.last_updated
        ));
    }
}
