var order = new Order(22, 2m);
DeliverySystem[] methods = [new CourierDelivery(), new PostalDelivery(), new PickupDelivery()];
foreach (var method in methods) Console.WriteLine($"{method.Name}: {method.CalculateCost(order)} руб., до {method.Days} дн.");
var service = new ExpressDeliveryDecorator(methods[0], new ExpressDeliverySystem(new StubCourierApi()));
Console.WriteLine($"{service.Name}: {service.CalculateCost(order)} руб., до {service.Days} дн.");
Console.WriteLine(service.TrackExpress(order));
if (service.Days != 2 || service.CalculateCost(order) != 590m) throw new Exception("Неверный экспресс-тариф.");

sealed record Order(int Id, decimal WeightKg);
abstract class DeliverySystem
{
    public abstract string Name { get; }
    public abstract int Days { get; }
    public abstract decimal CalculateCost(Order order);
}
sealed class CourierDelivery : DeliverySystem
{
    public override string Name => "Курьер"; public override int Days => 5;
    public override decimal CalculateCost(Order order) => 300m + order.WeightKg * 35m;
}
sealed class PostalDelivery : DeliverySystem
{
    public override string Name => "Почта"; public override int Days => 8;
    public override decimal CalculateCost(Order order) => 150m + order.WeightKg * 25m;
}
sealed class PickupDelivery : DeliverySystem
{
    public override string Name => "Самовывоз"; public override int Days => 1;
    public override decimal CalculateCost(Order order) => 0m;
}
interface ICourierApi { decimal ExpressFee(Order order); string Track(int id); }
sealed class StubCourierApi : ICourierApi
{
    public decimal ExpressFee(Order order) => 180m + order.WeightKg * 20m;
    public string Track(int id) => $"Тестовый статус заказа №{id}: принят курьером";
}
sealed class ExpressDeliverySystem(ICourierApi api) : DeliverySystem
{
    public override string Name => "Экспресс"; public override int Days => 2;
    public override decimal CalculateCost(Order order) => api.ExpressFee(order);
    public string Track(Order order) => api.Track(order.Id);
}
sealed class ExpressDeliveryDecorator(DeliverySystem original, ExpressDeliverySystem express) : DeliverySystem
{
    public override string Name => $"{original.Name} + {express.Name}";
    public override int Days => Math.Min(original.Days, express.Days);
    public override decimal CalculateCost(Order order) => original.CalculateCost(order) + express.CalculateCost(order);
    public string TrackExpress(Order order) => express.Track(order);
}
