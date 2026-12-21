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

    public static void Run()
    {
        var t=new Town();
        var a=new Site{Kind=Kind.Bakery,X=-5,Complete=true};
        var b=new Site{Kind=Kind.Bakery,X=5,Complete=true};
        t.Sites.Add(a);
        t.Sites.Add(b);
        void Step() => t.Tick(.05f);
        Step();
        Check(a.Shift.Last==BreadWork.Flour && b.Shift.Last==BreadWork.Flour,"No flour in either oven");
        t.SetStock(Good.Flour,1);
        foreach(var w in t.Workers) w.Task=Work.Standby;
        Step();
        Check(a.Shift.Last==BreadWork.Labour && b.Shift.Last==BreadWork.Labour,"Ingredient present without staff");
        t.Workers[0].Task=Work.Idle;
        Step();
        Check(a.Shift.Last==BreadWork.Delivery && b.Shift.Last==BreadWork.Flour,"One load cannot supply both ovens");
        t.Suspend(2);
        t.Tick(16);
        Check(a.Shift.Ticks(BreadWork.Baking)>0 && b.Shift.Ticks(BreadWork.Paused)==320 &&
            t.Today.Time.Sum()==2*t.DayTick,"Each oven sampled once through the handoff");
        Check(a.Shift.Ticks(BreadWork.Pickup)>0,"Waiting for a spare carrier");
        t=new Town();
        a=new Site{Kind=Kind.Bakery,X=-5,Complete=true,StockTarget=2};
        t.Sites.Add(a);
        t.SetStock(Good.Bread,2);
        Step();
        Check(a.Shift.Last==BreadWork.Target,"Player target reached");
        a.StockTarget=0;
        t.SetStock(Good.Bread,20);
        Step();
        Check(a.Shift.Last==BreadWork.Stocked,"Automatic limit");
        t.SetStock(Good.Bread,t.Available(Good.Bread)+t.SpaceFor(Good.Bread));
        Step();
        Check(a.Shift.Last==BreadWork.Full,"Physical capacity");
        a.Ready=Good.Bread;
        a.ReadyCount=1;
        Step();
        Check(a.Shift.Last==BreadWork.Full && a.Shift.Time.Sum()==4,"Output blocked on rack");
        a.ReachableAtRevision=-1;
        a.BlockedAtRevision=t.MapRevision;
        Step();
        Check(a.Shift.Last==BreadWork.Route,"Unreachable gate");
        t=BreadRouteChecks.Chain(true);
        Check(t.AssignHut(1,1,true) && t.AssignHut(2,2),"Named harvester and miller");
        t.Tick(60);
        var farm=t.Sites[1];
        var mill=t.Sites[2];
        Check(farm.Shift.Ticks(BreadWork.Fieldwork)>0 && mill.Shift.Ticks(BreadWork.Milling)>0 &&
            t.Sites[3].Shift.Ticks(BreadWork.Delivery)>0,"Trace the local bread chain");
        for(int i=1;i<=3;i++) Check(t.Sites[i].Shift.Time.Sum()==1200,"One observation per completed site and tick");
        t.DayTick=Town.DaySeconds*20-1;
        Step();
        var fields=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        var copy=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,fields),fields);
        Check(copy.ValidEconomy() && copy.Sites[2].PreviousShift.Time.SequenceEqual(mill.PreviousShift.Time) &&
            copy.Sites[2].Shift.Time.Sum()==1 && copy.Sites[2].PreviousShift.Time.Sum()==1200,"Dawn and restore");
        copy.Sites[1].Shift.Time[0]=int.MaxValue;
        Check(!copy.ValidEconomy(),"Reject impossible shift");
        copy.Sites[1].Shift.Time=null;
        Check(!copy.ValidEconomy(),"Reject missing shift");
        Console.WriteLine("Passed per-site bread activity, competing ovens, named workers, capacity and restore.");
    }
}
