using FluentValidation;
using MediatR;
using NexusInventory.Application.DTOs.Inventory;
using NexusInventory.Domain.Entities;
using NexusInventory.Domain.Enums;
using NexusInventory.Domain.Interfaces;
using AppValidationException = NexusInventory.Application.Common.Exceptions.ValidationException;
using AppNotFoundException    = NexusInventory.Application.Common.Exceptions.NotFoundException;

namespace NexusInventory.Application.Features.Inventory.Movements.Commands;

public record RegisterEntryCommand(
    string Reason,
    string? ReferenceCode,
    string? Notes,
    List<MovementItemRequest> Items,
    string PerformedBy
) : IRequest<string>;

public class RegisterEntryCommandValidator : AbstractValidator<RegisterEntryCommand>
{
    public RegisterEntryCommandValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Motivo é obrigatório.")
            .Must(r => MovementReason.EntryReasons.Contains(r))
            .WithMessage($"Motivo inválido para entrada. Use: {string.Join(", ", MovementReason.EntryReasons)}");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Pelo menos um item é necessário.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ItemId).NotEmpty().WithMessage("ItemId é obrigatório.");
            item.RuleFor(i => i.Quantity).GreaterThan(0).WithMessage("Quantidade deve ser maior que zero.");
        });
    }
}

public class RegisterEntryCommandHandler(
    IMovementRepository movementRepository,
    IInventoryRepository inventoryRepository
) : IRequestHandler<RegisterEntryCommand, string>
{
    public async Task<string> Handle(RegisterEntryCommand request, CancellationToken cancellationToken)
    {
        foreach (var itemReq in request.Items)
        {
            var item = await inventoryRepository.GetByIdAsync(itemReq.ItemId)
                ?? throw new AppNotFoundException("Item", itemReq.ItemId);

            if (!item.IsActive)
                throw new AppValidationException([new("ItemId", $"Item '{item.Name}' está inativo.")]);
        }

        var movement = new InventoryMovement
        {
            Id = Guid.NewGuid().ToString(),
            MovementType = MovementType.Entry,
            Reason = request.Reason,
            ReferenceCode = request.ReferenceCode,
            Notes = request.Notes,
            PerformedBy = request.PerformedBy,
            PerformedAt = DateTime.UtcNow,
            Items = request.Items.Select(i => new MovementItem
            {
                MovementId = string.Empty,
                ItemId = i.ItemId,
                Quantity = i.Quantity,
                UnitCost = i.UnitCost,
                Notes = i.Notes
            }).ToList()
        };

        var movementId = await movementRepository.CreateAsync(movement);

        foreach (var itemReq in request.Items)
            await inventoryRepository.UpdateQuantityAsync(itemReq.ItemId, itemReq.Quantity);

        return movementId;
    }
}
