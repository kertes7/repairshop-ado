using static RepairShop.Ado.Db;

namespace RepairShop.Ado;

/// <summary>Аналітичні запити: з об'єднанням таблиць, з фільтрацією, з агрегатними функціями.</summary>
public static class Reports
{
    public record OrderRow(int OrderID, string Client, string Device, string? Master, string Status);
    public record MasterStat(string Master, int Orders, decimal Revenue);

    /// <summary>З об'єднанням таблиць: замовлення з клієнтом, пристроєм і майстром (INNER + LEFT JOIN).</summary>
    public static List<OrderRow> OrdersWithDetails() => Query(@"
        SELECT o.OrderID, c.FullName, d.Brand + N' ' + d.Model, m.FullName, o.Status
        FROM RepairOrders AS o
        JOIN Devices AS d ON d.DeviceID = o.DeviceID
        JOIN Clients AS c ON c.ClientID = d.ClientID
        LEFT JOIN Masters AS m ON m.MasterID = o.MasterID
        ORDER BY o.OrderID",
        r => new OrderRow(r.GetInt32(0), r.GetString(1), r.GetString(2), r.IsDBNull(3) ? null : r.GetString(3), r.GetString(4)));

    /// <summary>З фільтрацією: замовлення в заданому статусі, прийняті після заданої дати.</summary>
    public static List<(int OrderID, string Issue, DateTime ReceivedAt)> OrdersByStatus(string status, DateTime since) => Query(
        "SELECT OrderID, IssueDescription, ReceivedAt FROM RepairOrders WHERE Status = @s AND ReceivedAt >= @d ORDER BY ReceivedAt",
        r => (r.GetInt32(0), r.GetString(1), r.GetDateTime(2)), P("@s", status), P("@d", since));

    /// <summary>З агрегатними функціями: кількість замовлень і виручка по майстрах (за оплатами).</summary>
    public static List<MasterStat> RevenueByMaster() => Query(@"
        SELECT m.FullName, COUNT(DISTINCT o.OrderID) AS Orders, ISNULL(SUM(p.Amount), 0) AS Revenue
        FROM Masters AS m
        JOIN RepairOrders AS o ON o.MasterID = m.MasterID
        LEFT JOIN Payments AS p ON p.OrderID = o.OrderID
        GROUP BY m.FullName
        HAVING COUNT(DISTINCT o.OrderID) > 0
        ORDER BY Revenue DESC",
        r => new MasterStat(r.GetString(0), r.GetInt32(1), r.GetDecimal(2)));
}
