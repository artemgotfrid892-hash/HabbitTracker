using HabitTracker.Core.Interfaces;
using HabitTracker.Core.Models;

namespace HabbitTracker.Pages;

[QueryProperty(nameof(HabitId), "id")]
public partial class HabitDetailsPage : ContentPage
{
    private readonly IHabitService _habitService;
    private int _habitId;

    public int HabitId
    {
        get => _habitId;
        set 
        { 
            _habitId = value; 
            LoadHabitAsync();
        }
    }

    public HabitDetailsPage(IHabitService habitService)
    {
        InitializeComponent();
        _habitService = habitService;
    }

    private async void LoadHabitAsync()
    {
        try
        {
            var habit = await _habitService.GetByIdAsync(_habitId);
            if (habit != null)
            {
                BindingContext = habit;
                Title = habit.Name;
            }
            else
            {
                await Shell.Current.DisplayAlert("Ошибка", "Привычка не найдена", "OK");
                await Shell.Current.GoToAsync("..");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось загрузить данные", "OK");
        }
    }

    private async void OnMarkClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await _habitService.MarkCompletedTodayAsync(_habitId);
            
            if (result.Outcome == MarkOutcome.GoalReached)
                await Shell.Current.DisplayAlert("Поздравляем! 🎉", "Цель достигнута!", "Супер!");
            else if (result.Outcome == MarkOutcome.Completed)
                await Shell.Current.DisplayAlert("Отлично! 🔥", $"Серия: {result.Habit.CurrentStreak} дн.", "OK");
            else
                await Shell.Current.DisplayAlert("Информация", "Сегодня уже отмечено", "OK");

            BindingContext = result.Habit; 
        }
        catch (HabitException ex)
        {
            await Shell.Current.DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        bool confirm = await Shell.Current.DisplayAlert("Удаление", "Удалить эту привычку?", "Да", "Нет");
        if (!confirm) return;

        await _habitService.DeleteAsync(_habitId);
        await Shell.Current.GoToAsync("..");
    }
}