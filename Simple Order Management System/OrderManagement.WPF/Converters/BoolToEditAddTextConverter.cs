using System.Globalization;
using System.Windows.Data;

namespace OrderManagement.WPF.Converters
{

    public class BoolToEditAddTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType,
                              object parameter, CultureInfo culture)
        {
            var entity = parameter as string ?? "Item";
            return value is true ? $"Edit {entity}" : $"Add {entity}";
        }

        public object ConvertBack(object value, Type targetType,
                                  object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}