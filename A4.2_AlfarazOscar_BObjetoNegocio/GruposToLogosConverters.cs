using System;
using System.Globalization;
using System.Windows.Data;

namespace A4._2_AlfarazOscar_BObjetoNegocio.Converters
{
    public class GrupoToLogosConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Superheroe hero && parameter is string group)
            {
                if (group == "V" && hero.Vengador)
                    return "Assets/avengers.png";

                if (group == "X" && hero.Xmen)
                    return "Assets/xmen.png";
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
