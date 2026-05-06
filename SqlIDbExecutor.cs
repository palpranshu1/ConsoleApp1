using System.Data;
using System.Data.SqlClient;

public class SqlDbExecutor : IDbExecutor
{
    private readonly string _connectionString;

    public SqlDbExecutor(string connectionString)
    {
        _connectionString = connectionString;
    }

    public int ExecuteNonQuery(string query, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(query, conn);

        cmd.Parameters.AddRange(parameters);

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    public object ExecuteScalar(string query, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(query, conn);

        cmd.Parameters.AddRange(parameters);

        conn.Open();
        return cmd.ExecuteScalar();
    }

    public DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(query, conn);

        cmd.Parameters.AddRange(parameters);

        using var adapter = new SqlDataAdapter(cmd);
        var table = new DataTable();
        adapter.Fill(table);

        return table;
    }
}