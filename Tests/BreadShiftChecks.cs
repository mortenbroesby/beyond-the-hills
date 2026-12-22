using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class BreadShiftChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static void LowReserves(bool flour)
    {
        var t=Town.BreadValley(flour);
        var oven=t.StalledBakery();
        Check(t.ValidBridges() && t.ValidHomes() && t.ValidEconomy() && t.ValidHauling() &&
            t.FullSuppers()==1 && t.CoveredAtNextSupper()==8 && oven!=null &&
            oven.Shift.Last==(flour ? SiteActivity.Flour : SiteActivity.Labour),"Last supper warning");
        var mixed=BreadRouteChecks.Copy(t);
        Check(mixed.LoavesShortForTwo()==4,"One supper left");
        mixed.Fish=1;
        Check(mixed.LoavesShortForTwo()==4 && mixed.Fish==1,"Odd portion stays in first meal");
        mixed.Berries=1;
        Check(mixed.LoavesShortForTwo()==3 && mixed.Available(Good.Bread)==4,"Fruit and fish save one loaf");
        int bakery=t.Sites.IndexOf(oven),mill=t.Sites.FindIndex(s=>s.Kind==Kind.Windmill);
        foreach(string choice in new[]{"wait","mill","bakery"})
        {
            var play=BreadRouteChecks.Copy(t);
            Check(play.StalledBakery()?.Number==oven.Number,"Same bakery after restore");
            if(choice=="mill") play.Suspend(mill);
            if(choice=="bakery") play.Prioritize(bakery);
            play.Tick((Town.SupperTick-play.DayTick)/20f);
            Check(play.LastSupper==8,"First meal secured");
            play.Tick(Town.DaySeconds);
            Console.WriteLine($"{oven.Shift.Last} / {choice} second supper {play.LastSupper} of {play.LastDiners}");
            Check(play.LastSupper==(choice==(flour?"mill":"bakery") ? 8 : 0),"Different remedy for "+oven.Shift.Last);
        }
    }

    public static void Delays()
    {
        LowReserves(true);
        LowReserves(false);
        foreach(bool shortage in new[]{true,false})
        {
            var t=new Town {DayTick=Town.SupperTick-800};
            t.SetStock(Good.Grain,1);
            t.SetStock(Good.Flour,shortage ? 0 : 1);
            t.Sites.Add(new Site {Kind=Kind.Windmill,X=0,Z=-5,Complete=true,Suspended=true});
            t.Sites.Add(new Site {Kind=Kind.Quarry,X=-5,Z=0,Complete=true});
            t.Sites.Add(new Site {Kind=Kind.Bakery,X=5,Z=0,Complete=true});
            if(!shortage)
            {
                t.Prioritize(2);
                for(int i=1;i<t.Workers.Count;i++) t.Workers[i].Task=Work.Standby;
            }
            t.Tick(1);
            var delay=shortage ? SiteActivity.Flour : SiteActivity.Labour;
            Check(t.Sites[3].Shift.Last==delay && t.Available(Good.Bread)==0,"Expected "+delay);
            var control=BreadRouteChecks.Copy(t);
            var action=BreadRouteChecks.Copy(t);
            if(shortage) action.Suspend(1);
            else action.Prioritize(3);
            int Deliver(Town branch)
            {
                int first=-1;
                while(branch.DayTick<Town.SupperTick)
                {
                    if(first<0 && branch.Available(Good.Bread)>0) first=branch.DayTick;
                    branch.Tick(.05f);
                }
                return first;
            }
            int late=Deliver(control),early=Deliver(action);
            int before=control.Sites[3].Shift.Ticks(delay),after=action.Sites[3].Shift.Ticks(delay);
            Console.WriteLine($"{delay} ticks {before} → {after}, first loaf {late} → {early}, fed {control.LastSupper} → {action.LastSupper}");
            Check(late<0 && early>0 && before>after && control.LastSupper==0 && action.LastSupper==4,"Resolve "+delay);
        }
    }

    public static void Run()
    {
        var t=new Town();
        var a=new Site{Kind=Kind.Bakery,X=-5,Complete=true};
        var b=new Site{Kind=Kind.Bakery,X=5,Complete=true};
        t.Sites.Add(a);
        t.Sites.Add(b);
        void Step() => t.Tick(.05f);
        Check(t.StalledBakery()==null,"An empty shift has no observation");
        Step();
        Check(a.Shift.Last==SiteActivity.Flour && b.Shift.Last==SiteActivity.Flour,"No flour in either oven");
        t.SetStock(Good.Flour,1);
        foreach(var w in t.Workers) w.Task=Work.Standby;
        Step();
        Check(a.Shift.Last==SiteActivity.Labour && b.Shift.Last==SiteActivity.Labour,"Ingredient present without staff");
        t.Workers[0].Task=Work.Idle;
        var fields=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        var start=JsonSerializer.Serialize(t,fields);
        var ordered=JsonSerializer.Deserialize<Town>(start,fields);
        var ordinary=JsonSerializer.Deserialize<Town>(start,fields);
        ordered.Prioritize(2);
        ordered.Tick(16);
        ordinary.Tick(16);
        Check(ordered.Sites[1].MadeToday==0 && ordered.Sites[2].MadeToday==2,
            "Work first directs the only flour to the second oven");
        Step();
        Check(t.StalledBakery()==b && a.Shift.Last==SiteActivity.Delivery && b.Shift.Last==SiteActivity.Flour,"One load cannot supply both ovens");
        Check(ordinary.Sites[1].MadeToday==2 && ordinary.Sites[2].MadeToday==0,
            "Without intervention the same flour and worker supply the first oven");
        t.Suspend(2);
        t.Tick(16);
        Check(a.Shift.Ticks(SiteActivity.Baking)>0 && b.Shift.Ticks(SiteActivity.Paused)==320 &&
            t.Today.Time.Sum()==2*t.DayTick,"Each oven sampled once through the handoff");
        Check(a.Shift.Ticks(SiteActivity.Pickup)>0,"Waiting for a spare carrier");
        t=new Town();
        a=new Site{Kind=Kind.Bakery,X=-5,Complete=true,StockTarget=2};
        t.Sites.Add(a);
        t.SetStock(Good.Bread,2);
        Step();
        Check(a.Shift.Last==SiteActivity.Target,"Player target reached");
        a.StockTarget=0;
        t.SetStock(Good.Bread,20);
        Step();
        Check(a.Shift.Last==SiteActivity.Stocked,"Automatic limit");
        t.SetStock(Good.Bread,t.Available(Good.Bread)+t.SpaceFor(Good.Bread));
        Step();
        Check(a.Shift.Last==SiteActivity.Full,"Physical capacity");
        a.Ready=Good.Bread;
        a.ReadyCount=1;
        Step();
        Check(a.Shift.Last==SiteActivity.Full && a.Shift.Time.Sum()==4,"Output blocked on rack");
        a.ReachableAtRevision=-1;
        a.BlockedAtRevision=t.MapRevision;
        Step();
        Check(a.Shift.Last==SiteActivity.Route,"Unreachable gate");
        t=BreadRouteChecks.Chain(true);
        Check(t.AssignHut(1,1,true) && t.AssignHut(2,2),"Named harvester and miller");
        t.Tick(60);
        var farm=t.Sites[1];
        var mill=t.Sites[2];
        Check(farm.Shift.Ticks(SiteActivity.Fieldwork)>0 && mill.Shift.Ticks(SiteActivity.Milling)>0 &&
            t.Sites[3].Shift.Ticks(SiteActivity.Delivery)>0,"Trace the local bread chain");
        for(int i=1;i<=3;i++) Check(t.Sites[i].Shift.Time.Sum()==1200,"One observation per completed site and tick");
        int flour=mill.MadeToday;
        Check(flour>0 && mill.Shift.Working>0 && mill.EarlierShift.Observed==0,"First partial mill day");
        t.DayTick=Town.DaySeconds*20-1;
        Step();
        var copy=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,fields),fields);
        Check(copy.ValidEconomy() && copy.Sites[2].PreviousShift.Time.SequenceEqual(mill.PreviousShift.Time) &&
            copy.Sites[2].Shift.Time.Sum()==1 && copy.Sites[2].PreviousShift.Time.Sum()==1200,"Dawn and restore");
        copy.Sites[1].Shift.Time[0]=int.MaxValue;
        Check(!copy.ValidEconomy(),"Reject impossible shift");
        copy.Sites[1].Shift.Time=null;
        Check(!copy.ValidEconomy(),"Reject missing shift");
        t.Suspend(2);
        t.Tick(5);
        t.DayTick=Town.DaySeconds*20-1;
        Step();
        copy=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,fields),fields);
        var saved=copy.Sites[2];
        Check(copy.ValidEconomy() && saved.EarlierShift.Made==flour && saved.EarlierShift.Observed==1200 &&
            saved.PreviousShift.Made==0 && saved.PreviousShift.Observed==101 && saved.Shift.Observed==1,
            "Two closed shifts survive another dawn without counting today");
        saved.EarlierShift.Made=-1;
        Check(!copy.ValidEconomy(),"Reject invalid historical output");
        saved.EarlierShift=null;
        Check(!copy.ValidEconomy(),"Reject missing comparison");
        Console.WriteLine("Passed per-site bread activity, competing ovens, named workers, capacity and restore.");
    }
}
