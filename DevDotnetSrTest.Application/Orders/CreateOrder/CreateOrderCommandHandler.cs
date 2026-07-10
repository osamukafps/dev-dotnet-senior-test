using DevDotnetSrTest.Application.Abstractions;
using DevDotnetSrTest.Domain.Common;
using DevDotnetSrTest.Domain.Orders;
using MediatR;

namespace DevDotnetSrTest.Application.Orders.CreateOrder;

public sealed class CreateOrderCommandHandler(IAppDbContext db)
    : IRequestHandler<CreateOrderCommand, Result<OrderResponse>>
{
    public async Task<Result<OrderResponse>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var items = request.Items.Select(item => new NewOrderItem(
            item.ProductName,
            item.Quantity,
            item.UnitPrice));

        var orderResult = Order.Create(request.CustomerId, items);
        if (orderResult.IsFailure)
        {
            return Result.Failure<OrderResponse>(orderResult.Error!);
        }

        var order = orderResult.Value!;
        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success(order.ToResponse());
    }
}
