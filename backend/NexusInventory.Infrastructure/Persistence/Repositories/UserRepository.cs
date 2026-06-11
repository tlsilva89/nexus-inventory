using Dapper;
using NexusInventory.Domain.Entities;
using NexusInventory.Domain.Interfaces;
using NexusInventory.Infrastructure.Persistence.Context;

namespace NexusInventory.Infrastructure.Persistence.Repositories;

public class UserRepository(DapperContext context) : IUserRepository
{
    public async Task<User?> GetByIdAsync(string id)
    {
        using var conn = context.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM users WHERE id = @Id AND is_active = 1",
            new { Id = id });
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        using var conn = context.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM users WHERE username = @Username",
            new { Username = username });
    }

    public async Task<bool> ExistsAsync(string username, string email)
    {
        using var conn = context.CreateConnection();
        var count = await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM users WHERE username = @Username OR email = @Email",
            new { Username = username, Email = email.ToLowerInvariant() });
        return count > 0;
    }

    public async Task CreateAsync(User user, IEnumerable<SecretAnswer> secretAnswers)
    {
        using var conn = context.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            await conn.ExecuteAsync("""
                INSERT INTO users (id, username, email, password_hash, full_name, role, is_active)
                VALUES (@Id, @Username, @Email, @PasswordHash, @FullName, @Role, 1)
                """, user, tx);

            await conn.ExecuteAsync("""
                INSERT INTO user_secret_answers (user_id, question_id, answer_hash)
                VALUES (@UserId, @QuestionId, @AnswerHash)
                """, secretAnswers, tx);

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public async Task UpdatePasswordAsync(string userId, string newPasswordHash)
    {
        using var conn = context.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE users SET password_hash = @Hash, updated_at = NOW() WHERE id = @Id",
            new { Hash = newPasswordHash, Id = userId });
    }

    public async Task<IEnumerable<SecretQuestion>> GetAllQuestionsAsync()
    {
        using var conn = context.CreateConnection();
        return await conn.QueryAsync<SecretQuestion>(
            "SELECT id, question FROM secret_questions_catalog ORDER BY id");
    }

    public async Task<IEnumerable<SecretAnswer>> GetAnswersByUserIdAsync(string userId)
    {
        using var conn = context.CreateConnection();
        return await conn.QueryAsync<SecretAnswer>(
            "SELECT * FROM user_secret_answers WHERE user_id = @UserId",
            new { UserId = userId });
    }

    public async Task<IEnumerable<SecretQuestion>> GetRandomQuestionsForUserAsync(string userId, int count = 2)
    {
        using var conn = context.CreateConnection();
        return await conn.QueryAsync<SecretQuestion>("""
            SELECT sqc.id, sqc.question
            FROM secret_questions_catalog sqc
            INNER JOIN user_secret_answers usa ON usa.question_id = sqc.id
            WHERE usa.user_id = @UserId
            ORDER BY RAND()
            LIMIT @Count
            """, new { UserId = userId, Count = count });
    }
}
