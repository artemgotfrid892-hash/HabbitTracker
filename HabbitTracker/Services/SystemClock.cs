using HabitTracker.Core.Interfaces;

namespace HabbitTracker.Services;

public class SystemClock : IClock
{
    public DateTime Today => DateTime.Today;
}