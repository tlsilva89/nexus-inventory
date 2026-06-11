using MediatR;
using NexusInventory.Application.DTOs.Location;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Locations.Queries;

public record GetLocationsQuery(bool IncludeInactive = false) : IRequest<IEnumerable<LocationDto>>;

public class GetLocationsQueryHandler(ILocationRepository repo)
    : IRequestHandler<GetLocationsQuery, IEnumerable<LocationDto>>
{
    public async Task<IEnumerable<LocationDto>> Handle(
        GetLocationsQuery request,
        CancellationToken cancellationToken)
    {
        var items = await repo.GetAllAsync(request.IncludeInactive);
        return items.Select(l => new LocationDto(
            l.Id, l.Name, l.Code, l.Type, l.Description, l.IsActive, l.CreatedAt, l.UpdatedAt));
    }
}
