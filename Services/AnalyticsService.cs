using Journal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Journal.Services
{
    public class AnalyticsService
    {
        private readonly DatabaseService _db;

        public AnalyticsService(DatabaseService db)
        {
            _db = db;
        }

        public async Task<AnalyticsData> GetAnalyticsAsync()
        {
            var entries = await _db.GetEntriesAsync();
            var data = new AnalyticsData();

            data.TotalEntries = entries.Count;
            data.TotalWords = entries.Sum(e => e.WordCount);

            // Calculate Mood Distribution
            foreach (var entry in entries)
            {
                if (!data.MoodDistribution.ContainsKey(entry.PrimaryMood))
                    data.MoodDistribution[entry.PrimaryMood] = 0;
                data.MoodDistribution[entry.PrimaryMood]++;
            }

            // Calculate Tag Usage
            foreach (var entry in entries)
            {
                foreach (var tag in entry.TagList)
                {
                    if (!data.TagUsage.ContainsKey(tag))
                        data.TagUsage[tag] = 0;
                    data.TagUsage[tag]++;
                }
            }

            // Calculate Streak
            CalculateStreaks(entries, data);

            return data;
        }

        private void CalculateStreaks(List<JournalEntry> entries, AnalyticsData data)
        {
            if (!entries.Any()) return;

            // Sort dates descending
            var dates = entries.Select(e => e.Date.Date).Distinct().OrderByDescending(d => d).ToList();
            
            int currentStreak = 0;
            int maxStreak = 0;
            int tempStreak = 0;

            // Current Streak
            DateTime today = DateTime.Today;
            DateTime yesterday = DateTime.Today.AddDays(-1);

            // If latest entry is today or yesterday, streak is active
            if (dates.Contains(today))
            {
                currentStreak = 1;
                DateTime check = today.AddDays(-1);
                while (dates.Contains(check))
                {
                    currentStreak++;
                    check = check.AddDays(-1);
                }
            }
            else if (dates.Contains(yesterday))
            {
                 currentStreak = 1;
                DateTime check = yesterday.AddDays(-1);
                while (dates.Contains(check))
                {
                    currentStreak++;
                    check = check.AddDays(-1);
                }
            }
            
            data.CurrentStreak = currentStreak;

            // Longest Streak (Naive calculation)
            if (dates.Count > 0)
            {
                 tempStreak = 1;
                 for(int i = 0; i < dates.Count - 1; i++)
                 {
                     if ((dates[i] - dates[i+1]).TotalDays == 1)
                     {
                         tempStreak++;
                     }
                     else
                     {
                         if(tempStreak > maxStreak) maxStreak = tempStreak;
                         tempStreak = 1;
                     }
                 }
                 if(tempStreak > maxStreak) maxStreak = tempStreak;
            }
            data.LongestStreak = maxStreak;
        }
    }
}
