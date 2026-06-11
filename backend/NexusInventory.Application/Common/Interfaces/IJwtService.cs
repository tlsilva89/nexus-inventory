using NexusInventory.Domain.Entities;

namespace NexusInventory.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}
