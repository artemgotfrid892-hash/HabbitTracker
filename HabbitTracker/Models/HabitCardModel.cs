using HabitTracker.Core.Data;
using HabitTracker.Core.Models;

namespace HabbitTracker.Models;

public class HabitCardModel : BindableObject
{
    private readonly Habit _habit;
    private readonly DateTime _today;

    public HabitCardModel(Habit habit, DateTime today)
    {
        _habit = habit;
        _today = today;
    }

    public int Id => _habit.Id;
    public string Name => _habit.Name;
    public string Glyph => HabitIcons.GetGlyph(_habit.IconKey);
    public string ColorHex => HabitColors.GetHex(_habit.ColorKey);
    public int GoalDays => _habit.GoalDays;

    public int EffectiveStreak => HabitRules.CalculateEffectiveStreak(_habit, _today);
    public double Progress => HabitRules.CalculateProgress(_habit, _today);
    public bool IsDoneToday => HabitRules.IsDoneToday(_habit, _today);
    
    public string ProgressText => $"{EffectiveStreak} из {GoalDays} дн.";
    
    public string StreakText
    {
        get
        {
            if (IsDoneToday) 
                return "Выполнено сегодня ✓";
            
            if (HabitRules.IsStreakBroken(_habit, _today)) 
                return "Серия прервана — начните снова";
            
            return $"Серия: {EffectiveStreak} дн.";
        }
    }
    
    public bool IsBusy { get; set; }
}