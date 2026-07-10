using DevDotnetSrTest.Domain.Common;
using MediatR;

namespace DevDotnetSrTest.Application.Orders.GetOrderById;

public sealed record GetOrderByIdQuery(Guid OrderId) : IRequest<Result<OrderResponse>>;
