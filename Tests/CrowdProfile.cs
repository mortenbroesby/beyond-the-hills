using System;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Hills;

static class CrowdProfile
{
    static readonly JsonSerializerOptions Fields=new JsonSerializerOptions { IncludeFields=true,IgnoreReadOnlyProperties=true };

    public static void Run()
    {
        BreadRouteChecks.GatePickup(true);
        var waiting=BreadRouteChecks.Chain(false);
        var mill=waiting.Sites[2];
        mill.Ready=Good.Flour;
        mill.ReadyCount=1;
        if(!waiting.AssignHut(2,5)) throw new Exception("Appoint the miller");
        waiting.Workers[5].Task=Work.Sleeping;
        waiting.ProfileWaitingPickup(mill);
        foreach(var scenario in new[]{"opening","crowded","rush"})
        {
            Measure(scenario,false);
            Measure(scenario,true);
        }
    }

    static void Measure(string scenario,bool report)
    {
        var t=scenario=="rush" ? Town.BuildingRush() : scenario=="crowded" ? Town.CrowdedValley() : Town.NewValley(32,mode:Difficulty.Easy);
        if(scenario=="opening") { t.DayTick=Town.DaySeconds*20/4; t.ReleaseControl(); }
        int residents=t.Villagers;
        var ticks=new long[Town.DaySeconds*20];
        using var state=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        long total=0,bytes=0;
        int fetch=0;
        for(int i=0;i<ticks.Length;i++)
        {
            long startBytes=GC.GetAllocatedBytesForCurrentThread();
            long start=Stopwatch.GetTimestamp();
            t.Tick(.05f);
            ticks[i]=Stopwatch.GetTimestamp()-start;
            bytes+=GC.GetAllocatedBytesForCurrentThread()-startBytes;
            total+=ticks[i];
            foreach(var worker in t.Workers) if(worker.Task==Work.FetchFood) fetch++;
            if((i+1)%200==0) state.AppendData(JsonSerializer.SerializeToUtf8Bytes(t,Fields));
        }
        if(!report) return;
        Array.Sort(ticks);
        double us=1e6/Stopwatch.Frequency;
        Console.WriteLine(FormattableString.Invariant(
            $"scenario={scenario} residents={residents} ticks={ticks.Length} ms={total*us/1000:F1} p99_us={ticks[ticks.Length*99/100-1]*us:F1} max_us={ticks[^1]*us:F1} bytes={bytes} fetch_ticks={fetch} fed={t.LastSupper} baked={t.Yesterday.Baked+t.Today.Baked} state={Convert.ToHexString(state.GetHashAndReset())}"));
    }
}

namespace Hills
{
    public partial class Town
    {
        // Isolate repeated decisions at one unchanged site. No clock advances.
        internal void ProfileWaitingPickup(Site mill)
        {
            const int count=20000;
            for(int i=0;i<100;i++) SendFood(mill);
            long bytes=GC.GetAllocatedBytesForCurrentThread();
            long start=Stopwatch.GetTimestamp();
            for(int i=0;i<count;i++) SendFood(mill);
            long elapsed=Stopwatch.GetTimestamp()-start;
            bytes=GC.GetAllocatedBytesForCurrentThread()-bytes;
            if(mill.ReadyCount!=1 || mill.Observation!=SiteActivity.Pickup || FoodDelivery.Reserved(Workers,3))
                throw new Exception("Waiting must not reserve an oven or load flour");
            Console.WriteLine(FormattableString.Invariant(
                $"waiting={count} ms={elapsed*1000.0/Stopwatch.Frequency:F2} bytes={bytes}"));
        }
    }
}
