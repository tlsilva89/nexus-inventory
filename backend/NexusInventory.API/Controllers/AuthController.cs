using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusInventory.Application.DTOs.Auth;
using NexusInventory.Application.Features.Auth.Commands;
using NexusInventory.Application.Features.Auth.Queries;

namespace NexusInventory.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var token = await mediator.Send(new RegisterUserCommand(
            request.Username, request.Email, request.FullName,
            request.Password, request.ConfirmPassword, request.SecretAnswers));

        return Ok(new { token });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var response = await mediator.Send(new LoginCommand(request.Username, request.Password));
        return Ok(response);
    }

    [HttpGet("secret-questions/{username}")]
    public async Task<IActionResult> GetSecretQuestions(string username)
    {
        var questions = await mediator.Send(new GetSecretQuestionsQuery(username));
        return Ok(questions);
    }

    [HttpPost("recover-password")]
    public async Task<IActionResult> RecoverPassword([FromBody] RecoverPasswordRequest request)
    {
        await mediator.Send(new RecoverPasswordCommand(
            request.Username, request.Answers,
            request.NewPassword, request.ConfirmPassword));

        return Ok(new { message = "Senha redefinida com sucesso." });
    }
}
