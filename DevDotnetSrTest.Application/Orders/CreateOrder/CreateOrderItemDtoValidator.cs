using FluentValidation;

namespace DevDotnetSrTest.Application.Orders.CreateOrder;

public sealed class CreateOrderItemDtoValidator : AbstractValidator<CreateOrderItemDto>
{
    public CreateOrderItemDtoValidator()
    {
        RuleFor(item => item.ProductName)
            .NotEmpty()
            .WithMessage("O nome do produto é obrigatório.")
            .MaximumLength(200)
            .WithMessage("O nome do produto deve ter no máximo 200 caracteres.");

        RuleFor(item => item.Quantity)
            .GreaterThan(0)
            .WithMessage("A quantidade deve ser maior que zero.");

        RuleFor(item => item.UnitPrice)
            .GreaterThan(0)
            .WithMessage("O preço unitário deve ser maior que zero.");
    }
}
