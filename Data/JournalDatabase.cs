using SQLite;

namespace journal.Data;

public class JournalDatabase
{
    private readonly SQLiteAsyncConnection _db;

    public JournalDatabase(string databasePath)
    {
        _db = new SQLiteAsyncConnection(databasePath);
    }

    public Task InitializeAsync()
    {
        return _db.CreateTableAsync<JournalEntry>();
    }

    public Task<List<JournalEntry>> GetEntriesAsync()
    {
        return _db.Table<JournalEntry>()
                  .OrderByDescending(e => e.CreatedAt)
                  .ToListAsync();
    }

    public Task<JournalEntry> GetEntryAsync(int id)
    {
        return _db.Table<JournalEntry>().FirstOrDefaultAsync(e => e.Id == id);
    }

    public Task<JournalEntry> GetEntryByDateAsync(DateTime dateUtc)
    {
        var day = dateUtc.Date;
        var next = day.AddDays(1);
        return _db.Table<JournalEntry>()
                  .Where(e => e.CreatedAt >= day && e.CreatedAt < next)
                  .FirstOrDefaultAsync();
    }

    public async Task<int> SaveEntryAsync(JournalEntry entry)
    {
        if (entry.Id == 0)
        {
            entry.CreatedAt = DateTime.UtcNow;
            return await _db.InsertAsync(entry);
        }
        else
        {
            entry.UpdatedAt = DateTime.UtcNow;
            return await _db.UpdateAsync(entry);
        }
    }

    public async Task<int> DeleteEntryAsync(int id)
    {
        var existing = await GetEntryAsync(id);
        if (existing is null)
        {
            return 0;
        }
        return await _db.DeleteAsync(existing);
    }
}
