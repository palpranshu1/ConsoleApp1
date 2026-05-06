using System.Data;

public class OrderRepository
{
    private readonly IDbExecutor _db;

    public OrderRepository(IDbExecutor db)
    {
        _db = db;
    }

    public int CreateOrder()
    {
        string query = "INSERT INTO Orders DEFAULT VALUES; SELECT SCOPE_IDENTITY();";
        return Convert.ToInt32(_db.ExecuteScalar(query));
    }

    public void AddOrderItem(int orderId, OrderItem item)
    {
        string query = @"INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice)
                         VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice)";

        _db.ExecuteNonQuery(query,
            new SqlParameter("@OrderId", orderId),
            new SqlParameter("@ProductId", item.ProductId),
            new SqlParameter("@Quantity", item.Quantity),
            new SqlParameter("@UnitPrice", item.UnitPrice)
        );
    }

    public DataTable GetOrderSummary(int orderId)
    {
        string query = @"SELECT o.Id, SUM(oi.Quantity * oi.UnitPrice) AS Total
                         FROM Orders o
                         JOIN OrderItems oi ON o.Id = oi.OrderId
                         WHERE o.Id = @OrderId
                         GROUP BY o.Id";

        return _db.ExecuteQuery(query,
            new SqlParameter("@OrderId", orderId)
        );
    }
}