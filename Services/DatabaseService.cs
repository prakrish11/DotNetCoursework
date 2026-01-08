using SQLite;
using Journal.Models;

namespace Journal.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;

        public DatabaseService()
        {
        }

        private async Task Init()
        {
            if (_database != null)
                return;

            try
            {
                var dbPath = Path.Combine(FileSystem.AppDataDirectory, "journal_v2.db");
                _database = new SQLiteAsyncConnection(dbPath);
                await _database.CreateTableAsync<JournalEntry>();
                // await _database.CreateTableAsync<Settings>(); // If we use table for settings, but we use Preferences now.
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DB Init Error: {ex.Message}");
            }
        }

        public async Task InitializeAsync()
        {
            await Init();
        }

        public async Task<List<JournalEntry>> GetEntriesAsync()
        {
            await Init();
            return await _database!.Table<JournalEntry>().OrderByDescending(x => x.EntryDate).ToListAsync();
        }

        public async Task<JournalEntry?> GetEntryByDateAsync(DateTime date)
        {
            await Init();
            var dateStr = date.ToString("yyyy-MM-dd");
            return await _database!.Table<JournalEntry>().Where(i => i.EntryDate == dateStr).FirstOrDefaultAsync();
        }

        public async Task SaveEntryAsync(JournalEntry entry)
        {
            await Init();
            if (entry.Id != 0)
            {
                entry.UpdatedAt = DateTime.Now;
                await _database!.UpdateAsync(entry);
            }
            else
            {
                entry.CreatedAt = DateTime.Now;
                entry.UpdatedAt = DateTime.Now;
                await _database!.InsertAsync(entry);
            }
        }

        public async Task DeleteEntryAsync(int id)
        {
            await Init();
            await _database!.DeleteAsync<JournalEntry>(id);
        }
        
        // Helper to migrate data if needed or for testing
        public async Task<List<JournalEntry>> GetAllEntriesAsync() => await GetEntriesAsync();
    }
}
