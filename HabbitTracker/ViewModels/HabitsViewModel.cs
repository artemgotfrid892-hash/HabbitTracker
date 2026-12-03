using System.Collections.ObjectModel;
using System.Windows.Input;
using HabitTracker.Core.Interfaces;
using HabitTracker.Core.Models;
using HabbitTracker.Models;

namespace HabbitTracker.ViewModels;

public class HabitsViewModel : BindableObject
{
    private readonly IHabitService _habitService;
    private readonly IClock _clock;
    private bool _isLoading;

    public ObservableCollection<HabitCardModel> Habits { get; } = new();

    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    public ICommand LoadHabitsCommand { get; }
    public ICommand MarkCompletedCommand { get; }
    public ICommand GoToAddHabitCommand { get; }
    public ICommand DeleteHabitCommand { get; }
    public ICommand GoToDetailsCommand { get; }

    public HabitsViewModel(IHabitService habitService, IClock clock)
    {
        _habitService = habitService;
        _clock = clock;
        
        LoadHabitsCommand = new Command(async () => await LoadHabitsAsync());
        MarkCompletedCommand = new Command<HabitCardModel>(async (card) => await MarkCompletedAsync(card));
        GoToAddHabitCommand = new Command(async () => await Shell.Current.GoToAsync("add-habit"));
        DeleteHabitCommand = new Command<HabitCardModel>(async (card) => await DeleteHabitAsync(card));
        GoToDetailsCommand = new Command<int>(async (id) => 
        {
            await Shell.Current.GoToAsync($"habit-details?id={id}");
        });
    }

    public async Task LoadHabitsAsync()
    {
        if (IsLoading) return;
        IsLoading = true;
        try
        {
            var list = await _habitService.GetAllAsync();
            Habits.Clear();
            foreach (var habit in list)
            {
                Habits.Add(new HabitCardModel(habit, _clock.Today)); 
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task MarkCompletedAsync(HabitCardModel card)
    {
        if (card.IsBusy) return;
        
        try
        {
            var result = await _habitService.MarkCompletedTodayAsync(card.Id);
            
            await LoadHabitsAsync(); 
            
            //Уведомления
            if (result.Outcome == MarkOutcome.GoalReached)
            {
                await Shell.Current.DisplayAlert("Поздравляем! 🎉", $"Цель «{result.Habit.Name}» — {result.Habit.GoalDays} дн. подряд — достигнута!", "Супер!");
            }
            else if (result.Outcome == MarkOutcome.Completed)
            {
                await Shell.Current.DisplayAlert("Отлично! 🔥", $"Серия: {result.Habit.CurrentStreak} дн.", "OK");
            }
            else if (result.Outcome == MarkOutcome.AlreadyDoneToday)
            {
                await Shell.Current.DisplayAlert("Информация", "Сегодня эта привычка уже отмечена.", "OK");
            }
        }
        catch (HabitException ex)
        {
            if (ex.Kind == HabitErrorKind.ClockMovedBack)
                await Shell.Current.DisplayAlert("Ошибка даты", "Дата на устройстве раньше последней отметки.", "OK");
            else
                await Shell.Current.DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }

    private async Task DeleteHabitAsync(HabitCardModel card)
    {
        if (card == null) return;

        //Подтверждение удаления
        bool confirm = await Shell.Current.DisplayAlert(
            "Удаление", 
            $"Удалить привычку «{card.Name}»? Серия и прогресс будут потеряны.", 
            "Удалить", 
            "Отмена");

        if (!confirm) return;

        await _habitService.DeleteAsync(card.Id);
        Habits.Remove(card);
    }
}