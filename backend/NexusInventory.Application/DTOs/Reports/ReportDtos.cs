namespace NexusInventory.Application.DTOs.Reports;

public record BalanceReportItem(
    string Id,
    string Name,
    string Category,
    string Unit,
    decimal CurrentQuantity,
    decimal MinimumStock,
    string? Location,
    DateOnly? ExpirationDate,
    string StockStatus,
    DateTime LastUpdated
);

public record MovementReportItem(
    string MovementId,
    string MovementType,
    string Reason,
    string? ReferenceCode,
    DateTime PerformedAt,
    string PerformedBy,
    string PerformedByName,
    string ItemId,
    string ItemName,
    string Category,
    decimal Quantity,
    string Unit,
    decimal? UnitCost,
    string? BorrowerName,
    DateOnly? ExpectedReturnAt,
    DateTime? ReturnedAt
);

public record AiChatRequest(string Question);

public record AiChatResponse(string Answer, bool Success);
