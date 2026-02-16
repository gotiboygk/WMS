using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for DateTimeExtension
/// </summary>

namespace Utilities.Extensions
{
    public static class DateTimeExtension
    {
        public static int GetCurrentYear(this DateTime Time)
        {
            return Time.Year;
        }
        public static int GetCurrentWeek(this DateTime Time, System.Globalization.CultureInfo CultureInfo)
        {
            var myCal = CultureInfo.Calendar;
            var myCWR = CultureInfo.DateTimeFormat.CalendarWeekRule;
            var myFirstDOW = CultureInfo.DateTimeFormat.FirstDayOfWeek;

            return myCal.GetWeekOfYear(Time, myCWR, myFirstDOW);
        }
        public static int GetCurrentWeek(this DateTime Time)
        {
            return Time.GetCurrentWeek(new System.Globalization.CultureInfo("en-US"));
        }
    }
}
