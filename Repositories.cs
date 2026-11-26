using Microsoft.Data.SqlClient;
using static RepairShop.Ado.Db;

namespace RepairShop.Ado;

// Шаблон DAO: по одному класу на таблицю; усі запити параметризовані (захист від SQL-ін'єкцій).

public class ClientDao
{
    static Client Map(SqlDataReader r) => new(r.GetInt32(0), r.GetString(1), r.GetString(2),
        r.IsDBNull(3) ? null : r.GetString(3), r.GetDateTime(4));
    const string Cols = "ClientID, FullName, Phone, Email, RegisteredAt";

    public int Create(string fullName, string phone, string? email) =>
        Insert("INSERT INTO Clients (FullName, Phone, Email) OUTPUT INSERTED.ClientID VALUES (@n, @p, @e)",
            P("@n", fullName), P("@p", phone), P("@e", email));
    public List<Client> GetAll() => Query($"SELECT {Cols} FROM Clients ORDER BY ClientID", Map);
    public Client? GetById(int id) => Query($"SELECT {Cols} FROM Clients WHERE ClientID = @id", Map, P("@id", id)).FirstOrDefault();
    public int Update(int id, string fullName, string phone, string? email) =>
        Execute("UPDATE Clients SET FullName=@n, Phone=@p, Email=@e WHERE ClientID=@id",
            P("@n", fullName), P("@p", phone), P("@e", email), P("@id", id));
    public int Delete(int id) => Execute("DELETE FROM Clients WHERE ClientID=@id", P("@id", id));
}

public class MasterDao
{
    static Master Map(SqlDataReader r) => new(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3),
        r.GetDateTime(4), r.GetDecimal(5), r.GetBoolean(6));
    const string Cols = "MasterID, FullName, Specialization, Phone, HireDate, CommissionPct, IsActive";

    public int Create(string fullName, string spec, string phone, DateTime hired, decimal commission) =>
        Insert("INSERT INTO Masters (FullName, Specialization, Phone, HireDate, CommissionPct) OUTPUT INSERTED.MasterID VALUES (@n,@s,@p,@h,@c)",
            P("@n", fullName), P("@s", spec), P("@p", phone), P("@h", hired), P("@c", commission));
    public List<Master> GetAll() => Query($"SELECT {Cols} FROM Masters ORDER BY MasterID", Map);
    public Master? GetById(int id) => Query($"SELECT {Cols} FROM Masters WHERE MasterID=@id", Map, P("@id", id)).FirstOrDefault();
    public int Update(int id, decimal commission, bool isActive) =>
        Execute("UPDATE Masters SET CommissionPct=@c, IsActive=@a WHERE MasterID=@id", P("@c", commission), P("@a", isActive), P("@id", id));
    public int Delete(int id) => Execute("DELETE FROM Masters WHERE MasterID=@id", P("@id", id));
}

public class DeviceDao
{
    static Device Map(SqlDataReader r) => new(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetString(3), r.GetString(4), r.GetString(5));
    const string Cols = "DeviceID, ClientID, DeviceType, Brand, Model, SerialNumber";

    public int Create(int clientId, string type, string brand, string model, string serial) =>
        Insert("INSERT INTO Devices (ClientID, DeviceType, Brand, Model, SerialNumber) OUTPUT INSERTED.DeviceID VALUES (@c,@t,@b,@m,@s)",
            P("@c", clientId), P("@t", type), P("@b", brand), P("@m", model), P("@s", serial));
    public List<Device> GetAll() => Query($"SELECT {Cols} FROM Devices ORDER BY DeviceID", Map);
    public Device? GetById(int id) => Query($"SELECT {Cols} FROM Devices WHERE DeviceID=@id", Map, P("@id", id)).FirstOrDefault();
    public int Update(int id, string model) => Execute("UPDATE Devices SET Model=@m WHERE DeviceID=@id", P("@m", model), P("@id", id));
    public int Delete(int id) => Execute("DELETE FROM Devices WHERE DeviceID=@id", P("@id", id));
}

public class RepairOrderDao
{
    static RepairOrder Map(SqlDataReader r) => new(r.GetInt32(0), r.GetInt32(1), r.IsDBNull(2) ? null : r.GetInt32(2),
        r.GetDateTime(3), r.IsDBNull(4) ? null : r.GetDateTime(4), r.GetString(5), r.GetString(6), r.GetInt32(7));
    const string Cols = "OrderID, DeviceID, MasterID, ReceivedAt, CompletedAt, IssueDescription, Status, WarrantyDays";

    public int Create(int deviceId, int? masterId, string issue) =>
        Insert("INSERT INTO RepairOrders (DeviceID, MasterID, IssueDescription) OUTPUT INSERTED.OrderID VALUES (@d,@m,@i)",
            P("@d", deviceId), P("@m", masterId), P("@i", issue));
    public List<RepairOrder> GetAll() => Query($"SELECT {Cols} FROM RepairOrders ORDER BY OrderID", Map);
    public RepairOrder? GetById(int id) => Query($"SELECT {Cols} FROM RepairOrders WHERE OrderID=@id", Map, P("@id", id)).FirstOrDefault();
    public int UpdateStatus(int id, string status, DateTime? completedAt) =>
        Execute("UPDATE RepairOrders SET Status=@s, CompletedAt=@c WHERE OrderID=@id", P("@s", status), P("@c", completedAt), P("@id", id));
    public int Delete(int id) => Execute("DELETE FROM RepairOrders WHERE OrderID=@id", P("@id", id));
}

public class ServiceDao
{
    static Service Map(SqlDataReader r) => new(r.GetInt32(0), r.GetString(1), r.GetDecimal(2), r.GetInt32(3));
    const string Cols = "ServiceID, Name, BasePrice, DurationMinutes";

    public int Create(string name, decimal price, int minutes) =>
        Insert("INSERT INTO Services (Name, BasePrice, DurationMinutes) OUTPUT INSERTED.ServiceID VALUES (@n,@p,@d)",
            P("@n", name), P("@p", price), P("@d", minutes));
    public List<Service> GetAll() => Query($"SELECT {Cols} FROM Services ORDER BY ServiceID", Map);
    public Service? GetById(int id) => Query($"SELECT {Cols} FROM Services WHERE ServiceID=@id", Map, P("@id", id)).FirstOrDefault();
    public int Update(int id, decimal price) => Execute("UPDATE Services SET BasePrice=@p WHERE ServiceID=@id", P("@p", price), P("@id", id));
    public int Delete(int id) => Execute("DELETE FROM Services WHERE ServiceID=@id", P("@id", id));
}

public class PartDao
{
    static Part Map(SqlDataReader r) => new(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetDecimal(3), r.GetInt32(4));
    const string Cols = "PartID, Name, Article, Price, StockQty";

    public int Create(string name, string article, decimal price, int qty) =>
        Insert("INSERT INTO Parts (Name, Article, Price, StockQty) OUTPUT INSERTED.PartID VALUES (@n,@a,@p,@q)",
            P("@n", name), P("@a", article), P("@p", price), P("@q", qty));
    public List<Part> GetAll() => Query($"SELECT {Cols} FROM Parts ORDER BY PartID", Map);
    public Part? GetById(int id) => Query($"SELECT {Cols} FROM Parts WHERE PartID=@id", Map, P("@id", id)).FirstOrDefault();
    public int UpdateStock(int id, int qty) => Execute("UPDATE Parts SET StockQty=@q WHERE PartID=@id", P("@q", qty), P("@id", id));
    public int Delete(int id) => Execute("DELETE FROM Parts WHERE PartID=@id", P("@id", id));
}
