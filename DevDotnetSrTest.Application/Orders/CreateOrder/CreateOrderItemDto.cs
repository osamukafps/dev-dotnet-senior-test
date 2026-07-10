namespace DevDotnetSrTest.Application.Orders.CreateOrder;

public sealed record CreateOrderItemDto(string ProductName, int Quantity, decimal UnitPrice);
