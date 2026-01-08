using Journal.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Journal.Services
{
    public class JournalService
    {
        private readonly DatabaseService _db;

        public JournalService(DatabaseService db)
        {
            _db = db;
        }

        public  Task<List<JournalEntry>> GetAllEntriesAsync() => _db.GetEntriesAsync();

        public Task<JournalEntry?> GetEntryByDateAsync(DateTime date) => _db.GetEntryByDateAsync(date);

        public async Task SaveEntryAsync(JournalEntry entry)
        {
            // Auto-calculate word count
            entry.WordCount = CountWords(entry.Content);
            entry.UpdatedAt = DateTime.Now;
            if (entry.Id == 0) entry.CreatedAt = DateTime.Now;
            
            await _db.SaveEntryAsync(entry);
        }

        public Task DeleteEntryAsync(int id) => _db.DeleteEntryAsync(id);

        private int CountWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            // Basic word count, strip HTML tags if needed or just count split
            // For rich text, we might want to strip tabs
            return text.Split(new[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }
}
