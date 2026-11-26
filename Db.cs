using Microsoft.Data.SqlClient;

namespace RepairShop.Ado;

/// <summary>Мінімальна обгортка ADO.NET: з'єднання, виконання команд і читання результатів. ORM не використовується.</summary>
public static class Db
{
    public static string ConnectionString { get; set; } =
        "Server=(localdb)\\MSSQLLocalDB;Database=RepairShop;Integrated Security=true;TrustServerCertificate=true";

    public static SqlConnection Open()
    {
        var cn = new SqlConnection(ConnectionString);
        cn.Open();
        return cn;
    }

    /// <summary>INSERT/UPDATE/DELETE; повертає кількість змінених рядків.</summary>
    public static int Execute(string sql, params SqlParameter[] ps)
    {
        using var cn = Open();
        using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.AddRange(ps);
        return cmd.ExecuteNonQuery();
    }

    /// <summary>INSERT ... OUTPUT INSERTED.ID — повертає згенерований ключ.</summary>
    public static int Insert(string sqlWithOutput, params SqlParameter[] ps)
    {
        using var cn = Open();
        using var cmd = new SqlCommand(sqlWithOutput, cn);
        cmd.Parameters.AddRange(ps);
        return (int)cmd.ExecuteScalar()!;
    }

    public static List<T> Query<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] ps)
    {
        using var cn = Open();
        using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.AddRange(ps);
        using var rd = cmd.ExecuteReader();
        var list = new List<T>();
        while (rd.Read()) list.Add(map(rd));
        return list;
    }

    public static SqlParameter P(string name, object? value) => new(name, value ?? DBNull.Value);
}
