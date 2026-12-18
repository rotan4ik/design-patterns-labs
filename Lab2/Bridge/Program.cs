var console = new ConsoleSink();
var memory = new MemorySink();
new OrderLogger(console).OrderCreated(101);
new PaymentLogger(console).PaymentReceived(101);
new OrderLogger(memory).OrderCreated(101);
new PaymentLogger(memory).PaymentReceived(101);
foreach (string entry in memory.Entries) Console.WriteLine($"Из памяти: {entry}");
if (memory.Entries.Count != 2) throw new Exception("Логи не записаны.");

interface ILogSink { void Write(string entry); }
sealed class ConsoleSink : ILogSink { public void Write(string entry) => Console.WriteLine(entry); }
sealed class MemorySink : ILogSink
{
    public List<string> Entries { get; } = [];
    public void Write(string entry) => Entries.Add(entry);
}
interface ILogger { void Log(string message); }
// Вид журналирования и способ вывода меняются независимо.
abstract class ShopLogger(ILogSink sink) : ILogger
{
    protected abstract string Category { get; }
    public void Log(string message) => sink.Write($"[{Category}] {message}");
}
sealed class OrderLogger(ILogSink sink) : ShopLogger(sink)
{
    protected override string Category => "Заказы";
    public void OrderCreated(int id) => Log($"Создан заказ №{id}.");
}
sealed class PaymentLogger(ILogSink sink) : ShopLogger(sink)
{
    protected override string Category => "Оплата";
    public void PaymentReceived(int id) => Log($"Получена оплата заказа №{id}.");
}
