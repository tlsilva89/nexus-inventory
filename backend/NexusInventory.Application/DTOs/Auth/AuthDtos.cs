namespace NexusInventory.Application.DTOs.Auth;

public record RegisterRequest(
    string Username,
    string Email,
    string FullName,
    string Password,
    string ConfirmPassword,
    List<SecretAnswerDto> SecretAnswers
);

public record SecretAnswerDto(int QuestionId, string Answer);

public record LoginRequest(string Username, string Password);

public record LoginResponse(
    string Token,
    string UserId,
    string Username,
    string FullName,
    string Role
);

public record SecretQuestionDto(int Id, string Question);

public record RecoverPasswordRequest(
    string Username,
    List<SecretAnswerDto> Answers,
    string NewPassword,
    string ConfirmPassword
);
