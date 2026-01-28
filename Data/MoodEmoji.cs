namespace journal.Data;

public static class MoodEmoji
{
    private static readonly Dictionary<string, string> Map = new()
    {
        ["Excited"] = "🤩",
        ["Calm"] = "😌",
        ["Anxious"] = "😟",
        ["Stressed"] = "😵‍💫",
        ["Happy"] = "😊",
        ["Sad"] = "😢"
    };

    public static string Get(string? mood)
    {
        if (string.IsNullOrWhiteSpace(mood)) return string.Empty;
        return Map.TryGetValue(mood, out var emoji) ? emoji : string.Empty;
    }

    public static string LabelWithEmoji(string? mood)
    {
        var e = Get(mood);
        return string.IsNullOrEmpty(e) ? (mood ?? string.Empty) : $"{e} {mood}";
    }
}
