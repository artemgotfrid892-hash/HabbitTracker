using System.Windows.Input;
using HabitTracker.Core.Data;
using HabitTracker.Core.Interfaces;
using HabitTracker.Core.Models;

namespace HabbitTracker.ViewModels;

public class AddHabitViewModel : BindableObject
{
    private readonly IHabitService _habitService;
    private string _name = string.Empty;
    private string _description = string.Empty;
    private PickerOption _selectedIcon;
    private PickerOption _selectedColor;
    private int _goalDays = 21;

    public List<PickerOption> AvailableIcons { get; }
    public List<PickerOption> AvailableColors { get; }
    public List<int> AvailableGoals { get; } = new() { 7, 14, 21, 30, 66, 100 };

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public string Description
    {
        get => _description;
        set { _description = value; OnPropertyChanged(); }
    }

    public PickerOption SelectedIcon
    {
        get => _selectedIcon;
        set { _selectedIcon = value; OnPropertyChanged(); }
    }

    public PickerOption SelectedColor
    {
        get => _selectedColor;
        set { _selectedColor = value; OnPropertyChanged(); }
    }

    public int GoalDays
    {
        get => _goalDays;
        set { _goalDays = value; OnPropertyChanged(); }
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public AddHabitViewModel(IHabitService habitService)
    {
        _habitService = habitService;

        AvailableIcons = HabitIcons.All.Select(x => new PickerOption(x.Key, $"{x.Glyph} {x.Title}")).ToList();
        AvailableColors = HabitColors.All.Select(x => new PickerOption(x.Key, x.Title)).ToList();

        _selectedIcon = AvailableIcons.First(x => x.Key == HabitIcons.Default);
        _selectedColor = AvailableColors.First(x => x.Key == HabitColors.Default);

        SaveCommand = new Command(async () => await SaveAsync());
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    private async Task SaveAsync()
    {
        try
        {
            var request = new NewHabit(Name, Description, SelectedIcon.Key, SelectedColor.Key, GoalDays);
            await _habitService.AddAsync(request);
            await Shell.Current.GoToAsync("..");
        }
        catch (HabitException ex)
        {
            await Shell.Current.DisplayAlert("Ошибка ввода", ex.Message, "OK");
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось сохранить привычку.", "OK");
        }
    }
}