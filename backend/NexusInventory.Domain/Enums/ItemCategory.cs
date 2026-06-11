namespace NexusInventory.Domain.Enums;

public static class ItemCategory
{
    public const string Tool = "TOOL";
    public const string Chemical = "CHEMICAL";
    public const string Consumable = "CONSUMABLE";

    public static readonly string[] All = [Tool, Chemical, Consumable];

    public static bool IsValid(string value) =>
        All.Contains(value, StringComparer.OrdinalIgnoreCase);
}
