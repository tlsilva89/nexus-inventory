using FluentValidation;
using FluentValidation.Results;
using MediatR;
using NexusInventory.Application.Common.Exceptions;
using NexusInventory.Application.DTOs.Inventory;
using NexusInventory.Domain.Entities;
using NexusInventory.Domain.Enums;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Inventory.Movements.Commands;

public record RegisterExitCommand(
    string Reason,
    string? ReferenceCode,
    string? Notes,
    List<MovementItemRequest> Items,
    string PerformedBy
) : IRequest<string>;

public class RegisterExitCommandValidator : AbstractValidator<RegisterExitCommand>
{
    public RegisterExitCommandValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Motivo é obrigatório.")
            .Must(r => MovementReason.ExitReasons.Contains(r))
            .WithMessage($"Motivo inválido para saída. Use: {string.Join(", ", MovementReason.ExitReasons)}");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Pelo menos um item é necessário.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ItemId).NotEmpty().WithMessage("ItemId é obrigatório.");
            item.RuleFor(i => i.Quantity).GreaterThan(0).WithMessage("Quantidade deve ser maior que zero.");
        });
    }
}

public class RegisterExitCommandHandler(
    IMovementRepository movementRepository,
    IInventoryRepository inventoryRepository
) : IRequestHandler<RegisterExitCommand, string>
{
    public async Task<string> Handle(RegisterExitCommand request, CancellationToken cancellationToken)
    {
        var failures = new List<ValidationFailure>();

        foreach (var itemReq in request.Items)
        {
            var item = await inventoryRepository.GetByIdAsync(itemReq.ItemId)
                ?? throw new NotFoundException("Item", itemReq.ItemId);

            if (!item.IsActive)
                failures.Add(new ValidationFailure("ItemId", $"Item '{item.Name}' está inativo."));

            if (item.Quantity < itemReq.Quantity)
                failures.Add(new ValidationFailure("Quantity",
                    $"Estoque insuficiente para '{item.Name}'. Disponível: {item.Quantity} {item.Unit}."));

            if (request.Reason == MovementReason.Loan && item.Category != ItemCategory.Tool)
                failures.Add(new ValidationFailure("Reason",
                    $"Empréstimo aplicável apenas a ferramentas (TOOL). '{item.Name}' é {item.Category}."));

            if (request.Reason == MovementReason.Loan && string.IsNullOrWhiteSpace(itemReq.BorrowerName))
                failures.Add(new ValidationFailure("BorrowerName",
                    $"Nome do tomador é obrigatório para empréstimo do item '{item.Name}'."));
        }

        if (failures.Count > 0)
            throw new Common.Exceptions.ValidationException(failures);

        var movement = new InventoryMovement
        {
            Id = Guid.NewGuid().ToString(),
            MovementType = MovementType.Exit,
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
                BorrowerName = i.BorrowerName,
                ExpectedReturnAt = i.ExpectedReturnAt,
                Notes = i.Notes
            }).ToList()
        };

        var movementId = await movementRepository.CreateAsync(movement);

        foreach (var itemReq in request.Items)
            await inventoryRepository.UpdateQuantityAsync(itemReq.ItemId, -itemReq.Quantity);

        return movementId;
    }
}
