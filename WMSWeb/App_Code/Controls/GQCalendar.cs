using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

/// <summary>
/// Summary description for GQCalendar
/// </summary>
public class GQCalendar
{
	public GQCalendar()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    private static DateTime ReferenceDate = DateTime.Now;

    public static int Year
    {
        get{return ReferenceDate.Year;}
    }

    public static int Month
    {
        get {return ReferenceDate.Month;}
    }

    
    public static int Day
    {
        get {return ReferenceDate.Day;}
    }
    
    public static void SetReferenceDate(DateTime rDay)
    {
        ReferenceDate = rDay;
    }
    
    public static int Week
    {
        get{
             DateTime firstDayOfYear = new DateTime(Year, 1, 1);
            System.DayOfWeek day  = firstDayOfYear.DayOfWeek;
            DateTime firstWeekSaturday;

            if (day == DayOfWeek.Saturday) 
                firstWeekSaturday = firstDayOfYear;
            else if (day == DayOfWeek.Sunday) 
                firstWeekSaturday = firstDayOfYear.Add(new System.TimeSpan(6, 0, 0, 0, 0));
            else if (day == DayOfWeek.Monday) 
                firstWeekSaturday = firstDayOfYear.Add(new System.TimeSpan(5, 0, 0, 0, 0));
            else if (day == DayOfWeek.Tuesday) 
                firstWeekSaturday = firstDayOfYear.Add(new System.TimeSpan(4, 0, 0, 0, 0));
            else if (day == DayOfWeek.Wednesday) 
                firstWeekSaturday = firstDayOfYear.Add(new System.TimeSpan(3, 0, 0, 0, 0));
            else if (day == DayOfWeek.Thursday) 
                firstWeekSaturday = firstDayOfYear.Add(new System.TimeSpan(2, 0, 0, 0, 0));
            else
                firstWeekSaturday = firstDayOfYear.Add(new System.TimeSpan(1, 0, 0, 0, 0));
            

            TimeSpan dayDifference  = ReferenceDate.Subtract(firstWeekSaturday);

            return Convert.ToInt32(Math.Ceiling(dayDifference.TotalDays / 7));
        }
    }
   

    public static DateTime ReferenceWeekStart
    {
        get
        {
            if (ReferenceDate.DayOfWeek == DayOfWeek.Saturday)
                return new DateTime(Year, Month, Day);
            else if (ReferenceDate.DayOfWeek == DayOfWeek.Sunday)
                return new DateTime(Year, Month, Day - 1);
            else if (ReferenceDate.DayOfWeek == DayOfWeek.Monday)
                return new DateTime(Year, Month, Day - 2);
            else if (ReferenceDate.DayOfWeek == DayOfWeek.Tuesday)
                return new DateTime(Year, Month, Day - 3);
            else if (ReferenceDate.DayOfWeek == DayOfWeek.Wednesday)
                return new DateTime(Year, Month, Day - 4);
            else if (ReferenceDate.DayOfWeek == DayOfWeek.Thursday)
                return new DateTime(Year, Month, Day - 5);
            else if (ReferenceDate.DayOfWeek == DayOfWeek.Friday)
                return new DateTime(Year, Month, Day - 6);
            return new DateTime(Year, Month, Day);
        }
    }

    public static DateTime ReferenceWeekEnd
    {
        get
        {
            return ReferenceWeekStart.Add(new TimeSpan(7, 0, 0, 0));
        }
    }

}
