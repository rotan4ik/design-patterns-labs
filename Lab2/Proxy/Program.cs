using System.Reflection;

// Пример для учебного проекта: встроенный System.Reflection.DispatchProxy
// создаёт реализацию интерфейса, перехватывающую вызовы к реальному объекту.
var real = new CatalogService();
var service = DispatchProxy.Create<ICatalogService, LoggingProxy>();
((LoggingProxy)service).Target = real;
if (service.GetName(7) != "Мышь" || real.CallCount != 1)
    throw new Exception("Прокси не передал вызов.");

public interface ICatalogService { string GetName(int id); }
public sealed class CatalogService : ICatalogService
{
    public int CallCount { get; private set; }
    public string GetName(int id)
    {
        CallCount++;
        return id == 7 ? "Мышь" : throw new KeyNotFoundException();
    }
}
public class LoggingProxy : DispatchProxy
{
    public ICatalogService? Target { get; set; }
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        if (method is null || Target is null) throw new InvalidOperationException("Прокси не настроен.");
        Console.WriteLine($"Прокси: {method.Name}");
        try { return method.Invoke(Target, args); }
        catch (TargetInvocationException e) when (e.InnerException is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }
}
