using DevDotnetSrTest.Application.Abstractions;
using DevDotnetSrTest.Application.Common;
using DevDotnetSrTest.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DevDotnetSrTest.Application.Orders.GetOrders;

public sealed class GetOrdersQueryHandler(IAppDbContext db)
    : IRequestHandler<GetOrdersQuery, Result<PagedResult<OrderSummaryResponse>>>
{
    public async Task<Result<PagedResult<OrderSummaryResponse>>> Handle(
        GetOrdersQuery request,
        CancellationToken cancellationToken)
    {
        var query = db.Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .OrderByDescending(order => order.CreatedAt);

        var total = await query.CountAsync(cancellationToken);
        var orders = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var items = orders.Select(order => order.ToSummaryResponse()).ToList();

        return Result.Success(new PagedResult<OrderSummaryResponse>(
            items,
            request.Page,
            request.PageSize,
            total));
    }
}
