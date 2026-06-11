using FluentValidation;
using MediatR;
using NexusInventory.Application.Common.Exceptions;
using NexusInventory.Application.Common.Interfaces;
using NexusInventory.Application.DTOs.Auth;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Auth.Commands;

public record LoginCommand(string Username, string Password) : IRequest<LoginResponse>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Username é obrigatório.");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Senha é obrigatória.");
    }
}

public class LoginCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtService jwtService
) : IRequestHandler<LoginCommand, LoginResponse>
{
    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByUsernameAsync(request.Username)
            ?? throw new UnauthorizedException("Credenciais inválidas.");

        if (!user.IsActive)
            throw new UnauthorizedException("Conta inativa. Contate o administrador.");

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Credenciais inválidas.");

        var token = jwtService.GenerateToken(user);

        return new LoginResponse(token, user.Id, user.Username, user.FullName, user.Role);
    }
}
