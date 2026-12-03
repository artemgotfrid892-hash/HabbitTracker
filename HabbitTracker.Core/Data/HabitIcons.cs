namespace HabitTracker.Core.Data;

public static class HabitIcons
{
    public const string Default = "book";
    public static readonly IReadOnlyList<(string Key, string Glyph, string Title)> All = new[]
    {
        ("water",  "💧", "Вода"),
        ("run",    "🏃", "Бег"),
        ("book",   "📚", "Чтение"),
        ("yoga",   "🧘", "Медитация"),
        ("sleep",  "💤", "Сон"),
        ("food",   "🥗", "Питание"),
        ("write",  "✍️", "Письмо"),
        ("music",  "🎸", "Музыка"),
    };
    public static string GetGlyph(string key)
    {
        var icon = All.FirstOrDefault(x => x.Key == key);
        
        return icon == default ? "📚" : icon.Glyph;
    }
}
