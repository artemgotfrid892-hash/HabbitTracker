using System.Globalization;
using HabitTracker.Core.Data;

namespace HabbitTracker.Converters;

public class ColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string key) return Color.FromArgb(HabitColors.GetHex(key));
        return Color.FromArgb(HabitColors.GetHex(HabitColors.Default));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}