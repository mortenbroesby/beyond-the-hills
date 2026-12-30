using System;
using System.Text.Json;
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

    public static void Run()
    {
        ServiceBoundary();
        Console.WriteLine("Passed service boundary, pause and fixed step batching.");
    }
}
