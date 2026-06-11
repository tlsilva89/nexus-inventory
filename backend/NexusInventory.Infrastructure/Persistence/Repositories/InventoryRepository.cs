using Dapper;
using NexusInventory.Domain.Entities;
using NexusInventory.Domain.Interfaces;
using NexusInventory.Infrastructure.Persistence.Context;

namespace NexusInventory.Infrastructure.Persistence.Repositories;

public class InventoryRepository(DapperContext context) : IInventoryRepository
{
    public async Task<IEnumerable<InventoryItem>> GetAllAsync(string? category = null)
    {
        using var conn = context.CreateConnection();
        var sql = "SELECT * FROM inventory_items WHERE is_active = 1";
        object param = new { };

        if (!string.IsNullOrWhiteSpace(category))
        {
            sql += " AND category = @Category";
            param = new { Category = category.ToUpperInvariant() };
        }

        sql += " ORDER BY name";
        return await conn.QueryAsync<InventoryItem>(sql, param);
    }

    public async Task<InventoryItem?> GetByIdAsync(string id)
    {
        using var conn = context.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<InventoryItem>(
            "SELECT * FROM inventory_items WHERE id = @Id AND is_active = 1",
            new { Id = id });
    }

    public async Task<string> CreateAsync(InventoryItem item)
    {
        using var conn = context.CreateConnection();
        await conn.ExecuteAsync("""
            INSERT INTO inventory_items
                (id, name, description, category, unit, quantity, minimum_stock, location, expiration_date, notes, is_active, created_by)
            VALUES
                (@Id, @Name, @Description, @Category, @Unit, @Quantity, @MinimumStock, @Location, @ExpirationDate, @Notes, 1, @CreatedBy)
            """, item);
        return item.Id;
    }

    public async Task UpdateAsync(InventoryItem item)
    {
        using var conn = context.CreateConnection();
        await conn.ExecuteAsync("""
            UPDATE inventory_items
            SET name            = @Name,
                description     = @Description,
                unit            = @Unit,
                minimum_stock   = @MinimumStock,
                location        = @Location,
                expiration_date = @ExpirationDate,
                notes           = @Notes,
                updated_at      = NOW()
            WHERE id = @Id
            """, item);
    }

    public async Task SoftDeleteAsync(string id)
    {
        using var conn = context.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE inventory_items SET is_active = 0, updated_at = NOW() WHERE id = @Id",
            new { Id = id });
    }

    public async Task UpdateQuantityAsync(string id, decimal quantityDelta)
    {
        using var conn = context.CreateConnection();
        await conn.ExecuteAsync("""
            UPDATE inventory_items
            SET quantity   = quantity + @Delta,
                updated_at = NOW()
            WHERE id = @Id
            """, new { Delta = quantityDelta, Id = id });
    }
}
