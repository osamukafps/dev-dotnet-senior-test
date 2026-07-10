using FluentValidation;

namespace DevDotnetSrTest.Application.Orders.GetOrderById;

public sealed class GetOrderByIdQueryValidator : AbstractValidator<GetOrderByIdQuery>
{
    public GetOrderByIdQueryValidator()
    {
        RuleFor(query => query.OrderId)
            .NotEmpty()
            .WithMessage("O identificador do pedido é obrigatório.");
    }
}
