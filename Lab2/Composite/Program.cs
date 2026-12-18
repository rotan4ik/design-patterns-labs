var small = new Box(new Product("Кабель", 300m), new Product("Мышь", 900m));
var big = new Box(small, new Product("Клавиатура", 1800m));
var order = new Order(new Product("Блокнот", 250m), big);
Console.WriteLine($"Итого: {order.Total()} руб.");
if (order.Total() != 3250m) throw new Exception("Неверная цена заказа.");

interface IOrderItem { decimal Total(); }
sealed record Product(string Name, decimal Price) : IOrderItem { public decimal Total() => Price; }
sealed class Box(params IOrderItem[] contents) : IOrderItem
{
    private readonly IOrderItem[] _contents = contents.ToArray();
    public decimal Total() => _contents.Sum(item => item.Total());
}
sealed class Order(params IOrderItem[] items)
{
    private readonly IOrderItem[] _items = items.ToArray();
    public decimal Total() => _items.Sum(item => item.Total());
}
