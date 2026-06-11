using MediatR;
using NexusInventory.Application.DTOs.Inventory;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Inventory.Movements.Queries;

public record GetMovementsQuery(
    DateTime? From = null,
    DateTime? To = null,
    string? MovementType = null,
    string? Category = null
) : IRequest<IEnumerable<MovementResponse>>;

public class GetMovementsQueryHandler(IMovementRepository movementRepository)
    : IRequestHandler<GetMovementsQuery, IEnumerable<MovementResponse>>
{
    public async Task<IEnumerable<MovementResponse>> Handle(
        GetMovementsQuery request,
        CancellationToken cancellationToken)
    {
        var movements = await movementRepository.GetAllAsync(
            request.From, request.To, request.MovementType, request.Category);

        return movements.Select(m => new MovementResponse(
            m.Id,
            m.MovementType,
            m.Reason,
            m.ReferenceCode,
            m.Notes,
            m.PerformedBy,
            m.PerformedAt,
            m.Items.Select(i => new MovementItemResponse(
                i.Id, i.ItemId, string.Empty,
                i.Quantity, string.Empty, i.UnitCost,
                i.BorrowerName, i.ExpectedReturnAt, i.ReturnedAt
            )).ToList()
        ));
    }
}
