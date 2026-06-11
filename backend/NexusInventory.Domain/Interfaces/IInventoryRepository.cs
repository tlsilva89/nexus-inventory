using NexusInventory.Domain.Entities;

namespace NexusInventory.Domain.Interfaces;

public interface IInventoryRepository
{
    Task<IEnumerable<InventoryItem>> GetAllAsync(string? category = null);
    Task<InventoryItem?> GetByIdAsync(string id);
    Task<string> CreateAsync(InventoryItem item);
    Task UpdateAsync(InventoryItem item);
    Task SoftDeleteAsync(string id);
    Task UpdateQuantityAsync(string id, decimal quantityDelta);
}
