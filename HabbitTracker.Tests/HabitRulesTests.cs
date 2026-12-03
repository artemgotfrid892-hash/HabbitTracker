using HabitTracker.Core.Models;

namespace HabitTracker.Tests;

public class HabitRulesTests
{
    [Fact]
    public void CalculateEffectiveStreak_LastCompletedYesterday_ReturnsCurrentStreak()
    {
        var today = new DateTime(2027, 3, 10);
        var habit = new Habit { CurrentStreak = 5, LastCompletedDate = today.AddDays(-1) };

        var result = HabitRules.CalculateEffectiveStreak(habit, today);

        Assert.Equal(5, result);
    }

    [Fact]
    public void CalculateEffectiveStreak_StreakBroken_ReturnsZero()
    {
        var today = new DateTime(2027, 3, 10);
        var habit = new Habit { CurrentStreak = 5, LastCompletedDate = today.AddDays(-2) };

        var result = HabitRules.CalculateEffectiveStreak(habit, today);

        Assert.Equal(0, result);
    }
    
    [Fact]
    public void CalculateProgress_StreakExceedsGoal_ReturnsOne()
    {
        var today = new DateTime(2027, 3, 10);
        var habit = new Habit { GoalDays = 21, CurrentStreak = 25, LastCompletedDate = today };

        var result = HabitRules.CalculateProgress(habit, today);

        Assert.Equal(1.0, result);
    }
    
        //Нет последней отметки
        [Fact]
        public void CalculateEffectiveStreak_NullLastDate_ReturnsZero()
        {
            var today = new DateTime(2027, 3, 10);
            var habit = new Habit { CurrentStreak = 0, LastCompletedDate = null };
    
            var result = HabitRules.CalculateEffectiveStreak(habit, today);
    
            Assert.Equal(0, result);
        }
    
        //Отмечено сегодня
        [Fact]
        public void CalculateEffectiveStreak_LastCompletedToday_ReturnsCurrentStreak()
        {
            var today = new DateTime(2027, 3, 10);
            var habit = new Habit { CurrentStreak = 5, LastCompletedDate = today };
    
            var result = HabitRules.CalculateEffectiveStreak(habit, today);
    
            Assert.Equal(5, result);
        }
    
        //Серия давно прервана
        [Fact]
        public void CalculateEffectiveStreak_LastCompletedLongAgo_ReturnsZero()
        {
            var today = new DateTime(2027, 3, 10);
            var habit = new Habit { CurrentStreak = 12, LastCompletedDate = new DateTime(2027, 1, 1) };
    
            var result = HabitRules.CalculateEffectiveStreak(habit, today);
    
            Assert.Equal(0, result);
        }
        
        // Тест на склонение
        [Theory]
        [InlineData(0, "0 дней")]
        [InlineData(1, "1 день")]
        [InlineData(2, "2 дня")]
        [InlineData(4, "4 дня")]
        [InlineData(5, "5 дней")]
        [InlineData(11, "11 дней")]
        [InlineData(12, "12 дней")]
        [InlineData(14, "14 дней")]
        [InlineData(21, "21 день")]
        [InlineData(22, "22 дня")]
        [InlineData(25, "25 дней")]
        [InlineData(101, "101 день")]
        [InlineData(111, "111 дней")]
        public void DaysText_VariousNumbers_ReturnsCorrectDeclension(int number, string expected)
        {
            var result = HabitRules.DaysText(number);
            Assert.Equal(expected, result);
        }
}