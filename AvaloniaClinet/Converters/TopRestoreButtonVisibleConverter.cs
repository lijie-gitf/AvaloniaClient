using Avalonia.Controls;
using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Converters
{
    public class TopRestoreButtonVisibleConverter : IMultiValueConverter
    {
        public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values.Count > 1)
            {
                if (values[0] is WindowState windowState)
                {
                 
                        if (values[1] is LoginWindow)
                        {
                            return false;
                        }
                      
                            switch (windowState)
                            {
                                case WindowState.Normal:
                                    return false;
                                default:
                                    return true;
                            }
                        
                    
                }
               
               

            }
            return true;
        }
    }
}
