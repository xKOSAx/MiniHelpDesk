
using System.Globalization;

namespace MiniHelpDesk.Converters;

public class SaveButtonConverter : IValueConverter
{
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        return value is true
            ? "Zapisz zmiany"
            : "Dodaj zgłoszenie";
    }

    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
