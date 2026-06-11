using NexusInventory.Domain.Common;

namespace NexusInventory.Domain.Entities;

public class InventoryMovement : BaseEntity
{
    public string MovementType { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string? ReferenceCode { get; set; }
    public string? Notes { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime PerformedAt { get; set; } = DateTime.UtcNow;
    public List<MovementItem> Items { get; set; } = [];
}
