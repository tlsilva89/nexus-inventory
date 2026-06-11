using FluentValidation;
using MediatR;
using NexusInventory.Application.Common.Exceptions;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Inventory.Items.Commands;

public record UpdateItemCommand(
    string Id,
    string Name,
    string? Description,
    string Unit,
    decimal MinimumStock,
    string? Location,
    DateOnly? ExpirationDate,
    string? Notes
) : IRequest<Unit>;

public class UpdateItemCommandValidator : AbstractValidator<UpdateItemCommand>
{
    public UpdateItemCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MaximumLength(150).WithMessage("Nome deve ter no máximo 150 caracteres.");

        RuleFor(x => x.Unit)
            .NotEmpty().WithMessage("Unidade de medida é obrigatória.");

        RuleFor(x => x.MinimumStock)
            .GreaterThanOrEqualTo(0).WithMessage("Estoque mínimo não pode ser negativo.");
    }
}

public class UpdateItemCommandHandler(IInventoryRepository inventoryRepository)
    : IRequestHandler<UpdateItemCommand, Unit>
{
    public async Task<Unit> Handle(UpdateItemCommand request, CancellationToken cancellationToken)
    {
        var item = await inventoryRepository.GetByIdAsync(request.Id)
            ?? throw new NotFoundException("Item", request.Id);

        item.Name = request.Name;
        item.Description = request.Description;
        item.Unit = request.Unit;
        item.MinimumStock = request.MinimumStock;
        item.Location = request.Location;
        item.ExpirationDate = request.ExpirationDate;
        item.Notes = request.Notes;
        item.UpdatedAt = DateTime.UtcNow;

        await inventoryRepository.UpdateAsync(item);

        return Unit.Value;
    }
}
