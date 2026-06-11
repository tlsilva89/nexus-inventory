using FluentValidation;
using MediatR;
using NexusInventory.Application.DTOs.Inventory;
using NexusInventory.Domain.Entities;
using NexusInventory.Domain.Enums;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Inventory.Items.Commands;

public record CreateItemCommand(
    string Name,
    string? Description,
    string Category,
    string Unit,
    decimal Quantity,
    decimal MinimumStock,
    string? Location,
    DateOnly? ExpirationDate,
    string? Notes,
    string CreatedBy
) : IRequest<string>;

public class CreateItemCommandValidator : AbstractValidator<CreateItemCommand>
{
    public CreateItemCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MaximumLength(150).WithMessage("Nome deve ter no máximo 150 caracteres.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Categoria é obrigatória.")
            .Must(ItemCategory.IsValid).WithMessage($"Categoria inválida. Use: {string.Join(", ", ItemCategory.All)}");

        RuleFor(x => x.Unit)
            .NotEmpty().WithMessage("Unidade de medida é obrigatória.")
            .MaximumLength(20).WithMessage("Unidade deve ter no máximo 20 caracteres.");

        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(0).WithMessage("Quantidade não pode ser negativa.");

        RuleFor(x => x.MinimumStock)
            .GreaterThanOrEqualTo(0).WithMessage("Estoque mínimo não pode ser negativo.");

        RuleFor(x => x.ExpirationDate)
            .NotNull().WithMessage("Data de validade é obrigatória para produtos químicos.")
            .Must(d => d > DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Data de validade deve ser uma data futura.")
            .When(x => x.Category.ToUpperInvariant() == "CHEMICAL");
    }
}

public class CreateItemCommandHandler(IInventoryRepository inventoryRepository)
    : IRequestHandler<CreateItemCommand, string>
{
    public async Task<string> Handle(CreateItemCommand request, CancellationToken cancellationToken)
    {
        var item = new InventoryItem
        {
            Id = Guid.NewGuid().ToString(),
            Name = request.Name,
            Description = request.Description,
            Category = request.Category.ToUpperInvariant(),
            Unit = request.Unit,
            Quantity = request.Quantity,
            MinimumStock = request.MinimumStock,
            Location = request.Location,
            ExpirationDate = request.ExpirationDate,
            Notes = request.Notes,
            CreatedBy = request.CreatedBy
        };

        return await inventoryRepository.CreateAsync(item);
    }
}
