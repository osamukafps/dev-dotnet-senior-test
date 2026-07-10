using DevDotnetSrTest.Application.Abstractions;
using DevDotnetSrTest.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DevDotnetSrTest.Application.Orders.CancelOrder;

public sealed class CancelOrderCommandHandler(IAppDbContext db) : IRequestHandler<CancelOrderCommand, Result>
{
    public async Task<Result> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await db.Orders.FirstOrDefaultAsync(order => order.Id == request.OrderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure(Error.NotFound("Order.NotFound", "Pedido não encontrado."));
        }

        var result = order.Cancel();
        if (result.IsFailure)
        {
            return result;
        }

        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
