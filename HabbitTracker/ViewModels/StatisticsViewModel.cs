using HabitTracker.Core.Interfaces;
using HabitTracker.Core.Models;

namespace HabbitTracker.ViewModels;

public class StatisticsViewModel : BindableObject
{
    private readonly IHabitService _habitService;
    private HabitStatistics _stats;

    public HabitStatistics Stats
    {
        get => _stats;
        set { _stats = value; OnPropertyChanged(); }
    }

    public StatisticsViewModel(IHabitService habitService)
    {
        _habitService = habitService;
    }

    public async Task LoadAsync()
    {
        try
        {
            Stats = await _habitService.GetStatisticsAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }
}