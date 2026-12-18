var cache = new TreeStyleCache();
Tree[] park = [
    new(0,0,cache.Get("Берёза","Белая кора","береза.svg")),
    new(4,9,cache.Get("Берёза","Белая кора","береза.svg")),
    new(8,2,cache.Get("Дуб","Серая кора","дуб.svg"))
];
foreach (var tree in park) Console.WriteLine($"{tree.Style.Kind}: {tree.X}, {tree.Y}");
Console.WriteLine($"Деревьев: {park.Length}, общих стилей: {cache.Count}");
if (!ReferenceEquals(park[0].Style, park[1].Style) || cache.Count != 2)
    throw new Exception("Стили не разделяются.");

// Неизменяемые данные изображения разделяются; координаты индивидуальны.
sealed record TreeStyle(string Kind, string Bark, string AssetName);
sealed record Tree(int X, int Y, TreeStyle Style);
sealed class TreeStyleCache
{
    private readonly Dictionary<(string Kind, string Bark, string Asset), TreeStyle> _styles = [];
    public int Count => _styles.Count;
    public TreeStyle Get(string kind, string bark, string asset)
    {
        var key = (kind, bark, asset);
        if (!_styles.TryGetValue(key, out TreeStyle? style))
            _styles[key] = style = new TreeStyle(kind, bark, asset);
        return style;
    }
}
