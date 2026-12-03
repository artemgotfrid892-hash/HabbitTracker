using HabbitTracker.ViewModels;

namespace HabbitTracker.Pages;

public partial class AddHabitPage : ContentPage
{
    //Конструктор
    public AddHabitPage(AddHabitViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    //Метод отмены
    private async void OnCancelClicked(object sender, EventArgs e)
    {
        var viewModel = BindingContext as AddHabitViewModel;
        
        if (viewModel == null) return;

        //Подтверждение
        if (!string.IsNullOrWhiteSpace(viewModel.Name) || !string.IsNullOrWhiteSpace(viewModel.Description))
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Отмена ввода", 
                "Введённые данные будут потеряны. Вы уверены?", 
                "Да, выйти", 
                "Продолжить");
                
            if (!confirm) return;
        }
        
        await Shell.Current.GoToAsync("..");
    }
}