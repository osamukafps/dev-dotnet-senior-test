using DevDotnetSrTest.Application.Abstractions;
using DevDotnetSrTest.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DevDotnetSrTest.Application.Orders.GetOrderById;

public sealed class GetOrderByIdQueryHandler(IAppDbContext db)
    : IRequestHandler<GetOrderByIdQuery, Result<OrderResponse>>
{
    public async Task<Result<OrderResponse>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .FirstOrDefaultAsync(order => order.Id == request.OrderId, cancellationToken);

        if (order is null)
        {
            return Result.Failure<OrderResponse>(Error.NotFound("Order.NotFound", "Pedido não encontrado."));
        }

        return Result.Success(order.ToResponse());
    }
}
