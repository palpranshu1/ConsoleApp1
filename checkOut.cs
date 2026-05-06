public class OrderService
{
    private readonly OrderRepository _repo;
    private readonly IDbExecutor _db;

    public OrderService(OrderRepository repo, IDbExecutor db)
    {
        _repo = repo;
        _db = db;
    }

    public int Checkout(Order order)
    {
        int orderId = _repo.CreateOrder();

        foreach (var item in order.Items)
        {
      
            string priceQuery = "SELECT Price FROM Products WHERE Id = @Id";

            var price = Convert.ToDecimal(_db.ExecuteScalar(priceQuery,
                new SqlParameter("@Id", item.ProductId)));

            item.SetPrice(price);

            _repo.AddOrderItem(orderId, item);

           
            string inventoryQuery = @"UPDATE Inventory 
                                      SET Quantity = Quantity - @Qty 
                                      WHERE ProductId = @ProductId";

            _db.ExecuteNonQuery(inventoryQuery,
                new SqlParameter("@Qty", item.Quantity),
                new SqlParameter("@ProductId", item.ProductId));
        }

        return orderId;
    }
}