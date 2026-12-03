using HabitTracker.Core.Interfaces;
using HabitTracker.Core.Services;
using HabbitTracker.Services;
using HabbitTracker.ViewModels;
using HabbitTracker.Pages;


namespace HabbitTracker;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<IClock, SystemClock>();
        builder.Services.AddSingleton<IHabitService, HabitService>();
        builder.Services.AddSingleton<IHabitRepository, SqliteHabitRepository>();
        builder.Services.AddTransient<HabitDetailsPage>();
        builder.Services.AddTransient<HabitsViewModel>();
        builder.Services.AddTransient<AddHabitViewModel>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<AddHabitPage>();
        builder.Services.AddTransient<StatisticsPage>();
        builder.Services.AddTransient<StatisticsViewModel>();
        builder.Services.AddTransient<SettingsPage>();

        return builder.Build();
    }
}