using HabitTracker.Core.Data;

namespace HabitTracker.Core.Models;

public static class HabitRules
{
    public static int CalculateEffectiveStreak(Habit habit, DateTime today)
    {
        if (habit.LastCompletedDate == null) return 0;
        
        var last = habit.LastCompletedDate.Value.Date;
        var t = today.Date;

        if (last == t || last == t.AddDays(-1)) return habit.CurrentStreak;
        if (last < t.AddDays(-1)) return 0;
        return habit.CurrentStreak;
    }

    public static double CalculateProgress(Habit habit, DateTime today)
    {
        int effectiveStreak = CalculateEffectiveStreak(habit, today);
        return Math.Min((double)effectiveStreak / habit.GoalDays, 1.0);
    }

    public static bool IsDoneToday(Habit habit, DateTime today)
    {
        return habit.LastCompletedDate?.Date == today.Date;
    }

    public static bool IsStreakBroken(Habit habit, DateTime today)
    {
        if (habit.LastCompletedDate == null) return false;
        return habit.LastCompletedDate.Value.Date < today.Date.AddDays(-1);
    }
    
    public static string DaysText(int n)
    {
        int lastDigit = n % 10;
        int lastTwoDigits = n % 100;
    
        if (lastTwoDigits >= 11 && lastTwoDigits <= 14) return $"{n} дней";
        if (lastDigit == 1) return $"{n} день";
        if (lastDigit >= 2 && lastDigit <= 4) return $"{n} дня";
        return $"{n} дней";
    }
}