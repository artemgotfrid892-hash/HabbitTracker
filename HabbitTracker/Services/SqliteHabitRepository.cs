using SQLite;
using HabitTracker.Core.Interfaces;
using HabitTracker.Core.Models;
using HabitTracker.Core.Data;

namespace HabbitTracker.Services;

public class SqliteHabitRepository : IHabitRepository
{
    private SQLiteAsyncConnection? _database;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    //Инициализация БД
    private async Task InitAsync()
    {
        if (_database != null) return;

        await _initLock.WaitAsync();
        try
        {
            if (_database != null) return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "habits.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            
            await _database.CreateTableAsync<Habit>();
        }
        finally
        {
            _initLock.Release();
        }
    }

    public async Task<IReadOnlyList<Habit>> GetAllAsync()
    {
        await InitAsync();
        return await _database!.Table<Habit>().ToListAsync();
    }

    public async Task<Habit?> GetByIdAsync(int id)
    {
        await InitAsync();
        return await _database!.Table<Habit>().FirstOrDefaultAsync(h => h.Id == id);
    }

    public async Task<int> InsertAsync(Habit habit)
    {
        await InitAsync();
        await _database!.InsertAsync(habit);
        return habit.Id;
    }

    public async Task UpdateAsync(Habit habit)
    {
        await InitAsync();
        await _database!.UpdateAsync(habit);
    }

    public async Task DeleteAsync(int id)
    {
        await InitAsync();
        await _database!.DeleteAsync<Habit>(id);
    }
}