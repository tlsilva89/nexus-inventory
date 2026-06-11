using MediatR;
using NexusInventory.Application.Common.Exceptions;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Locations.Commands;

public record DeleteLocationCommand(string Id) : IRequest;

public class DeleteLocationCommandHandler(ILocationRepository repo)
    : IRequestHandler<DeleteLocationCommand>
{
    public async Task Handle(DeleteLocationCommand request, CancellationToken cancellationToken)
    {
        var location = await repo.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Domain.Entities.Location), request.Id);

        await repo.SetActiveAsync(location.Id, false);
    }
}
