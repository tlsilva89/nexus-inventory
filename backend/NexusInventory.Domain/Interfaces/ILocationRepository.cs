using NexusInventory.Domain.Entities;

namespace NexusInventory.Domain.Interfaces;

public interface ILocationRepository
{
    Task<IEnumerable<Location>> GetAllAsync(bool includeInactive = false);
    Task<Location?> GetByIdAsync(string id);
    Task<string> CreateAsync(Location location);
    Task UpdateAsync(Location location);
    Task SetActiveAsync(string id, bool isActive);
}
