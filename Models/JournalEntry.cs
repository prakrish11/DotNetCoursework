using System;
using System.Collections.Generic;
using System.Linq;
using SQLite;

namespace Journal.Models;

[Table("JournalEntries")]
public class JournalEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    
    [Indexed]
    public string EntryDate { get; set; } = DateTime.Today.ToString("yyyy-MM-dd");
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    
    [SQLite.MaxLength(200)]
    public string Title { get; set; } = "Untitled Entry";
    
    public string Content { get; set; } = string.Empty;
    public bool IsRichText { get; set; } = true;
    
    public string PrimaryMood { get; set; } = "Calm";
    
    public string SecondaryMoods { get; set; } = string.Empty;
    
    // Tags (comma-separated)
    public string Tags { get; set; } = string.Empty;
    
    // Word count
    public int WordCount { get; set; }
    
    [Ignore]
    public bool HasContent => !string.IsNullOrWhiteSpace(Content);
    
    // Helper method to get DateTime
    [Ignore]
    public DateTime Date 
    { 
        get => DateTime.Parse(EntryDate); 
        set => EntryDate = value.ToString("yyyy-MM-dd"); 
    }

    [Ignore]
    public List<string> SecondaryMoodList
    {
        get => string.IsNullOrEmpty(SecondaryMoods) ? new List<string>() : SecondaryMoods.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
        set => SecondaryMoods = string.Join(",", value);
    }
    
    // Helper for legacy list support
    [Ignore]
    public List<string> TagList 
    {
        get => string.IsNullOrEmpty(Tags) ? new List<string>() : Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
        set => Tags = string.Join(",", value);
    }
}
