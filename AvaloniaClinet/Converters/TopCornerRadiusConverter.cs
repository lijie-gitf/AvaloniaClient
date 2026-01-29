using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using AvaloniaClinet.Views;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Converters
{
    /// <summary>
    /// topview圆角转换器
    /// </summary>
    public class TopCornerRadiusConverter : IMultiValueConverter
    {
        public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values.Count > 1)
            {

                if (values[0] is WindowState windowState)
                {
                    if (values[1] is LoginWindow)
                    {
                        return new CornerRadius(10, 10, 0, 0);
                    }
                    else if (values[1] is MainWindow)
                    {
                        switch (windowState)
                        {
                            case WindowState.Maximized:
                                return new CornerRadius(0, 0, 0, 0);
                            case WindowState.Normal:
                                return new CornerRadius(0, 10, 0, 0);
                            default:
                                return new CornerRadius(0, 0, 0, 0);
                        }
                    }
                    else {
                        switch (windowState)
                        {
                            case WindowState.Maximized:
                                return new CornerRadius(0, 0, 0, 0);
                            case WindowState.Normal:
                                return new CornerRadius(10, 10, 10, 10);
                            default:
                                return new CornerRadius(0, 0, 0, 0);
                        }
                    }

         

                }


            }
            return new CornerRadius(10, 10, 10, 10);
        }
    }
}
