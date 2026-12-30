using System;
using System.Text.Json;
using System.Linq;
using Hills;

static class DecisionChecks
{
    static readonly JsonSerializerOptions Fields=new() { IncludeFields=true,IgnoreReadOnlyProperties=true };
    static string State(Town t) => JsonSerializer.Serialize(t,Fields);

    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception(detail);
    }

    static Town AtHall(int handoff)
    {
        var t=new Town { DayTick=handoff-1, PackedSupper=false };
        t.SetStock(Good.Bread,0);
        if(handoff>Town.SupperTick)
        {
            t.DayTick=Town.SupperTick-1;
            t.Tick(.05f);
            Check(t.LastDiners==t.Villagers,"The late handoff must follow actual service");
        }
        var w=t.Workers[1];
        w.X=t.HomeX;
        w.Z=t.HomeZ;
        w.Cargo=Good.Bread;
        w.GoHome();
        return t;
    }

    static void ServiceBoundary()
    {
        foreach(int delta in new[]{-1,0,1})
        {
            var t=AtHall(Town.SupperTick+delta);
            var prior=State(t);
            t.Tick(0);
            Check(State(t)==prior,"Pause changed the pending handoff");
            t.Tick(.05f);
            Check(t.Workers[1].Cargo==Good.None && t.Available(Good.Bread)==1,"Loaf must reach the Hall");
            if(delta<0) t.Tick(.05f);
            Check(t.LastSupper==(delta<0 ? 2 : 0) && t.Available(Good.Bread)==(delta<0 ? 0 : 1),
                "Supper must precede delivery in the same step");
        }
        var batch=AtHall(Town.SupperTick-1);
        var steps=AtHall(Town.SupperTick-1);
        batch.Tick(.5f);
        for(int i=0;i<10;i++) { steps.Tick(0); steps.Tick(.05f); }
        Check(State(batch)==State(steps),"A time partition changed supper or worker progress");
    }

    static void ContestedMill()
    {
        var t=BreadRouteChecks.Chain(false);
        var first=t.Sites[1];
        var second=new Site { Kind=Kind.Farm, Complete=true, X=5, Z=5 };
        t.Sites.Add(second);
        first.Ready=second.Ready=Good.Grain;
        first.ReadyCount=second.ReadyCount=1;
        t.Observation=new DecisionTrace(64);
        t.SendForTest(first);
        t.SendForTest(second);
        var assigned=t.Workers.Single(w=>w.SiteIndex==2 && w.Task==Work.FetchFood);
        Check(assigned.PickupX==first.X && t.Observation.Saw(2,Town.FoodOption.Reserved),
            "The second farm must see the first carrier's claim");
        // Capture the reserved mill before releasing it in the same step. A route
        // change in the busy village should not remove this regression case.
        t.Observation.Begin(t);
        assigned.GoHome();
        Check(t.ReceiverForTest(second)==2 && t.Observation.Saw(2,Town.FoodOption.Selected),
            "Released mill must be immediately available");
        Check(t.Observation.FirstMismatch==(t.Day,t.DayTick,2,true,false),
            "A live mill release must supersede its start-of-step reservation");
        t.HaulPriority=2;
        Check(t.ReceiverForTest(second)==2 && t.Observation.Saw(2,Town.FoodOption.Priority),
            "Priority must be distinguishable from ordinary selection");
        t.Observation=null;
        // Warm the same loop and both counter reads before the measured batch.
        ReceiverBatch(t,second);
        long bytes=ReceiverBatch(t,second);
        Check(bytes==0,$"Disabled receiver trace allocated {bytes} bytes in 100 queries");
    }

    static long ReceiverBatch(Town t,Site source)
    {
        long before=GC.GetAllocatedBytesForCurrentThread();
        for(int i=0;i<100;i++)
            if(t.ReceiverForTest(source)!=2) throw new Exception("Priority receiver changed");
        return GC.GetAllocatedBytesForCurrentThread()-before;
    }

    static Town Opening()
    {
        var t=Town.NewValley(32,mode:Difficulty.Easy);
        t.DayTick=Town.DaySeconds*20/4;
        t.ReleaseControl();
        return t;
    }

    static void CompareDay(string scenario,Func<Town> start)
    {
        var control=start();
        var observed=start();
        var batched=start();
        var trace=observed.Observation=new DecisionTrace(16384);
        var small=batched.Observation=new DecisionTrace(2);
        // Compare public save fields, including clocks, seeds and live claims.
        const int interval=200;
        for(int tick=0;tick<Town.DaySeconds*20;tick+=interval)
        {
            for(int i=0;i<interval;i++)
            {
                control.Tick(.05f);
                observed.Tick(.05f);
            }
            batched.Tick(0);
            batched.Tick(interval/20f);
            var expected=State(control);
            Check(State(observed)==expected && State(batched)==expected,
                $"{scenario} diverged at {tick+interval}");
        }
        Check(trace.Steps==4800 && small.Steps==trace.Steps,"Wrong number of observed steps");
        Check(trace.Dropped==0,"Increase the comparison buffer for this fixture");
        Check(trace.Count+trace.Dropped==small.Count+small.Dropped &&
            trace.Queries==small.Queries && trace.FirstMismatch==small.FirstMismatch,
            "Trace capacity changed the observations");
        for(int i=0;i<small.Count;i++) Check(trace.Records[i]==small.Records[i],"Lost the first decisions");
        if(scenario=="rush")
            Check(small.Dropped>0 && small.Count==2,"Trace never saturated");
        Console.WriteLine($"{scenario} changed={trace.Changed} during={trace.During} queries={trace.Queries} stale={trace.Mismatches} retained={trace.Count} dropped={trace.Dropped}");
    }

    public static void Run()
    {
        ServiceBoundary();
        ContestedMill();
        CompareDay("opening",Opening);
        CompareDay("crowded",()=>Town.CrowdedValley());
        CompareDay("rush",()=>Town.BuildingRush());
        Console.WriteLine("Passed service boundary, pause and fixed step batching.");
    }
}

namespace Hills
{
    public partial class Town
    {
        internal void SendForTest(Site site) => SendFood(site);
        internal int ReceiverForTest(Site site) => Customer(site,site.Ready);
    }
}
