using System;
using Hills;

static class StoneCircleChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Stone circle: "+detail);
    }

    static void Calendar(Town t,bool shortYear)
    {
        t.ShortFirstYear=shortYear;
        for(int day=1;day<=112;day++)
        {
            t.Day=day;
            var reading=t.CircleReading();
            Check(reading.HasValue && t.RuneDay==0,"read without choosing");
            var expected=(0,Weather.Clear);
            for(int offset=1;offset<=7;offset++)
            {
                t.Day=day+offset;
                if(t.WeatherToday==Weather.Clear) continue;
                expected=(offset,t.WeatherToday);
                break;
            }
            Check(reading.Value==expected,$"calendar {shortYear} day {day}");
        }
    }

    public static void Run()
    {
        foreach(bool village in new[]{false,true})
        {
            var t=Town.RiverMeadow(9,Difficulty.Normal,village);
            if(village) Check(t.TakeControl(t.Player),"guide Runa");
            Check(t.CircleReading()==null && t.MoveTo(t.RuneX,t.RuneZ+1)=="","no remote reading");
            for(int i=0;i<2400 && t.HasTarget;i++) t.Tick(.05f);
            Check(t.AtRune && t.RuneDay==0,"discovery");
            Calendar(BreadRouteChecks.Copy(t),false);
            Calendar(BreadRouteChecks.Copy(t),true);
            var full=BreadRouteChecks.Copy(t);
            Array.Fill(full.Workers[full.Player].Slots,new PackSlot {Good=Good.Log,Count=1});
            Array.Fill(full.Discovered,-1);
            Check(!full.ChooseRune(RuneGift.Cache) && !full.ChooseRune(RuneGift.Sight) && full.RuneDay==0,"blocked");
            foreach(var gift in new[]{RuneGift.Cache,RuneGift.Sight})
            {
                var branch=BreadRouteChecks.Copy(t);
                Check(branch.ChooseRune(gift) && branch.RuneDay==t.Day,"gift "+gift);
                var later=BreadRouteChecks.Copy(branch);
                Check(SettlementCheckpoint.Accepts(later,false),"restore");
                later.Day+=later.DaysToChange;
                Check(later.CurrentSeason==Season.Summer && later.RuneSeason==Season.Spring &&
                    later.Rune==gift && !later.ChooseRune(RuneGift.Cache) && !later.ChooseRune(RuneGift.Sight),"memory");
                branch.RuneDay=0;
                Check(!SettlementCheckpoint.Accepts(branch,false),"missing day");
                branch.RuneDay=t.Day+1;
                Check(!SettlementCheckpoint.Accepts(branch,false),"future day");
            }
            t.RuneDay=t.Day;
            Check(!SettlementCheckpoint.Accepts(t,false),"unearned day");
        }
        Console.WriteLine("Passed 448 stone circle readings, gift branches and recovery.");
    }
}
