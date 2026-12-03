using Microsoft.Extensions.DependencyInjection;
using HabbitTracker.Services;
using HabitTracker.Core.Services;
using HabbitTracker.ViewModels;

namespace HabbitTracker;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        string savedTheme = Preferences.Default.Get("app_theme", "System");
    
        if (savedTheme == "Dark")
            UserAppTheme = AppTheme.Dark;
        else if (savedTheme == "Light")
            UserAppTheme = AppTheme.Light;
        else
            UserAppTheme = AppTheme.Unspecified;

        MainPage = new AppShell();
    }
}