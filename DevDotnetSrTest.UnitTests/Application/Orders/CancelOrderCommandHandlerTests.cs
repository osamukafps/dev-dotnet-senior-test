using DevDotnetSrTest.Application.Orders.CancelOrder;
using DevDotnetSrTest.Domain.Common;
using DevDotnetSrTest.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace DevDotnetSrTest.UnitTests.Application.Orders;

public sealed class CancelOrderCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithUnknownOrderId_ReturnsNotFoundFailure()
    {
        using var database = new SqliteTestDatabase();
        var handler = new CancelOrderCommandHandler(database.Context);

        var result = await handler.Handle(new CancelOrderCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Order.NotFound", result.Error?.Code);
        Assert.Equal(ErrorType.NotFound, result.Error?.Type);
    }

    [Fact]
    public async Task Handle_WithPendingOrder_ReturnsSuccessAndPersistsCancelledStatus()
    {
        using var database = new SqliteTestDatabase();
        var order = CreateOrder();
        database.Context.Orders.Add(order);
        await database.Context.SaveChangesAsync(CancellationToken.None);
        var handler = new CancelOrderCommandHandler(database.Context);

        var result = await handler.Handle(new CancelOrderCommand(order.Id), CancellationToken.None);

        Assert.True(result.IsSuccess);

        var persistedOrder = await database.Context.Orders.SingleAsync(persisted => persisted.Id == order.Id);
        Assert.Equal(OrderStatus.Cancelled, persistedOrder.Status);
    }

    [Fact]
    public async Task Handle_WithNonPendingOrder_ReturnsNotCancellableFailure()
    {
        using var database = new SqliteTestDatabase();
        var order = CreateOrder();
        order.Cancel();
        database.Context.Orders.Add(order);
        await database.Context.SaveChangesAsync(CancellationToken.None);
        var handler = new CancelOrderCommandHandler(database.Context);

        var result = await handler.Handle(new CancelOrderCommand(order.Id), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Order.NotCancellable", result.Error?.Code);
        Assert.Equal(ErrorType.Conflict, result.Error?.Type);
    }

    private static Order CreateOrder()
    {
        var result = Order.Create(Guid.NewGuid(), [new NewOrderItem("Teclado", 1, 10m)]);

        return Assert.IsType<Order>(result.Value);
    }
}
