using DevDotnetSrTest.Domain.Common;
using DevDotnetSrTest.Domain.Orders;

namespace DevDotnetSrTest.UnitTests.Orders;

public sealed class OrderTests
{
    [Fact]
    public void Create_WithNoItems_ReturnsMustHaveItemsFailure()
    {
        var result = Order.Create(Guid.NewGuid(), []);

        Assert.True(result.IsFailure);
        Assert.Equal("Order.MustHaveItems", result.Error?.Code);
        Assert.Equal(ErrorType.Validation, result.Error?.Type);
    }

    [Fact]
    public void Create_WithZeroQuantity_ReturnsItemQuantityInvalidFailure()
    {
        var result = Order.Create(Guid.NewGuid(), [new NewOrderItem("Teclado", 0, 10m)]);

        Assert.True(result.IsFailure);
        Assert.Equal("Order.ItemQuantityInvalid", result.Error?.Code);
        Assert.Equal(ErrorType.Validation, result.Error?.Type);
    }

    [Fact]
    public void Create_WithZeroUnitPrice_ReturnsItemPriceInvalidFailure()
    {
        var result = Order.Create(Guid.NewGuid(), [new NewOrderItem("Teclado", 1, 0m)]);

        Assert.True(result.IsFailure);
        Assert.Equal("Order.ItemPriceInvalid", result.Error?.Code);
        Assert.Equal(ErrorType.Validation, result.Error?.Type);
    }

    [Fact]
    public void Create_WithValidInput_ReturnsPendingOrderWithUtcCreatedAtAndItems()
    {
        var customerId = Guid.NewGuid();
        var items = new[]
        {
            new NewOrderItem("Teclado", 2, 10m),
            new NewOrderItem("Mouse", 1, 5.5m)
        };

        var result = Order.Create(customerId, items);

        Assert.True(result.IsSuccess);
        var order = Assert.IsType<Order>(result.Value);
        Assert.NotEqual(Guid.Empty, order.Id);
        Assert.Equal(customerId, order.CustomerId);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(DateTimeKind.Utc, order.CreatedAt.Kind);
        Assert.Equal(2, order.Items.Count);
        Assert.All(order.Items, item => Assert.Equal(order.Id, item.OrderId));
    }

    [Fact]
    public void TotalAmount_WithMultipleItems_ReturnsSumOfLineTotals()
    {
        var result = Order.Create(Guid.NewGuid(),
        [
            new NewOrderItem("Teclado", 2, 10m),
            new NewOrderItem("Mousepad", 1, 5.5m)
        ]);

        var order = Assert.IsType<Order>(result.Value);

        Assert.Equal(25.5m, order.TotalAmount);
    }

    [Fact]
    public void Cancel_WhenPending_ReturnsSuccessAndChangesStatusToCancelled()
    {
        var order = CreateValidOrder();

        var result = order.Cancel();

        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void Cancel_WhenNotPending_ReturnsNotCancellableFailure()
    {
        var order = CreateValidOrder();
        order.Cancel();

        var result = order.Cancel();

        Assert.True(result.IsFailure);
        Assert.Equal("Order.NotCancellable", result.Error?.Code);
        Assert.Equal(ErrorType.Conflict, result.Error?.Type);
    }

    private static Order CreateValidOrder()
    {
        var result = Order.Create(Guid.NewGuid(), [new NewOrderItem("Teclado", 1, 10m)]);

        return Assert.IsType<Order>(result.Value);
    }
}
