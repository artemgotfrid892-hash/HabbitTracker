using System.Globalization;
using HabitTracker.Core.Data;

namespace HabbitTracker.Converters;

public class IconConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string key) return HabitIcons.GetGlyph(key);
        return HabitIcons.GetGlyph(HabitIcons.Default);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}