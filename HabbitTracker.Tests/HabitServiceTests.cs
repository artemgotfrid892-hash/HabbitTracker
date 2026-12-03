using HabitTracker.Core.Interfaces;
using HabitTracker.Core.Models;
using HabitTracker.Core.Services;

namespace HabbitTracker.Tests;


public class FakeClock : IClock
{
    public DateTime Today { get; set; }
}

public class InMemoryHabitRepository : IHabitRepository
{
    private readonly List<Habit> _habits = new();
    public bool SimulateError { get; set; } = false;

    public Task<IReadOnlyList<Habit>> GetAllAsync()
    {
        if (SimulateError) throw new Exception("Database error");
        return Task.FromResult<IReadOnlyList<Habit>>(_habits);
    }

    public Task<Habit?> GetByIdAsync(int id)
    {
        if (SimulateError) throw new Exception("Database error");
        return Task.FromResult(_habits.FirstOrDefault(h => h.Id == id));
    }

    public Task<int> InsertAsync(Habit habit) { habit.Id = _habits.Count + 1; _habits.Add(habit); return Task.FromResult(habit.Id); }
    public Task UpdateAsync(Habit habit) => Task.CompletedTask;
    public Task DeleteAsync(int id) { _habits.RemoveAll(h => h.Id == id); return Task.CompletedTask; }
}


public class HabitServiceTests
{
    //Первая отметка
    [Fact]
    public async Task MarkCompletedToday_FirstTime_ReturnsCompletedAndStreakOne()
    {
        var clock = new FakeClock { Today = new DateTime(2027, 3, 10) };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        
        var habit = new Habit { Id = 1, GoalDays = 21, CurrentStreak = 0 };
        await repo.InsertAsync(habit);

        var result = await service.MarkCompletedTodayAsync(1);

        Assert.Equal(MarkOutcome.Completed, result.Outcome);
        Assert.Equal(1, result.Habit.CurrentStreak);
        Assert.Equal(clock.Today, result.Habit.LastCompletedDate);
    }

    //Отметка на следующий день (серия увеличивается)
    [Fact]
    public async Task MarkCompletedToday_YesterdayDone_IncreasesStreak()
    {
        var clock = new FakeClock { Today = new DateTime(2027, 3, 10) };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        
        var habit = new Habit { Id = 1, GoalDays = 21, CurrentStreak = 3, LastCompletedDate = clock.Today.AddDays(-1) };
        await repo.InsertAsync(habit);

        var result = await service.MarkCompletedTodayAsync(1);

        Assert.Equal(MarkOutcome.Completed, result.Outcome);
        Assert.Equal(4, result.Habit.CurrentStreak);
    }

    //Уже отмечено сегодня
    [Fact]
    public async Task MarkCompletedToday_AlreadyDoneToday_ReturnsAlreadyDoneToday()
    {
        var clock = new FakeClock { Today = new DateTime(2027, 3, 10) };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        
        var habit = new Habit { Id = 1, GoalDays = 21, CurrentStreak = 3, LastCompletedDate = clock.Today };
        await repo.InsertAsync(habit);

        var result = await service.MarkCompletedTodayAsync(1);

        Assert.Equal(MarkOutcome.AlreadyDoneToday, result.Outcome);
        Assert.Equal(3, result.Habit.CurrentStreak); // Не изменилось
    }

    //Серия прервана (пропущен день)
    [Fact]
    public async Task MarkCompletedToday_StreakBroken_ResetsToOne()
    {
        var clock = new FakeClock { Today = new DateTime(2027, 3, 10) };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        
        var habit = new Habit { Id = 1, GoalDays = 21, CurrentStreak = 7, BestStreak = 7, LastCompletedDate = clock.Today.AddDays(-2) };
        await repo.InsertAsync(habit);

        var result = await service.MarkCompletedTodayAsync(1);

        Assert.Equal(MarkOutcome.Completed, result.Outcome);
        Assert.Equal(1, result.Habit.CurrentStreak); // Сбросилось до 1
        Assert.Equal(7, result.Habit.BestStreak);    // Рекорд сохранен
    }

