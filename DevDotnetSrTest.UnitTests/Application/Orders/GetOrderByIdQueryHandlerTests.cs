using DevDotnetSrTest.Application.Orders.GetOrderById;
using DevDotnetSrTest.Domain.Common;
using DevDotnetSrTest.Domain.Orders;

namespace DevDotnetSrTest.UnitTests.Application.Orders;

public sealed class GetOrderByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_WithUnknownOrderId_ReturnsNotFoundFailure()
    {
        using var database = new SqliteTestDatabase();
        var handler = new GetOrderByIdQueryHandler(database.Context);

        var result = await handler.Handle(new GetOrderByIdQuery(Guid.NewGuid()), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Order.NotFound", result.Error?.Code);
        Assert.Equal(ErrorType.NotFound, result.Error?.Type);
    }

    [Fact]
    public async Task Handle_WithExistingOrder_ReturnsCompleteResponse()
    {
        using var database = new SqliteTestDatabase();
        var order = CreateOrder();
        database.Context.Orders.Add(order);
        await database.Context.SaveChangesAsync(CancellationToken.None);
        var handler = new GetOrderByIdQueryHandler(database.Context);

        var result = await handler.Handle(new GetOrderByIdQuery(order.Id), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(order.Id, result.Value?.Id);
        Assert.Equal(order.CustomerId, result.Value?.CustomerId);
        Assert.Equal("Pending", result.Value?.Status);
        Assert.Equal(25.5m, result.Value?.TotalAmount);
        Assert.Equal(2, result.Value?.Items.Count);
    }

    private static Order CreateOrder()
    {
        var result = Order.Create(Guid.NewGuid(),
        [
            new NewOrderItem("Teclado", 2, 10m),
            new NewOrderItem("Mousepad", 1, 5.5m)
        ]);

        return Assert.IsType<Order>(result.Value);
    }
}
