namespace DevDotnetSrTest.Application.Orders;

public sealed record OrderSummaryResponse(
    Guid Id,
    Guid CustomerId,
    string Status,
    DateTime CreatedAt,
    decimal TotalAmount,
    int ItemCount);
