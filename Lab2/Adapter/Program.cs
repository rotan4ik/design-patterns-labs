IRoad road = new Road("Лесная дорога");
Transport car = new Car("Лада");
var donkey = new Donkey("Гоша");
donkey.Eat();
Transport adapted = new Saddle(donkey);
car.Drive(road);
adapted.Drive(road);

// Структурно пример адекватен: седло оборачивает осла и предоставляет интерфейс
// транспорта, не меняя класс осла. Предметно он условен: адаптер не превращает
// кормление в езду, а добавляет способ использовать животное как транспорт.

interface IRoad { string Name { get; } }
sealed record Road(string Name) : IRoad;
abstract class Transport { public abstract void Drive(IRoad road); }
sealed class Car(string model) : Transport
{
    public override void Drive(IRoad road) => Console.WriteLine($"{model} едет: {road.Name}");
}
sealed class Donkey(string name)
{
    public string Name { get; } = name;
    public void Eat() => Console.WriteLine($"{Name} ест сено.");
}
sealed class Saddle(Donkey donkey) : Transport
{
    public override void Drive(IRoad road) =>
        Console.WriteLine($"{donkey.Name} в седле везёт всадника: {road.Name}");
}
