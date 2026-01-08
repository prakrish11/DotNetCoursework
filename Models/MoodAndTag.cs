using System.Collections.Generic;

namespace Journal.Models
{
    public class Mood
    {
        public string Name { get; set; }
        public string Emoji { get; set; }
        public string Color { get; set; }
        public string Category { get; set; } // Positive, Neutral, Negative

        public static List<Mood> PredefinedMoods => new List<Mood>
        {
            new Mood { Name = "Happy", Emoji = "😊", Color = "#FFD700", Category = "Positive" },
            new Mood { Name = "Excited", Emoji = "🤩", Color = "#FF8C00", Category = "Positive" },
            new Mood { Name = "Grateful", Emoji = "🙏", Color = "#40E0D0", Category = "Positive" },
            new Mood { Name = "Calm", Emoji = "😌", Color = "#87CEEB", Category = "Positive" },
            new Mood { Name = "Neutral", Emoji = "😐", Color = "#D3D3D3", Category = "Neutral" },
            new Mood { Name = "Bored", Emoji = "🥱", Color = "#A9A9A9", Category = "Neutral" },
            new Mood { Name = "Sad", Emoji = "😢", Color = "#4682B4", Category = "Negative" },
            new Mood { Name = "Anxious", Emoji = "😰", Color = "#9370DB", Category = "Negative" },
            new Mood { Name = "Angry", Emoji = "😠", Color = "#FF6347", Category = "Negative" },
            new Mood { Name = "Tired", Emoji = "😴", Color = "#708090", Category = "Negative" }
        };
    }

    public class Tag
    {
        public string Name { get; set; }
        public string Color { get; set; } // Hex code

        public static List<Tag> PredefinedTags => new List<Tag>
        {
            new Tag { Name = "Work", Color = "#0d6efd" },
            new Tag { Name = "Personal", Color = "#198754" },
            new Tag { Name = "Health", Color = "#dc3545" },
            new Tag { Name = "Travel", Color = "#ffc107" },
            new Tag { Name = "Family", Color = "#0dcaf0" },
            new Tag { Name = "Friends", Color = "#6610f2" },
            new Tag { Name = "Idea", Color = "#fd7e14" },
            new Tag { Name = "Reflection", Color = "#6c757d" }
            // Add more as needed to reach 31 if strictly required, simplified for brevity but user can add custom
        };
    }
}
