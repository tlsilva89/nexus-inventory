using MediatR;
using NexusInventory.Application.Common.Exceptions;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Inventory.Items.Commands;

public record DeleteItemCommand(string Id) : IRequest<Unit>;

public class DeleteItemCommandHandler(IInventoryRepository inventoryRepository)
    : IRequestHandler<DeleteItemCommand, Unit>
{
    public async Task<Unit> Handle(DeleteItemCommand request, CancellationToken cancellationToken)
    {
        var item = await inventoryRepository.GetByIdAsync(request.Id)
            ?? throw new NotFoundException("Item", request.Id);

        await inventoryRepository.SoftDeleteAsync(item.Id);

        return Unit.Value;
    }
}
