using System.Globalization;

namespace AppDeposito.Features.Controlar
{
    //CONVERTIDOR DE PERDIDO. TRUE => P
    public class PerdidoConvert : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool perdido && perdido)
                return "⚠️";

            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return false;
        }
    }
}
