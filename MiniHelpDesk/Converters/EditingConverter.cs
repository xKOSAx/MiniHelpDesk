
using System.Globalization;

namespace MiniHelpDesk.Converters;

public class EditingConverter : IValueConverter
{
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        return value is true
            ? "Edytuj zgłoszenie"
            : "Nowe zgłoszenie";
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
