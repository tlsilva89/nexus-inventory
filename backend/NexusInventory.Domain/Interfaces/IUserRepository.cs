using NexusInventory.Domain.Entities;

namespace NexusInventory.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(string id);
    Task<User?> GetByUsernameAsync(string username);
    Task<bool> ExistsAsync(string username, string email);
    Task CreateAsync(User user, IEnumerable<SecretAnswer> secretAnswers);
    Task UpdatePasswordAsync(string userId, string newPasswordHash);
    Task<IEnumerable<SecretQuestion>> GetAllQuestionsAsync();
    Task<IEnumerable<SecretAnswer>> GetAnswersByUserIdAsync(string userId);
    Task<IEnumerable<SecretQuestion>> GetRandomQuestionsForUserAsync(string userId, int count = 2);
}
