using DevDotnetSrTest.Domain.Common;
using MediatR;

namespace DevDotnetSrTest.Application.Orders.CancelOrder;

public sealed record CancelOrderCommand(Guid OrderId) : IRequest<Result>;