    //Дата устройства откатилась назад
    [Fact]
    public async Task MarkCompletedToday_ClockMovedBack_ThrowsException()
    {
        var clock = new FakeClock { Today = new DateTime(2027, 3, 10) };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        
        var habit = new Habit { Id = 1, GoalDays = 21, LastCompletedDate = clock.Today.AddDays(1) };
        await repo.InsertAsync(habit);

        var ex = await Assert.ThrowsAsync<HabitException>(() => service.MarkCompletedTodayAsync(1));
        Assert.Equal(HabitErrorKind.ClockMovedBack, ex.Kind);
    }

    //Достижение цели
    [Fact]
    public async Task MarkCompletedToday_ReachesGoal_ReturnsGoalReached()
    {
        var clock = new FakeClock { Today = new DateTime(2027, 3, 10) };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        
        var habit = new Habit { Id = 1, GoalDays = 21, CurrentStreak = 20, LastCompletedDate = clock.Today.AddDays(-1) };
        await repo.InsertAsync(habit);

        var result = await service.MarkCompletedTodayAsync(1);

        Assert.Equal(MarkOutcome.GoalReached, result.Outcome);
        Assert.Equal(21, result.Habit.CurrentStreak);
    }
    
    [Fact]
    public async Task AddAsync_ShortName_ThrowsValidationFailed()
    {
        var clock = new FakeClock { Today = DateTime.Today };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        var request = new NewHabit("ab", "", "book", "blue", 21);

        var ex = await Assert.ThrowsAsync<HabitException>(() => service.AddAsync(request));
        Assert.Equal(HabitErrorKind.ValidationFailed, ex.Kind);
    }

    [Fact]
    public async Task AddAsync_DuplicateName_ThrowsDuplicate()
    {
        var clock = new FakeClock { Today = DateTime.Today };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        
        await service.AddAsync(new NewHabit("Пить воду", "", "book", "blue", 21));
        
        var ex = await Assert.ThrowsAsync<HabitException>(() => 
            service.AddAsync(new NewHabit("ПИТЬ ВОДУ", "", "book", "blue", 21)));
            
        Assert.Equal(HabitErrorKind.DuplicateName, ex.Kind);
    }

    [Fact]
    public async Task GetAllAsync_DatabaseError_ThrowsException()
    {
        var clock = new FakeClock { Today = DateTime.Today };
        var repo = new InMemoryHabitRepository { SimulateError = true };
        var service = new HabitService(repo, clock);

        await Assert.ThrowsAsync<Exception>(() => service.GetAllAsync());
    }

    
    [Theory]
    [InlineData("unknown_key")]
    [InlineData(null)]
    [InlineData("")]
    public void GetGlyph_UnknownKey_ReturnsDefault(string key)
    {
        var result = HabitTracker.Core.Data.HabitIcons.GetGlyph(key);
        Assert.Equal("📚", result); 
    }
    
    [Fact]
    public void CalculateProgress_StreakExceedsGoal_ReturnsOne()
    {
        var today = DateTime.Today;
        var habit = new Habit { GoalDays = 21, CurrentStreak = 25, LastCompletedDate = today };
        var result = HabitRules.CalculateProgress(habit, today);
        Assert.Equal(1.0, result); 
    }
    
        //Граница месяца
    [Fact]
    public async Task MarkCompletedToday_MonthBoundary_IncreasesStreak()
    {
        var clock = new FakeClock { Today = new DateTime(2027, 2, 1) };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        var habit = new Habit { Id = 1, GoalDays = 21, CurrentStreak = 4, LastCompletedDate = new DateTime(2027, 1, 31) };
        await repo.InsertAsync(habit);

        var result = await service.MarkCompletedTodayAsync(1);

        Assert.Equal(MarkOutcome.Completed, result.Outcome);
        Assert.Equal(5, result.Habit.CurrentStreak);
    }

    //Високосный год (28.02.2028 -> 29.02.2028)
    [Fact]
    public async Task MarkCompletedToday_LeapYear_IncreasesStreak()
    {
        var clock = new FakeClock { Today = new DateTime(2028, 2, 29) };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        var habit = new Habit { Id = 1, GoalDays = 21, CurrentStreak = 2, LastCompletedDate = new DateTime(2028, 2, 28) };
        await repo.InsertAsync(habit);

        var result = await service.MarkCompletedTodayAsync(1);

        Assert.Equal(MarkOutcome.Completed, result.Outcome);
        Assert.Equal(3, result.Habit.CurrentStreak);
    }

