using DevDotnetSrTest.Application.Orders.GetOrders;
using DevDotnetSrTest.Domain.Orders;

namespace DevDotnetSrTest.UnitTests.Application.Orders;

public sealed class GetOrdersQueryHandlerTests
{
    [Fact]
    public async Task Handle_WithOrders_ReturnsPagedResult()
    {
        using var database = new SqliteTestDatabase();
        database.Context.Orders.Add(CreateOrder("Produto A", 1, 10m));
        database.Context.Orders.Add(CreateOrder("Produto B", 2, 5m));
        database.Context.Orders.Add(CreateOrder("Produto C", 3, 2m));
        await database.Context.SaveChangesAsync(CancellationToken.None);
        var handler = new GetOrdersQueryHandler(database.Context);

        var result = await handler.Handle(new GetOrdersQuery(Page: 2, PageSize: 2), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(3, result.Value?.TotalCount);
        Assert.Equal(2, result.Value?.Page);
        Assert.Equal(2, result.Value?.PageSize);
        Assert.Equal(2, result.Value?.TotalPages);
        Assert.Single(result.Value!.Items);
        Assert.Equal(1, result.Value.Items[0].ItemCount);
    }

    private static Order CreateOrder(string productName, int quantity, decimal unitPrice)
    {
        var result = Order.Create(Guid.NewGuid(), [new NewOrderItem(productName, quantity, unitPrice)]);

        return Assert.IsType<Order>(result.Value);
    }
}
