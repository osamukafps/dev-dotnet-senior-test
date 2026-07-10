using DevDotnetSrTest.Domain.Common;

namespace DevDotnetSrTest.Domain.Orders;

public sealed class OrderItem
{
    private OrderItem()
    {
        ProductName = string.Empty;
    }

    private OrderItem(Guid orderId, string productName, int quantity, decimal unitPrice)
    {
        Id = Guid.NewGuid();
        OrderId = orderId;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public Guid Id { get; private set; }

    public Guid OrderId { get; private set; }

    public string ProductName { get; private set; }

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    public decimal LineTotal => UnitPrice * Quantity;

    internal static Result<OrderItem> Create(Guid orderId, string productName, int quantity, decimal unitPrice)
    {
        if (string.IsNullOrWhiteSpace(productName))
        {
            return Result.Failure<OrderItem>(Error.Validation(
                "Order.ItemNameRequired",
                "O nome do produto é obrigatório."));
        }

        if (quantity <= 0)
        {
            return Result.Failure<OrderItem>(Error.Validation(
                "Order.ItemQuantityInvalid",
                "A quantidade deve ser maior que zero."));
        }

        if (unitPrice <= 0)
        {
            return Result.Failure<OrderItem>(Error.Validation(
                "Order.ItemPriceInvalid",
                "O preço unitário deve ser maior que zero."));
        }

        return Result.Success(new OrderItem(orderId, productName, quantity, unitPrice));
    }
}
