using HabbitTracker.ViewModels;
using HabbitTracker.Services;
using HabbitTracker.ViewModels;

namespace HabbitTracker;

public partial class MainPage : ContentPage
{
    private readonly HabitsViewModel _viewModel;

    public MainPage(HabitsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadHabitsAsync();
    }
}