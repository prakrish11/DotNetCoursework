using System.Collections.Generic;

namespace Journal.Models
{
    public class AnalyticsData
    {
        public int TotalEntries { get; set; }
        public int CurrentStreak { get; set; }
        public int LongestStreak { get; set; }
        public int TotalWords { get; set; }
        public Dictionary<string, int> MoodDistribution { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> TagUsage { get; set; } = new Dictionary<string, int>();
        public List<int> WordCountTrend { get; set; } = new List<int>(); // Last 7 days or entries
    }
}
