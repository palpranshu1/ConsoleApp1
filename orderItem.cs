public class OrderItem
{
    public int ProductId { get; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    public decimal TotalPrice => Quantity * UnitPrice;

    public OrderItem(int productId, int quantity)
    {
        ProductId = productId;
        Quantity = quantity;
    }

    public void SetPrice(decimal price)
    {
        UnitPrice = price;
    }

    public void Increase(int qty)
    {
        if (qty <= 0)
            throw new ArgumentException("Invalid quantity");

        Quantity += qty;
    }
}