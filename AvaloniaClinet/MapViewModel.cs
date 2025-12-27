using System;
using System.Collections.Concurrent;

namespace AvaloniaClinet
{
    /// <summary>
    /// 维护mode和view的关系
    /// </summary>
    public class MapViewModel
    {
        private static ConcurrentDictionary<string, Type> keyValuePairs = new ConcurrentDictionary<string, Type>();

        public static void AddMapViewMode(Type model, Type view)
        {

            keyValuePairs.AddOrUpdate(model.FullName, view, (key, value) =>
            {
                return value;
            });
        }

        public static Type GetView(string key)
        {
            return keyValuePairs[key];
        }
    }
}
