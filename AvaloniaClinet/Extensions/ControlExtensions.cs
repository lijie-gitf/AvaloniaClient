using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    public static class ControlExtensions
    {
        public static T WithAction<T>(this T control, Action<T> action) where T : Control
        {
            action(control);
            return control;
        }
        public static T With<T>(this T control, Action<T> action) where T : Control
        {
            action(control);
            return control;
        }

        public static T Do<T>(this T control, Action<T> action) where T : Control
        {
            action(control);
            return control;
        }

        public static T Configure<T>(this T control, Action<T> action) where T : Control
        {
            action(control);
            return control;
        }
    }

}
