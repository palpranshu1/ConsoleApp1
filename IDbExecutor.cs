using System.Data;

public interface IDbExecutor
{
    int ExecuteNonQuery(string query, params SqlParameter[] parameters);
    object ExecuteScalar(string query, params SqlParameter[] parameters);

    DataTable ExecuteQuery(string query, params SqlParameter[] parameters);
}

