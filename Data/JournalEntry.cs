using SQLite;

namespace journal.Data;

[Table("JournalEntries")]
public class JournalEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // New fields for editor UI
    public string PrimaryMood { get; set; } = string.Empty;

    // Comma-separated values for secondary moods
    public string SecondaryMood { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    // Comma-separated tag list
    public string Tags { get; set; } = string.Empty;
}
