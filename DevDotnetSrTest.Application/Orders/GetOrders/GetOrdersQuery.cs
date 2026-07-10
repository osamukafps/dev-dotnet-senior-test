using DevDotnetSrTest.Application.Common;
using DevDotnetSrTest.Domain.Common;
using MediatR;

namespace DevDotnetSrTest.Application.Orders.GetOrders;

public sealed record GetOrdersQuery(int Page = 1, int PageSize = 10)
    : IRequest<Result<PagedResult<OrderSummaryResponse>>>;
