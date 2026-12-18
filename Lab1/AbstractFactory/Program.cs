var rental = new FilmRental(["Солярис", "Сталкер"]);
var title = args.Length > 0 ? args[0] : "Солярис";
try
{
    if (args.Length > 1) Show(rental.Rent(title, args[1]));
    else
    {
        Show(rental.Rent(title, "ru"));
        Show(rental.Rent(title, "en"));
    }
}
catch (ArgumentException error)
{
    Console.Error.WriteLine(error.Message);
    Environment.ExitCode = 1;
}

static void Show(FilmPackage package) =>
    Console.WriteLine($"{package.Title}: звук {package.Audio.Language} ({package.Audio.File}), " +
        $"субтитры {package.Subtitles.Language} ({package.Subtitles.File})");

sealed record AudioTrack(string Language, string File);
sealed record SubtitleFile(string Language, string File);
sealed record FilmPackage(string Title, AudioTrack Audio, SubtitleFile Subtitles);

interface IFilmLanguageFactory
{
    AudioTrack CreateAudio(string title);
    SubtitleFile CreateSubtitles(string title);
}
sealed class RussianFactory : IFilmLanguageFactory
{
    public AudioTrack CreateAudio(string title) => new("ru", $"{title}.ru.aac");
    public SubtitleFile CreateSubtitles(string title) => new("ru", $"{title}.ru.srt");
}
sealed class EnglishFactory : IFilmLanguageFactory
{
    public AudioTrack CreateAudio(string title) => new("en", $"{title}.en.aac");
    public SubtitleFile CreateSubtitles(string title) => new("en", $"{title}.en.srt");
}

sealed class FilmRental(IEnumerable<string> titles)
{
    private readonly HashSet<string> catalog = new(titles, StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, IFilmLanguageFactory> factories = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ru"] = new RussianFactory(), ["en"] = new EnglishFactory()
    };

    // Файлы представлены метаданными каталога, не копиями фильмов.
    public FilmPackage Rent(string title, string language)
    {
        if (!catalog.TryGetValue(title, out var found)) throw new ArgumentException("Фильм не найден.");
        if (!factories.TryGetValue(language, out var factory))
            throw new ArgumentException("Доступные языки: ru и en.");
        return new FilmPackage(found, factory.CreateAudio(found), factory.CreateSubtitles(found));
    }
}