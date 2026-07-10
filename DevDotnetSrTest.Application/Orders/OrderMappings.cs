using DevDotnetSrTest.Domain.Orders;

namespace DevDotnetSrTest.Application.Orders;

internal static class OrderMappings
{
    internal static OrderResponse ToResponse(this Order order) => new(
        order.Id,
        order.CustomerId,
        order.Status.ToString(),
        order.CreatedAt,
        order.TotalAmount,
        order.Items.Select(item => item.ToResponse()).ToList());

    internal static OrderSummaryResponse ToSummaryResponse(this Order order) => new(
        order.Id,
        order.CustomerId,
        order.Status.ToString(),
        order.CreatedAt,
        order.TotalAmount,
        order.Items.Count);

    private static OrderItemResponse ToResponse(this OrderItem item) => new(
        item.Id,
        item.ProductName,
        item.Quantity,
        item.UnitPrice,
        item.LineTotal);
}
