using System.Data;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace NexusInventory.Infrastructure.Persistence.Context;

public class DapperContext(IConfiguration configuration)
{
    private readonly string _connectionString =
        configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");

    public IDbConnection CreateConnection() => new MySqlConnection(_connectionString);
}
