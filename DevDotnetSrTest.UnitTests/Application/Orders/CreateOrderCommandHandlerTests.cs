using DevDotnetSrTest.Application.Orders.CreateOrder;
using DevDotnetSrTest.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace DevDotnetSrTest.UnitTests.Application.Orders;

public sealed class CreateOrderCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithValidCommand_PersistsOrderAndReturnsResponse()
    {
        using var database = new SqliteTestDatabase();
        var handler = new CreateOrderCommandHandler(database.Context);
        var command = new CreateOrderCommand(
            Guid.NewGuid(),
            [
                new CreateOrderItemDto("Teclado", 2, 10m),
                new CreateOrderItemDto("Mousepad", 1, 5.5m)
            ]);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Pending", result.Value?.Status);
        Assert.Equal(25.5m, result.Value?.TotalAmount);
        Assert.Equal(2, result.Value?.Items.Count);

        var persistedOrder = await database.Context.Orders
            .Include(order => order.Items)
            .SingleAsync(order => order.Id == result.Value!.Id);

        Assert.Equal(OrderStatus.Pending, persistedOrder.Status);
        Assert.Equal(25.5m, persistedOrder.TotalAmount);
    }
}
