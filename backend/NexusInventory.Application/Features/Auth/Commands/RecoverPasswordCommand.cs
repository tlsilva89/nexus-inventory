using FluentValidation;
using MediatR;
using NexusInventory.Application.Common.Exceptions;
using NexusInventory.Application.Common.Interfaces;
using NexusInventory.Application.DTOs.Auth;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Auth.Commands;

public record RecoverPasswordCommand(
    string Username,
    List<SecretAnswerDto> Answers,
    string NewPassword,
    string ConfirmPassword
) : IRequest<Unit>;

public class RecoverPasswordCommandValidator : AbstractValidator<RecoverPasswordCommand>
{
    public RecoverPasswordCommandValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Username é obrigatório.");

        RuleFor(x => x.Answers)
            .NotEmpty().WithMessage("A resposta secreta é obrigatória.")
            .Must(a => a.Count == 1).WithMessage("Informe exatamente 1 resposta.");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Nova senha é obrigatória.")
            .MinimumLength(8).WithMessage("Senha deve ter no mínimo 8 caracteres.")
            .Matches("[A-Z]").WithMessage("Senha deve conter pelo menos uma letra maiúscula.")
            .Matches("[0-9]").WithMessage("Senha deve conter pelo menos um número.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Senha deve conter pelo menos um caractere especial.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword).WithMessage("As senhas não conferem.");
    }
}

public class RecoverPasswordCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher
) : IRequestHandler<RecoverPasswordCommand, Unit>
{
    public async Task<Unit> Handle(RecoverPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByUsernameAsync(request.Username)
            ?? throw new NotFoundException("Usuário", request.Username);

        var storedAnswers = (await userRepository.GetAnswersByUserIdAsync(user.Id)).ToList();

        var allMatch = request.Answers.All(submitted =>
        {
            var stored = storedAnswers.FirstOrDefault(s => s.QuestionId == submitted.QuestionId);
            return stored is not null &&
                   passwordHasher.Verify(submitted.Answer.Trim().ToLowerInvariant(), stored.AnswerHash);
        });

        if (!allMatch)
            throw new UnauthorizedException("Respostas incorretas.");

        var newHash = passwordHasher.Hash(request.NewPassword);
        await userRepository.UpdatePasswordAsync(user.Id, newHash);

        return Unit.Value;
    }
}
