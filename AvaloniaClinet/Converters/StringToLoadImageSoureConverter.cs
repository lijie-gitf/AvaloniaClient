using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Converters
{
    public class StringToLoadImageSoureConverter: IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null)
            {
                if (parameter is string param)
                {
                    return new Bitmap(AssetLoader.Open(new Uri(param)));
                }
               
            }
            if (value is string path)
            {
                try
                {
                    if (!File.Exists(path))
                    {
                        {
                            if (parameter is string param)
                            {
                                return new Bitmap(AssetLoader.Open(new Uri(param)));
                            }

                        }
                    }
                    else {
                        return new Bitmap(path);
                    }
                    
                  
                   
                }
                catch
                {
                    return null;
                }
            }
            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
