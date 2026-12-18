using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

try
{
    var director = new TxtArticleReader();
    var article = director.Read(args.Length > 0 ? args[0] : "Article.txt");
    var output = args.Length > 1 ? args[1] : "Article.json";
    File.WriteAllText(output, JsonSerializer.Serialize(article, new JsonSerializerOptions
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    }));
    Console.WriteLine($"Хеш совпадает. Записан файл {output}.");
}
catch (Exception error) when (error is IOException or FormatException or UnauthorizedAccessException)
{
    Console.Error.WriteLine(error.Message);
    Environment.ExitCode = 1;
}

sealed record Article(string Title, IReadOnlyList<string> Authors, string Text, string Sha256);

sealed class ArticleBuilder
{
    private string? title, text, hash;
    private string[] authors = [];
    public ArticleBuilder WithTitle(string value) { title = value.Trim(); return this; }
    public ArticleBuilder WithAuthors(string value)
    {
        authors = value.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return this;
    }
    public ArticleBuilder WithText(string value) { text = value; return this; }
    public ArticleBuilder WithHash(string value) { hash = value.Trim(); return this; }

    public Article Build()
    {
        if (string.IsNullOrWhiteSpace(title) || authors.Length == 0 || string.IsNullOrWhiteSpace(text)
            || hash is null || hash.Length != 64 || !hash.All(Uri.IsHexDigit))
            throw new FormatException("Неверный формат статьи: нужны заголовок, авторы, текст и SHA-256.");
        var actual = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
        if (!actual.Equals(hash, StringComparison.OrdinalIgnoreCase))
            throw new FormatException("Хеш текста статьи не совпадает. JSON не создан.");
        return new Article(title, Array.AsReadOnly(authors), text, actual);
    }
}

sealed class TxtArticleReader
{
    // Первая строка — заголовок, вторая — авторы через «;», последняя — SHA-256.
    // Хеш считается от UTF-8 текста между ними, с LF между строками и без завершающего LF.
    public Article Read(string filename)
    {
        var lines = File.ReadAllLines(filename, Encoding.UTF8);
        if (lines.Length < 4) throw new FormatException("В TXT меньше четырёх строк.");
        return new ArticleBuilder().WithTitle(lines[0]).WithAuthors(lines[1])
            .WithText(string.Join("\n", lines[2..^1])).WithHash(lines[^1]).Build();
    }
}