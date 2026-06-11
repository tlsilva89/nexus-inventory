using NexusInventory.Domain.Common;

namespace NexusInventory.Domain.Entities;

public class Location : AuditableEntity
{
    public string  Name        { get; set; } = string.Empty;
    public string? Code        { get; set; }
    public string? Type        { get; set; }
    public string? Description { get; set; }
    public bool    IsActive    { get; set; } = true;
}
