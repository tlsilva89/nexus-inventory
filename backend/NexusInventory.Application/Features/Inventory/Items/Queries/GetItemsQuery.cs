using MediatR;
using NexusInventory.Application.DTOs.Inventory;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Inventory.Items.Queries;

public record GetItemsQuery(string? Category = null) : IRequest<IEnumerable<ItemResponse>>;

public class GetItemsQueryHandler(IInventoryRepository inventoryRepository)
    : IRequestHandler<GetItemsQuery, IEnumerable<ItemResponse>>
{
    public async Task<IEnumerable<ItemResponse>> Handle(
        GetItemsQuery request,
        CancellationToken cancellationToken)
    {
        var items = await inventoryRepository.GetAllAsync(request.Category);

        return items.Select(i => new ItemResponse(
            i.Id, i.Name, i.Description, i.Category,
            i.Unit, i.Quantity, i.MinimumStock, i.Location,
            i.ExpirationDate, i.Notes, i.StockStatus, i.CreatedAt, i.UpdatedAt
        ));
    }
}
