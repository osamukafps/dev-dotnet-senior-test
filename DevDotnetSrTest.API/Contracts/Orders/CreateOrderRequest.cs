using DevDotnetSrTest.Application.Orders.CreateOrder;

namespace DevDotnetSrTest.API.Contracts.Orders;

public sealed record CreateOrderRequest(Guid CustomerId, IReadOnlyList<CreateOrderItemDto> Items);
