namespace NexusInventory.Application.DTOs.Inventory;

public record CreateItemRequest(
    string Name,
    string? Description,
    string Category,
    string Unit,
    decimal Quantity,
    decimal MinimumStock,
    string? Location,
    DateOnly? ExpirationDate,
    string? Notes
);

public record UpdateItemRequest(
    string Name,
    string? Description,
    string Unit,
    decimal MinimumStock,
    string? Location,
    DateOnly? ExpirationDate,
    string? Notes
);

public record ItemResponse(
    string Id,
    string Name,
    string? Description,
    string Category,
    string Unit,
    decimal Quantity,
    decimal MinimumStock,
    string? Location,
    DateOnly? ExpirationDate,
    string? Notes,
    string StockStatus,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record MovementItemRequest(
    string ItemId,
    decimal Quantity,
    decimal? UnitCost,
    string? BorrowerName,
    DateOnly? ExpectedReturnAt,
    string? Notes
);

public record RegisterEntryRequest(
    string Reason,
    string? ReferenceCode,
    string? Notes,
    List<MovementItemRequest> Items
);

public record RegisterExitRequest(
    string Reason,
    string? ReferenceCode,
    string? Notes,
    List<MovementItemRequest> Items
);

public record MovementResponse(
    string Id,
    string MovementType,
    string Reason,
    string? ReferenceCode,
    string? Notes,
    string PerformedBy,
    DateTime PerformedAt,
    List<MovementItemResponse> Items
);

public record MovementItemResponse(
    int Id,
    string ItemId,
    string ItemName,
    decimal Quantity,
    string Unit,
    decimal? UnitCost,
    string? BorrowerName,
    DateOnly? ExpectedReturnAt,
    DateTime? ReturnedAt
);
