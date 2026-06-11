using NexusInventory.Domain.Entities;

namespace NexusInventory.Domain.Interfaces;

public interface IMovementRepository
{
    Task<IEnumerable<InventoryMovement>> GetAllAsync(
        DateTime? from = null,
        DateTime? to = null,
        string? movementType = null,
        string? category = null);
    Task<InventoryMovement?> GetByIdAsync(string id);
    Task<string> CreateAsync(InventoryMovement movement);
    Task<IEnumerable<dynamic>> GetCurrentBalanceAsync(string? category = null);
    Task<IEnumerable<dynamic>> GetMovementReportAsync(DateTime from, DateTime to, string? category = null);
}
