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
        foreach(bool crowded in new[]{false,true})
        {
            Measure(crowded,false);
            Measure(crowded,true);
        }
    }

    static void Measure(bool crowded,bool report)
    {
        var t=crowded ? Town.CrowdedValley() : Town.NewValley(32,mode:Difficulty.Easy);
        if(!crowded) { t.DayTick=Town.DaySeconds*20/4; t.ReleaseControl(); }
        int residents=t.Villagers;
        var ticks=new long[Town.DaySeconds*20];
        using var state=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        long total=0,bytes=0;
        for(int i=0;i<ticks.Length;i++)
        {
            long startBytes=GC.GetAllocatedBytesForCurrentThread();
            long start=Stopwatch.GetTimestamp();
            t.Tick(.05f);
            ticks[i]=Stopwatch.GetTimestamp()-start;
            bytes+=GC.GetAllocatedBytesForCurrentThread()-startBytes;
            total+=ticks[i];
            if((i+1)%200==0) state.AppendData(JsonSerializer.SerializeToUtf8Bytes(t,Fields));
        }
        if(!report) return;
        Array.Sort(ticks);
        double us=1e6/Stopwatch.Frequency;
        Console.WriteLine(FormattableString.Invariant(
            $"residents={residents} ticks={ticks.Length} ms={total*us/1000:F1} p99_us={ticks[ticks.Length*99/100-1]*us:F1} max_us={ticks[^1]*us:F1} bytes={bytes} state={Convert.ToHexString(state.GetHashAndReset())}"));
    }
}
