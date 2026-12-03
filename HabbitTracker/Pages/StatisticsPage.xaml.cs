using HabbitTracker.ViewModels;

namespace HabbitTracker.Pages;

public partial class StatisticsPage : ContentPage
{
    private readonly StatisticsViewModel _viewModel;

    public StatisticsPage(StatisticsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        
        //Загружаем статистику при каждом появлении страницы
        await _viewModel.LoadAsync();
    }
}