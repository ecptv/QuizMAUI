using System.Globalization;

namespace QuizMAUI.Converters;

/// <summary>Inverseaza un bool: true -> false, false -> true</summary>
public class InvertBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;
}

/// <summary>Converteste un procent intreg (0-100) in double (0.0-1.0) pentru ProgressBar</summary>
public class PercentToDoubleConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int i) return i / 100.0;
        if (value is double d) return d / 100.0;
        return 0.0;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is double d) return (int)(d * 100);
        return 0;
    }
}
