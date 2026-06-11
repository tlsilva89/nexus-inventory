namespace NexusInventory.Application.DTOs.Location;

public record LocationDto(
    string  Id,
    string  Name,
    string? Code,
    string? Type,
    string? Description,
    bool    IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreateLocationRequest(
    string  Name,
    string? Code,
    string? Type,
    string? Description
);

public record UpdateLocationRequest(
    string  Name,
    string? Code,
    string? Type,
    string? Description
);
