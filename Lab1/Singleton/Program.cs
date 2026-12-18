var first = Building.Instance;
var second = Building.Instance;
var elevator = first.Elevator;
if (!ReferenceEquals(first, second) || !ReferenceEquals(elevator, second.Elevator))
    throw new InvalidOperationException("Обнаружен лишний экземпляр.");
foreach (var floor in first.Floors)
    Console.WriteLine($"Этаж {floor.Number}: {string.Join(", ", floor.Rooms.Select(r => r.Name))}");
elevator.CloseDoor();
elevator.MoveTo(3);
elevator.OpenDoor();
Console.WriteLine($"Общее здание: {ReferenceEquals(first, second)}. Общий лифт: {ReferenceEquals(elevator, second.Elevator)}.");
Console.WriteLine($"Лифт на этаже {second.Elevator.CurrentFloor}; двери открыты: {elevator.IsDoorOpen}.");

sealed record Room(string Name);
sealed record Floor(int Number, IReadOnlyList<Room> Rooms);

sealed class Building
{
    private static readonly Lazy<Building> Singleton = new(() => new Building());
    public static Building Instance => Singleton.Value;

    public IReadOnlyList<Floor> Floors { get; } = Array.AsReadOnly(new Floor[]
    {
        new(1, Array.AsReadOnly(new Room[] { new("Вестибюль"), new("Пост охраны") })),
        new(2, Array.AsReadOnly(new Room[] { new("Кабинет 201"), new("Кабинет 202") })),
        new(3, Array.AsReadOnly(new Room[] { new("Конференц-зал"), new("Архив") }))
    });
    public Lift Elevator { get; } = Lift.Instance;
    private Building() { }

    public sealed class Lift
    {
        internal static Lift Instance { get; } = new();
        private Lift() { }
        public int CurrentFloor { get; private set; } = 1;
        public bool IsDoorOpen { get; private set; }
        public void CloseDoor() => IsDoorOpen = false;
        public void OpenDoor() => IsDoorOpen = true;
        public void MoveTo(int floor)
        {
            if (IsDoorOpen) throw new InvalidOperationException("Сначала закройте двери.");
            if (!Building.Instance.Floors.Any(f => f.Number == floor))
                throw new ArgumentOutOfRangeException(nameof(floor), "Нет такого этажа.");
            CurrentFloor = floor;
        }
    }
}
