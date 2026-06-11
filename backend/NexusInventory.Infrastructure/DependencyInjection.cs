using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NexusInventory.Application.Common.Interfaces;
using NexusInventory.Domain.Interfaces;
using NexusInventory.Infrastructure.ExternalServices.Ollama;
using NexusInventory.Infrastructure.Persistence.Context;
using NexusInventory.Infrastructure.Persistence.Repositories;
using NexusInventory.Infrastructure.Security;

namespace NexusInventory.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

        services.AddSingleton<DapperContext>();

        services.AddScoped<IUserRepository,      UserRepository>();
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<IMovementRepository,  MovementRepository>();
        services.AddScoped<ILocationRepository,  LocationRepository>();

        services.AddScoped<IPasswordHasher, Argon2PasswordHasher>();
        services.AddScoped<IJwtService,     JwtService>();

        services.AddHttpClient("Ollama");
        services.AddScoped<IOllamaService, OllamaService>();

        return services;
    }
}
