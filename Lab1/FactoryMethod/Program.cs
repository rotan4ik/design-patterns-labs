FigureCreator creator = args.Contains("--large") ? new LargeFigureCreator() : new StandardFigureCreator();
var choice = args.FirstOrDefault(x => !x.StartsWith("--", StringComparison.Ordinal)) ?? new[] { "T", "L", "I" }[Random.Shared.Next(3)];
try
{
    var figure = creator.Select(choice);
    Console.WriteLine($"Фигура {figure.Name}, клеток: {figure.Cells.Count}.");
    var copy = figure.Copy();
    copy.Cells[0] = (99, 99);
    if (copy.Cells[0] == figure.Cells[0]) throw new InvalidOperationException("Клетки копируются независимо.");
}
catch (ArgumentException error) { Console.Error.WriteLine(error.Message); Environment.ExitCode = 1; }

sealed record Figure(string Name, List<(int X, int Y)> Cells)
{
    public Figure Copy() => new(Name, [.. Cells]);
}
abstract class FigureCreator
{
    public Figure Select(string name)
    {
        name = name.ToUpperInvariant();
        if (name is not ("T" or "L" or "I")) throw new ArgumentException("Выберите T, L или I.");
        return CreateFigure(name);
    }
    protected abstract Figure CreateFigure(string name);
}
sealed class StandardFigureCreator : FigureCreator
{
    protected override Figure CreateFigure(string name) => new(name, name switch
    {
        "T" => [(0, 0), (1, 0), (2, 0), (1, 1)],
        "L" => [(0, 0), (0, 1), (0, 2), (1, 2)],
        _ => [(0, 0), (1, 0), (2, 0), (3, 0)]
    });
}
sealed class LargeFigureCreator : FigureCreator
{
    protected override Figure CreateFigure(string name) => new(name + "+", name switch
    {
        "T" => [(0, 0), (1, 0), (2, 0), (1, 1), (1, 2)],
        "L" => [(0, 0), (0, 1), (0, 2), (0, 3), (1, 3)],
        _ => [(0, 0), (1, 0), (2, 0), (3, 0), (4, 0)]
    });
}
