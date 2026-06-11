namespace NexusInventory.Domain.Enums;

public static class MovementReason
{
    public const string Purchase = "PURCHASE";
    public const string Loan = "LOAN";
    public const string Consumption = "CONSUMPTION";
    public const string Return = "RETURN";
    public const string Adjustment = "ADJUSTMENT";

    public static readonly string[] EntryReasons = [Purchase, Return, Adjustment];
    public static readonly string[] ExitReasons = [Loan, Consumption, Adjustment];
}
