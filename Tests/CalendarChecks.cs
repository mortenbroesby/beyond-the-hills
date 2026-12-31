using System;
using Hills;

static class CalendarChecks
{
    public static void Run()
    {
        foreach(string route in CalendarTrial.Routes)
        {
            var t=CalendarTrial.Begin(route);
            CalendarTrial.FirstHalf(route,t);
            var copy=BreadRouteChecks.Copy(t);
            string before=CalendarTrial.Record(route,t);
            Console.WriteLine(before);
            CalendarTrial.Require(CalendarTrial.Record(route,copy)==before,"resume "+route);
            CalendarTrial.Finish(route,t);
            CalendarTrial.Finish(route,copy);
            string after=CalendarTrial.Record(route,t);
            Console.WriteLine(after);
            CalendarTrial.Require(CalendarTrial.Record(route,copy)==after,"continued "+route);
        }
    }
}
