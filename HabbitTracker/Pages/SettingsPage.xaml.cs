namespace HabbitTracker.Pages;

public partial class SettingsPage : ContentPage
{
    private const string ThemeKey = "app_theme";

    public SettingsPage()
    {
        InitializeComponent();
        
        string savedTheme = Preferences.Default.Get(ThemeKey, "System");
        
        if (savedTheme == "Dark")
            ThemeSwitch.IsToggled = true;
        else if (savedTheme == "Light")
            ThemeSwitch.IsToggled = false;
        else
            ThemeSwitch.IsToggled = Application.Current.RequestedTheme == AppTheme.Dark;
    }

    private void OnThemeToggled(object sender, ToggledEventArgs e)
    {
        //Смена темы
        if (e.Value)
        {
            Application.Current.UserAppTheme = AppTheme.Dark;
            Preferences.Default.Set(ThemeKey, "Dark");
        }
        else
        {
            Application.Current.UserAppTheme = AppTheme.Light;
            Preferences.Default.Set(ThemeKey, "Light");
        }
    }
}