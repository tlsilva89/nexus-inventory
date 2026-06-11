using NexusInventory.Domain.Common;

namespace NexusInventory.Domain.Entities;

public class InventoryItem : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal MinimumStock { get; set; }
    public string? Location { get; set; }
    public DateOnly? ExpirationDate { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public string CreatedBy { get; set; } = string.Empty;

    public string StockStatus => Quantity <= 0
        ? "OUT_OF_STOCK"
        : Quantity <= MinimumStock
            ? "LOW_STOCK"
            : "OK";
}
