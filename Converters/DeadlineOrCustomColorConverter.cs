using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace Kanban_App.Converters
{
    public class DeadlineOrCustomColorConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length != 2)
                return Brushes.White;

            if (values[0] is DateTime deadline && values[1] is string customColor)
            {
                if (deadline.Date < DateTime.Today)
                    return Brushes.Red;

                try
                {
                    return (SolidColorBrush)(new BrushConverter().ConvertFrom(customColor));
                }
                catch
                {
                    return Brushes.White;
                }
            }

            return Brushes.White;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
