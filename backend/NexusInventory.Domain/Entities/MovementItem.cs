namespace NexusInventory.Domain.Entities;

public class MovementItem
{
    public int Id { get; set; }
    public string MovementId { get; set; } = string.Empty;
    public string ItemId { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal? UnitCost { get; set; }
    public string? BorrowerName { get; set; }
    public DateOnly? ExpectedReturnAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string? Notes { get; set; }
}
