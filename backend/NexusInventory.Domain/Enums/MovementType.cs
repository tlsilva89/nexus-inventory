namespace NexusInventory.Domain.Enums;

public static class MovementType
{
    public const string Entry = "ENTRY";
    public const string Exit = "EXIT";

    public static readonly string[] All = [Entry, Exit];
}
