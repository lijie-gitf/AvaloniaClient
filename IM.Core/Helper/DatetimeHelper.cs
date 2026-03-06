using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Helper
{
    public class DatetimeHelper
    {
        public static DateTime ConvertTimestampDateTime(long timestamp)
        {
            DateTimeOffset utc = DateTimeOffset.FromUnixTimeMilliseconds(timestamp);
            string tzId = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "China Standard Time" : "Asia/Shanghai";
            TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById(tzId);
            DateTime beijingTime2 = TimeZoneInfo.ConvertTime(utc, tz).DateTime;
            return beijingTime2;
        }
    }
}
