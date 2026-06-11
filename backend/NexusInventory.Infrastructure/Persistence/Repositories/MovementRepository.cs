using Dapper;
using NexusInventory.Domain.Entities;
using NexusInventory.Domain.Interfaces;
using NexusInventory.Infrastructure.Persistence.Context;

namespace NexusInventory.Infrastructure.Persistence.Repositories;

public class MovementRepository(DapperContext context) : IMovementRepository
{
    public async Task<IEnumerable<InventoryMovement>> GetAllAsync(
        DateTime? from = null,
        DateTime? to = null,
        string? movementType = null,
        string? category = null)
    {
        using var conn = context.CreateConnection();

        var conditions = new List<string> { "1=1" };
        var p = new DynamicParameters();

        if (from.HasValue)    { conditions.Add("m.performed_at >= @From"); p.Add("From", from.Value); }
        if (to.HasValue)      { conditions.Add("m.performed_at <= @To");   p.Add("To",   to.Value);   }
        if (!string.IsNullOrWhiteSpace(movementType))
            { conditions.Add("m.movement_type = @Type"); p.Add("Type", movementType.ToUpperInvariant()); }
        if (!string.IsNullOrWhiteSpace(category))
            { conditions.Add("i.category = @Cat"); p.Add("Cat", category.ToUpperInvariant()); }

        var sql = $"""
            SELECT m.*, mi.*
            FROM inventory_movements m
            INNER JOIN movement_items mi ON mi.movement_id = m.id
            INNER JOIN inventory_items i ON i.id = mi.item_id
            WHERE {string.Join(" AND ", conditions)}
            ORDER BY m.performed_at DESC
            """;

        var movementDict = new Dictionary<string, InventoryMovement>();

        await conn.QueryAsync<InventoryMovement, MovementItem, InventoryMovement>(
            sql,
            (movement, item) =>
            {
                if (!movementDict.TryGetValue(movement.Id, out var existing))
                {
                    existing = movement;
                    movementDict[movement.Id] = existing;
                }
                existing.Items.Add(item);
                return existing;
            },
            p,
            splitOn: "id");

        return movementDict.Values;
    }

    public async Task<InventoryMovement?> GetByIdAsync(string id)
    {
        using var conn = context.CreateConnection();

        InventoryMovement? result = null;

        await conn.QueryAsync<InventoryMovement, MovementItem, InventoryMovement>("""
            SELECT m.*, mi.*
            FROM inventory_movements m
            INNER JOIN movement_items mi ON mi.movement_id = m.id
            WHERE m.id = @Id
            """,
            (movement, item) =>
            {
                result ??= movement;
                result.Items.Add(item);
                return result;
            },
            new { Id = id },
            splitOn: "id");

        return result;
    }

    public async Task<string> CreateAsync(InventoryMovement movement)
    {
        using var conn = context.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            await conn.ExecuteAsync("""
                INSERT INTO inventory_movements
                    (id, movement_type, reason, reference_code, notes, performed_by, performed_at)
                VALUES
                    (@Id, @MovementType, @Reason, @ReferenceCode, @Notes, @PerformedBy, @PerformedAt)
                """, movement, tx);

            foreach (var item in movement.Items)
            {
                item.MovementId = movement.Id;
                await conn.ExecuteAsync("""
                    INSERT INTO movement_items
                        (movement_id, item_id, quantity, unit_cost, borrower_name, expected_return_at, notes)
                    VALUES
                        (@MovementId, @ItemId, @Quantity, @UnitCost, @BorrowerName, @ExpectedReturnAt, @Notes)
                    """, item, tx);
            }

            tx.Commit();
            return movement.Id;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public async Task<IEnumerable<dynamic>> GetCurrentBalanceAsync(string? category = null)
    {
        using var conn = context.CreateConnection();
        var sql = "SELECT * FROM vw_current_balance";
        if (!string.IsNullOrWhiteSpace(category))
            sql += " WHERE category = @Category";
        sql += " ORDER BY category, name";

        return await conn.QueryAsync(sql,
            string.IsNullOrWhiteSpace(category) ? null : new { Category = category.ToUpperInvariant() });
    }

    public async Task<IEnumerable<dynamic>> GetMovementReportAsync(
        DateTime from, DateTime to, string? category = null)
    {
        using var conn = context.CreateConnection();
        var conditions = new List<string>
        {
            "performed_at >= @From",
            "performed_at <= @To"
        };
        var p = new DynamicParameters();
        p.Add("From", from);
        p.Add("To", to);

        if (!string.IsNullOrWhiteSpace(category))
        {
            conditions.Add("category = @Cat");
            p.Add("Cat", category.ToUpperInvariant());
        }

        return await conn.QueryAsync(
            $"SELECT * FROM vw_movement_report WHERE {string.Join(" AND ", conditions)} ORDER BY performed_at DESC",
            p);
    }
}