    //Високосный год (29.02.2028 -> 01.03.2028)
    [Fact]
    public async Task MarkCompletedToday_AfterLeapYear_IncreasesStreak()
    {
        var clock = new FakeClock { Today = new DateTime(2028, 3, 1) };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        var habit = new Habit { Id = 1, GoalDays = 21, CurrentStreak = 2, LastCompletedDate = new DateTime(2028, 2, 29) };
        await repo.InsertAsync(habit);

        var result = await service.MarkCompletedTodayAsync(1);

        Assert.Equal(MarkOutcome.Completed, result.Outcome);
        Assert.Equal(3, result.Habit.CurrentStreak);
    }

    //Граница года, обновление рекорда
    [Fact]
    public async Task MarkCompletedToday_YearBoundary_UpdatesBestStreak()
    {
        var clock = new FakeClock { Today = new DateTime(2027, 1, 1) };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        var habit = new Habit { Id = 1, GoalDays = 21, CurrentStreak = 9, BestStreak = 9, LastCompletedDate = new DateTime(2026, 12, 31) };
        await repo.InsertAsync(habit);

        var result = await service.MarkCompletedTodayAsync(1);

        Assert.Equal(MarkOutcome.Completed, result.Outcome);
        Assert.Equal(10, result.Habit.CurrentStreak);
        Assert.Equal(10, result.Habit.BestStreak); // Рекорд обновился
    }

    //Цель уже была достигнута ранее (Completed, а не GoalReached)
    [Fact]
    public async Task MarkCompletedToday_GoalAlreadyReached_ReturnsCompleted()
    {
        var clock = new FakeClock { Today = new DateTime(2027, 3, 10) };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        var habit = new Habit { Id = 1, GoalDays = 21, CurrentStreak = 21, LastCompletedDate = clock.Today.AddDays(-1) };
        await repo.InsertAsync(habit);

        var result = await service.MarkCompletedTodayAsync(1);

        Assert.Equal(MarkOutcome.Completed, result.Outcome);
        Assert.Equal(22, result.Habit.CurrentStreak);
    }

    //Достижение цели при кастомном GoalDays
    [Fact]
    public async Task MarkCompletedToday_CustomGoalReached_ReturnsGoalReached()
    {
        var clock = new FakeClock { Today = new DateTime(2027, 3, 10) };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        var habit = new Habit { Id = 1, GoalDays = 5, CurrentStreak = 4, LastCompletedDate = clock.Today.AddDays(-1) };
        await repo.InsertAsync(habit);

        var result = await service.MarkCompletedTodayAsync(1);

        Assert.Equal(MarkOutcome.GoalReached, result.Outcome);
        Assert.Equal(5, result.Habit.CurrentStreak);
    }
    
    [Fact]
    public async Task GetStatisticsAsync_MixedHabits_ReturnsCorrectAverages()
    {
        var clock = new FakeClock { Today = new DateTime(2027, 3, 10) };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);

        await repo.InsertAsync(new Habit { Id = 1, GoalDays = 20, CurrentStreak = 10, LastCompletedDate = clock.Today });
        await repo.InsertAsync(new Habit { Id = 2, GoalDays = 5, CurrentStreak = 5, LastCompletedDate = clock.Today });

        var stats = await service.GetStatisticsAsync();

        Assert.Equal(2, stats.TotalHabits);
        Assert.Equal(2, stats.DoneToday);
        Assert.Equal(1, stats.GoalsReached);
        Assert.Equal(75.0, stats.AverageProgressPercent);
    }
    
    [Fact]
    public async Task GetAllAsync_ReturnsList()
    {
        var clock = new FakeClock { Today = DateTime.Today };
        var repo = new InMemoryHabitRepository();
        var service = new HabitService(repo, clock);
        
        await repo.InsertAsync(new Habit { Name = "Test", GoalDays = 21 });
        
        var list = await service.GetAllAsync();
        
        Assert.Single(list);
    }
}