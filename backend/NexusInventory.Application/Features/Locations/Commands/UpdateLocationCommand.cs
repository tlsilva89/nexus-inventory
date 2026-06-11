using FluentValidation;
using MediatR;
using NexusInventory.Application.Common.Exceptions;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Locations.Commands;

public record UpdateLocationCommand(
    string  Id,
    string  Name,
    string? Code,
    string? Type,
    string? Description
) : IRequest;

public class UpdateLocationCommandValidator : AbstractValidator<UpdateLocationCommand>
{
    public UpdateLocationCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MaximumLength(100).WithMessage("Nome deve ter no máximo 100 caracteres.");

        RuleFor(x => x.Code)
            .MaximumLength(20).WithMessage("Código deve ter no máximo 20 caracteres.")
            .When(x => x.Code is not null);
    }
}

public class UpdateLocationCommandHandler(ILocationRepository repo)
    : IRequestHandler<UpdateLocationCommand>
{
    public async Task Handle(UpdateLocationCommand request, CancellationToken cancellationToken)
    {
        var location = await repo.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Domain.Entities.Location), request.Id);

        location.Name        = request.Name.Trim();
        location.Code        = request.Code?.Trim().ToUpperInvariant();
        location.Type        = request.Type?.Trim();
        location.Description = request.Description?.Trim();

        await repo.UpdateAsync(location);
    }
}
