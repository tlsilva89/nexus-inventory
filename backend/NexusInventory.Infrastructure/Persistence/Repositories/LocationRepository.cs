using Dapper;
using NexusInventory.Domain.Entities;
using NexusInventory.Domain.Interfaces;
using NexusInventory.Infrastructure.Persistence.Context;

namespace NexusInventory.Infrastructure.Persistence.Repositories;

public class LocationRepository(DapperContext context) : ILocationRepository
{
    public async Task<IEnumerable<Location>> GetAllAsync(bool includeInactive = false)
    {
        using var conn = context.CreateConnection();
        var sql = includeInactive
            ? "SELECT * FROM locations ORDER BY name"
            : "SELECT * FROM locations WHERE is_active = 1 ORDER BY name";
        return await conn.QueryAsync<Location>(sql);
    }

    public async Task<Location?> GetByIdAsync(string id)
    {
        using var conn = context.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Location>(
            "SELECT * FROM locations WHERE id = @Id", new { Id = id });
    }

    public async Task<string> CreateAsync(Location location)
    {
        using var conn = context.CreateConnection();
        await conn.ExecuteAsync("""
            INSERT INTO locations (id, name, code, type, description, is_active)
            VALUES (@Id, @Name, @Code, @Type, @Description, 1)
            """, location);
        return location.Id;
    }

    public async Task UpdateAsync(Location location)
    {
        using var conn = context.CreateConnection();
        await conn.ExecuteAsync("""
            UPDATE locations
            SET name        = @Name,
                code        = @Code,
                type        = @Type,
                description = @Description,
                updated_at  = NOW()
            WHERE id = @Id
            """, location);
    }

    public async Task SetActiveAsync(string id, bool isActive)
    {
        using var conn = context.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE locations SET is_active = @IsActive, updated_at = NOW() WHERE id = @Id",
            new { IsActive = isActive ? 1 : 0, Id = id });
    }
}
