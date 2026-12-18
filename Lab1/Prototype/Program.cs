var catalog = new FigureCatalog();
var name = args.FirstOrDefault() ?? "T5";
try
{
    var figure = catalog.Create(name);
    var copy = figure.Clone();
    copy.Move(3, 2);
    var newFigure = catalog.Create(name);
    if (figure.Cells[0] == copy.Cells[0] || newFigure.Cells[0] != figure.Cells[0])
        throw new InvalidOperationException("Копия повлияла на оригинал.");
    Console.WriteLine($"{figure.Name}: {figure.Cells.Count} клеток, оригинал {figure.Cells[0]}, копия {copy.Cells[0]}.");
}
catch (ArgumentException error) { Console.Error.WriteLine(error.Message); Environment.ExitCode = 1; }

interface IPrototype<out T> { T Clone(); }

sealed class Figure(string name, IEnumerable<(int X, int Y)> cells) : IPrototype<Figure>
{
    private readonly List<(int X, int Y)> points = [.. cells];
    public string Name { get; } = name;
    public IReadOnlyList<(int X, int Y)> Cells => points.AsReadOnly();
    public Figure Clone() => new(Name, points);

    public void Move(int dx, int dy)
    {
        for (int i = 0; i < points.Count; i++)
        {
            var (x, y) = points[i];
            points[i] = (x + dx, y + dy);
        }
    }
}

sealed class FigureCatalog
{
    private readonly Dictionary<string, IPrototype<Figure>> figures = new(StringComparer.OrdinalIgnoreCase)
    {
        ["T"] = new Figure("T", [(0, 0), (1, 0), (2, 0), (1, 1)]),
        ["L"] = new Figure("L", [(0, 0), (0, 1), (0, 2), (1, 2)]),
        ["T5"] = new Figure("T5", [(0, 0), (1, 0), (2, 0), (1, 1), (1, 2)]),
        ["L5"] = new Figure("L5", [(0, 0), (0, 1), (0, 2), (0, 3), (1, 3)])
    };
    public Figure Create(string name) => figures.TryGetValue(name, out var prototype)
        ? prototype.Clone() : throw new ArgumentException("Выберите T, L, T5 или L5.");
}
