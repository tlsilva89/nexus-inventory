using FluentValidation;
using MediatR;
using NexusInventory.Domain.Entities;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Locations.Commands;

public record CreateLocationCommand(
    string  Name,
    string? Code,
    string? Type,
    string? Description
) : IRequest<string>;

public class CreateLocationCommandValidator : AbstractValidator<CreateLocationCommand>
{
    public CreateLocationCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MaximumLength(100).WithMessage("Nome deve ter no máximo 100 caracteres.");

        RuleFor(x => x.Code)
            .MaximumLength(20).WithMessage("Código deve ter no máximo 20 caracteres.")
            .When(x => x.Code is not null);
    }
}

public class CreateLocationCommandHandler(ILocationRepository repo)
    : IRequestHandler<CreateLocationCommand, string>
{
    public async Task<string> Handle(CreateLocationCommand request, CancellationToken cancellationToken)
    {
        var location = new Location
        {
            Id          = Guid.NewGuid().ToString(),
            Name        = request.Name.Trim(),
            Code        = request.Code?.Trim().ToUpperInvariant(),
            Type        = request.Type?.Trim(),
            Description = request.Description?.Trim(),
        };
        return await repo.CreateAsync(location);
    }
}
