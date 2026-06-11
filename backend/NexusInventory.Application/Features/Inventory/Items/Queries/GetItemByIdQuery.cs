using MediatR;
using NexusInventory.Application.Common.Exceptions;
using NexusInventory.Application.DTOs.Inventory;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Inventory.Items.Queries;

public record GetItemByIdQuery(string Id) : IRequest<ItemResponse>;

public class GetItemByIdQueryHandler(IInventoryRepository inventoryRepository)
    : IRequestHandler<GetItemByIdQuery, ItemResponse>
{
    public async Task<ItemResponse> Handle(GetItemByIdQuery request, CancellationToken cancellationToken)
    {
        var item = await inventoryRepository.GetByIdAsync(request.Id)
            ?? throw new NotFoundException("Item", request.Id);

        return new ItemResponse(
            item.Id, item.Name, item.Description, item.Category,
            item.Unit, item.Quantity, item.MinimumStock, item.Location,
            item.ExpirationDate, item.Notes, item.StockStatus, item.CreatedAt, item.UpdatedAt
        );
    }
}
