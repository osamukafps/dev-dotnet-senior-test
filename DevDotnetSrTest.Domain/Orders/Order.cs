using DevDotnetSrTest.Domain.Common;

namespace DevDotnetSrTest.Domain.Orders;

public sealed class Order
{
    private readonly List<OrderItem> _items = [];

    private Order()
    {
    }

    public Guid Id { get; private set; }

    public Guid CustomerId { get; private set; }

    public OrderStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

    public decimal TotalAmount => _items.Sum(item => item.LineTotal);

    public static Result<Order> Create(Guid customerId, IEnumerable<NewOrderItem> items)
    {
        if (customerId == Guid.Empty)
        {
            return Result.Failure<Order>(Error.Validation(
                "Order.CustomerRequired",
                "O cliente é obrigatório."));
        }

        if (items is null)
        {
            return Result.Failure<Order>(Error.Validation(
                "Order.MustHaveItems",
                "O pedido deve conter pelo menos um item."));
        }

        var itemList = items.ToList();
        if (itemList.Count == 0)
        {
            return Result.Failure<Order>(Error.Validation(
                "Order.MustHaveItems",
                "O pedido deve conter pelo menos um item."));
        }

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var item in itemList)
        {
            var itemResult = OrderItem.Create(order.Id, item.ProductName, item.Quantity, item.UnitPrice);
            if (itemResult.IsFailure)
            {
                return Result.Failure<Order>(itemResult.Error!);
            }

            order._items.Add(itemResult.Value!);
        }

        return Result.Success(order);
    }

    public Result Cancel()
    {
        if (Status != OrderStatus.Pending)
        {
            return Result.Failure(Error.Conflict(
                "Order.NotCancellable",
                "Apenas pedidos com status Pending podem ser cancelados."));
        }

        Status = OrderStatus.Cancelled;
        return Result.Success();
    }
}
