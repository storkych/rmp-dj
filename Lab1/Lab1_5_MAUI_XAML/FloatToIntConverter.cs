using System.Globalization;

namespace Lab1_5_MAUI_XAML;

public class FloatToIntConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        float multiplier = float.TryParse(parameter as string, out float scale) ? scale : 1;
        return value is float component ? (int)Math.Round(component * multiplier) : 0;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return BindableProperty.UnsetValue;
    }
}
