namespace NexusInventory.Domain.Entities;

public class SecretAnswer
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int QuestionId { get; set; }
    public string AnswerHash { get; set; } = string.Empty;
    public SecretQuestion? Question { get; set; }
}
