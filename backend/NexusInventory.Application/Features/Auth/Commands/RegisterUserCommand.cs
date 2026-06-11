using FluentValidation;
using MediatR;
using NexusInventory.Application.Common.Exceptions;
using NexusInventory.Application.Common.Interfaces;
using NexusInventory.Application.DTOs.Auth;
using NexusInventory.Domain.Entities;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Auth.Commands;

public record RegisterUserCommand(
    string Username,
    string Email,
    string FullName,
    string Password,
    string ConfirmPassword,
    List<SecretAnswerDto> SecretAnswers
) : IRequest<string>;

public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username é obrigatório.")
            .MinimumLength(3).WithMessage("Username deve ter no mínimo 3 caracteres.")
            .MaximumLength(50).WithMessage("Username deve ter no máximo 50 caracteres.")
            .Matches("^[a-zA-Z0-9_]+$").WithMessage("Username deve conter apenas letras, números e underscores.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email é obrigatório.")
            .EmailAddress().WithMessage("Email inválido.");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Nome completo é obrigatório.")
            .MaximumLength(150).WithMessage("Nome deve ter no máximo 150 caracteres.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Senha é obrigatória.")
            .MinimumLength(8).WithMessage("Senha deve ter no mínimo 8 caracteres.")
            .Matches("[A-Z]").WithMessage("Senha deve conter pelo menos uma letra maiúscula.")
            .Matches("[0-9]").WithMessage("Senha deve conter pelo menos um número.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Senha deve conter pelo menos um caractere especial.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password).WithMessage("As senhas não conferem.");

        RuleFor(x => x.SecretAnswers)
            .NotEmpty().WithMessage("A pergunta secreta é obrigatória.")
            .Must(a => a.Count == 1).WithMessage("Exatamente 1 pergunta secreta é necessária.");

        RuleForEach(x => x.SecretAnswers).ChildRules(answer =>
        {
            answer.RuleFor(a => a.Answer)
                .NotEmpty().WithMessage("Resposta secreta não pode ser vazia.")
                .MinimumLength(2).WithMessage("Resposta deve ter no mínimo 2 caracteres.");
        });
    }
}

public class RegisterUserCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtService jwtService
) : IRequestHandler<RegisterUserCommand, string>
{
    public async Task<string> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.ExistsAsync(request.Username, request.Email))
            throw new UnauthorizedException("Username ou email já cadastrado.");

        var user = new User
        {
            Id = Guid.NewGuid().ToString(),
            Username = request.Username,
            Email = request.Email.ToLowerInvariant(),
            FullName = request.FullName,
            PasswordHash = passwordHasher.Hash(request.Password),
            Role = "operator"
        };

        var secretAnswers = request.SecretAnswers.Select(a => new SecretAnswer
        {
            UserId = user.Id,
            QuestionId = a.QuestionId,
            AnswerHash = passwordHasher.Hash(a.Answer.Trim().ToLowerInvariant())
        });

        await userRepository.CreateAsync(user, secretAnswers);

        return jwtService.GenerateToken(user);
    }
}
