using System.Runtime.InteropServices;

string directory = Path.Combine(AppContext.BaseDirectory, "Data");
Directory.CreateDirectory(directory);
using var facade = new ShopGateway(directory);
var data = facade.GetOrder(42);
Console.WriteLine($"Заказ №{data.Id}: {data.Customer}, {data.Amount} руб.");
if (data != new OrderView(42, "Анна", 1250)) throw new Exception("Данные шлюза неверны.");

record OrderView(int Id, string Customer, int Amount);
sealed class ShopGateway : IDisposable
{
    private readonly CatalogContext _catalog;
    private readonly OrdersContext _orders;
    public ShopGateway(string directory)
    {
        _catalog = new CatalogContext(Path.Combine(directory, "customers.sqlite"));
        try { _orders = new OrdersContext(Path.Combine(directory, "orders.sqlite")); }
        catch { _catalog.Dispose(); throw; }
    }
    public OrderView GetOrder(int id)
    {
        var (customerId, amount) = _orders.Get(id);
        return new OrderView(id, _catalog.Name(customerId), amount);
    }
    public void Dispose() { _orders.Dispose(); _catalog.Dispose(); }
}
sealed class CatalogContext(string file) : DbContext(file, """
    CREATE TABLE IF NOT EXISTS Customers(Id INTEGER PRIMARY KEY, Name TEXT NOT NULL);
    INSERT OR IGNORE INTO Customers VALUES(1,'Анна');
    """)
{
    public string Name(int id) => Row($"SELECT Name FROM Customers WHERE Id={id}")[0];
}
sealed class OrdersContext(string file) : DbContext(file, """
    CREATE TABLE IF NOT EXISTS Orders(Id INTEGER PRIMARY KEY, CustomerId INTEGER NOT NULL, Amount INTEGER NOT NULL);
    INSERT OR IGNORE INTO Orders VALUES(42,1,1250);
    """)
{
    public (int CustomerId, int Amount) Get(int id)
    {
        string[] values = Row($"SELECT CustomerId,Amount FROM Orders WHERE Id={id}");
        return (int.Parse(values[0]), int.Parse(values[1]));
    }
}
// Windows 10/11 содержит встроенную библиотеку SQLite winsqlite3.
abstract class DbContext : IDisposable
{
    private IntPtr _db;
    protected DbContext(string path, string schema)
    {
        int status = Native.Open(path, out _db);
        if (status != 0) { Dispose(); throw new IOException($"SQLite open: {status}"); }
        try { Run(schema, null); }
        catch { Dispose(); throw; }
    }
    protected string[] Row(string sql)
    {
        string[]? result = null;
        Run(sql, (_, count, values, _) =>
        {
            result = Enumerable.Range(0, count)
                .Select(i => Marshal.PtrToStringUTF8(Marshal.ReadIntPtr(values, i * IntPtr.Size)) ?? "").ToArray();
            return 0;
        });
        return result ?? throw new KeyNotFoundException("Запись не найдена.");
    }
    private void Run(string sql, Native.Callback? callback)
    {
        int status = Native.Exec(_db, sql, callback, IntPtr.Zero, out IntPtr error);
        if (status == 0) return;
        try { throw new IOException(Marshal.PtrToStringUTF8(error) ?? $"SQLite: {status}"); }
        finally { if (error != IntPtr.Zero) Native.Free(error); }
    }
    public void Dispose()
    {
        if (_db == IntPtr.Zero) return;
        Native.Close(_db);
        _db = IntPtr.Zero;
    }
}
static class Native
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate int Callback(IntPtr data, int count, IntPtr values, IntPtr columns);
    [DllImport("winsqlite3.dll", EntryPoint="sqlite3_open", CallingConvention=CallingConvention.Cdecl)]
    internal static extern int Open([MarshalAs(UnmanagedType.LPUTF8Str)] string file, out IntPtr db);
    [DllImport("winsqlite3.dll", EntryPoint="sqlite3_exec", CallingConvention=CallingConvention.Cdecl)]
    internal static extern int Exec(IntPtr db, [MarshalAs(UnmanagedType.LPUTF8Str)] string sql,
        Callback? callback, IntPtr user, out IntPtr error);
    [DllImport("winsqlite3.dll", EntryPoint="sqlite3_close", CallingConvention=CallingConvention.Cdecl)]
    internal static extern int Close(IntPtr db);
    [DllImport("winsqlite3.dll", EntryPoint="sqlite3_free", CallingConvention=CallingConvention.Cdecl)]
    internal static extern void Free(IntPtr error);
}
