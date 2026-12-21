using System;
using System.Text.Json;
using Hills;

static class SupplyShiftChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    public static void Run()
    {
        var t=new Town();
        t.Trees.Clear();
        var rack=new Site{Kind=Kind.Woodcutter,X=-7,Z=4,Complete=true,Forester=false};
        var mill=new Site{Kind=Kind.Sawmill,X=-4,Z=-1,Complete=true};
        var quarry=new Site{Kind=Kind.Quarry,X=5,Complete=true,StockTarget=2};
        t.Sites.AddRange(new[]{rack,mill,quarry});
        t.SetStock(Good.Stone,2);
        t.SetStock(Good.Log,0);
        t.SetStock(Good.Plank,0);
        rack.Stores[(int)Good.Log]=1;
        t.SetHaulers(0);
        t.Tick(.05f);
        Check(rack.Shift.Last==SiteActivity.Trees && mill.Shift.Last==SiteActivity.Logs &&
            quarry.Shift.Last==SiteActivity.Target,"Different suppliers have different bottlenecks");
        var fields=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        Town Copy(Town source) => JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(source,fields),fields);
        var control=Copy(t);
        control.Tick(40);
        t.SetHaulers(1);
        t.Tick(.05f);
        Check(mill.Shift.Last==SiteActivity.Delivery && rack.Logs==1,"Booked rack pickup at the destination");
        t.Tick(39.95f);
        Check(mill.Shift.Ticks(SiteActivity.Sawing)>0 && mill.MadeToday==2 && t.Available(Good.Plank)==2 &&
            control.Available(Good.Plank)==0 && control.Sites[1].Logs==1,"One hauler converts the same log into two planks");
        rack.Stores[(int)Good.Log]=Site.LogCapacity;
        t.SetHaulers(0);
        t.Suspend(2);
        quarry.StockTarget=0;
        t.Tick(10);
        Check(rack.Shift.Last==SiteActivity.Rack && mill.Shift.Last==SiteActivity.Paused &&
            quarry.Shift.Ticks(SiteActivity.Quarrying)>0,"Rack capacity, mill pause and quarry production");
        t.DayTick=Town.DaySeconds*20-1;
        t.Tick(.05f);
        var restored=Copy(t);
        Check(restored.ValidEconomy() && restored.Sites[2].PreviousShift.Made==2 &&
            restored.Sites[2].PreviousShift.Observed==1001 && restored.Sites[3].PreviousShift.Made>0 &&
            restored.Sites[1].Shift.Observed==1,"Closed supply day retained across recovery");
        Console.WriteLine("Passed rack, haul intervention, sawmill, quarry, paused orders and supply history.");
    }
}
