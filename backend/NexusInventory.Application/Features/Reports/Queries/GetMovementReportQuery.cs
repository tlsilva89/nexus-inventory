using MediatR;
using NexusInventory.Application.DTOs.Reports;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Reports.Queries;

public record GetMovementReportQuery(
    DateTime From,
    DateTime To,
    string? Category = null
) : IRequest<IEnumerable<MovementReportItem>>;

public class GetMovementReportQueryHandler(IMovementRepository movementRepository)
    : IRequestHandler<GetMovementReportQuery, IEnumerable<MovementReportItem>>
{
    public async Task<IEnumerable<MovementReportItem>> Handle(
        GetMovementReportQuery request,
        CancellationToken cancellationToken)
    {
        var rows = await movementRepository.GetMovementReportAsync(request.From, request.To, request.Category);

        return rows.Select(r => new MovementReportItem(
            (string)r.movement_id,
            (string)r.movement_type,
            (string)r.reason,
            (string?)r.reference_code,
            (DateTime)r.performed_at,
            (string)r.performed_by,
            (string)r.performed_by_name,
            (string)r.item_id,
            (string)r.item_name,
            (string)r.category,
            (decimal)r.quantity,
            (string)r.unit,
            r.unit_cost is null ? null : (decimal?)r.unit_cost,
            (string?)r.borrower_name,
            r.expected_return_at is null ? null : DateOnly.FromDateTime((DateTime)r.expected_return_at),
            (DateTime?)r.returned_at
        ));
    }
}
