using FluentValidation;

namespace DevDotnetSrTest.Application.Orders.CreateOrder;

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(command => command.CustomerId)
            .NotEmpty()
            .WithMessage("O cliente é obrigatório.");

        RuleFor(command => command.Items)
            .NotEmpty()
            .WithMessage("O pedido deve conter pelo menos um item.");

        RuleForEach(command => command.Items)
            .SetValidator(new CreateOrderItemDtoValidator());
    }
}
