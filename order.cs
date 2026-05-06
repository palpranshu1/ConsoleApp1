public abstract class Order
{
    protected readonly List<OrderItem> _items = new List<OrderItem>();

    public int Id { get; protected set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public virtual void AddItem(int productId, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var existingItem = _items.FirstOrDefault(i => i.ProductId == productId);

        if (existingItem != null)
        {
            existingItem.Increase(quantity);
        }
        else
        {
            _items.Add(new OrderItem(productId, quantity));
        }
    }

    public virtual void RemoveItem(int productId)
    {
        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            _items.Remove(item);
        }
    }

    public virtual decimal GetTotal()
    {
        return _items.Sum(i => i.TotalPrice);
    }

    public abstract decimal ApplyPricingRules(decimal total);
}