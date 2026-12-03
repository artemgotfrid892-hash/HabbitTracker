using HabitTracker.Core.Interfaces;
using HabitTracker.Core.Models;
using HabitTracker.Core.Data;

namespace HabitTracker.Core.Services;

public class HabitService : IHabitService
{
    private readonly IHabitRepository _repository;
    private readonly IClock _clock;

    public HabitService(IHabitRepository repository, IClock clock)
    {
        _repository = repository;
        _clock = clock;
    }

    public async Task<IReadOnlyList<Habit>> GetAllAsync() => await _repository.GetAllAsync();

    public async Task<Habit> AddAsync(NewHabit request)
    {
        var allHabits = await _repository.GetAllAsync();

        //1.Валидация: пустое название или слишком короткое/длинное
        var trimmedName = request.Name?.Trim() ?? string.Empty;
        if (trimmedName.Length < 3 || trimmedName.Length > 50)
        {
            throw new HabitException(HabitErrorKind.ValidationFailed, 
                "Название должно содержать от 3 до 50 символов.");
        }

        //2.Валидация: дубликат (без учета регистра)
        if (allHabits.Any(h => h.Name.Equals(trimmedName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new HabitException(HabitErrorKind.DuplicateName, 
                "Привычка с таким названием уже есть.");
        }

        var habit = new Habit
        {
            Name = trimmedName,
            Description = request.Description ?? string.Empty,
            IconKey = request.IconKey,
            ColorKey = request.ColorKey,
            GoalDays = request.GoalDays,
            CreatedAt = _clock.Today,
            CurrentStreak = 0,
            BestStreak = 0
        };

        var id = await _repository.InsertAsync(habit);
        habit.Id = id;
        return habit;
    }

    public async Task<MarkResult> MarkCompletedTodayAsync(int habitId)
    {
        var today = _clock.Today.Date;
        var habit = await _repository.GetByIdAsync(habitId);

        if (habit == null)
            throw new HabitException(HabitErrorKind.NotFound, "Привычка не найдена.");

        var last = habit.LastCompletedDate?.Date;

        if (last > today)
            throw new HabitException(HabitErrorKind.ClockMovedBack, "Дата на устройстве раньше последней отметки.");

        if (last == today)
            return new MarkResult(MarkOutcome.AlreadyDoneToday, habit);

        if (last == null || last < today.AddDays(-1))
            habit.CurrentStreak = 1;
        else if (last == today.AddDays(-1))
            habit.CurrentStreak += 1;

        habit.LastCompletedDate = today;

        if (habit.CurrentStreak > habit.BestStreak)
            habit.BestStreak = habit.CurrentStreak;

        await _repository.UpdateAsync(habit);

        var outcome = (habit.CurrentStreak == habit.GoalDays) 
            ? MarkOutcome.GoalReached 
            : MarkOutcome.Completed;

        return new MarkResult(outcome, habit);
    }

    public async Task DeleteAsync(int habitId)
    {
        await _repository.DeleteAsync(habitId);
    }

    public async Task<HabitStatistics> GetStatisticsAsync()
    {
        var habits = await _repository.GetAllAsync();
        var today = _clock.Today;
        
        int total = habits.Count;
        int doneToday = habits.Count(h => HabitRules.IsDoneToday(h, today));
        int goalsReached = habits.Count(h => HabitRules.CalculateEffectiveStreak(h, today) >= h.GoalDays);
        double avgProgress = total > 0 ? habits.Average(h => HabitRules.CalculateProgress(h, today)) * 100 : 0;
        
        int longestCurrent = habits.Count > 0 ? habits.Max(h => HabitRules.CalculateEffectiveStreak(h, today)) : 0;
        int longestEver = habits.Count > 0 ? habits.Max(h => h.BestStreak) : 0;

        var rows = habits.Select(h => new HabitProgressRow(
            h.Id, h.Name, 
            HabitIcons.GetGlyph(h.IconKey), 
            HabitColors.GetHex(h.ColorKey),
            HabitRules.CalculateEffectiveStreak(h, today),
            h.GoalDays,
            HabitRules.CalculateProgress(h, today),
            HabitRules.IsDoneToday(h, today),
            HabitRules.CalculateEffectiveStreak(h, today) >= h.GoalDays
        )).ToList();

        return new HabitStatistics(total, doneToday, goalsReached, Math.Round(avgProgress, 1), longestCurrent, longestEver, rows);
    }
    
    public async Task<Habit?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }
}