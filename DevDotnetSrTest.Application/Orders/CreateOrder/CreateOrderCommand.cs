using DevDotnetSrTest.Application.Orders;
using DevDotnetSrTest.Domain.Common;
using MediatR;

namespace DevDotnetSrTest.Application.Orders.CreateOrder;

public sealed record CreateOrderCommand(Guid CustomerId, IReadOnlyList<CreateOrderItemDto> Items)
    : IRequest<Result<OrderResponse>>;
