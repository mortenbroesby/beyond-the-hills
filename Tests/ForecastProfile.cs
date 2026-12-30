using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Hills;

// The decision fixture stays fixed so the same trips are feasible on every sample.
// The tick fixture advances independently, including ordinary dispatch and movement.
static class ForecastProfile
{
    internal static Town Offers(int adults,bool capacity)
    {
        var t=BreadRouteChecks.LateFlour(out _);
        if(adults==32)
        {
            var crowd=Town.CrowdedValley();
            t.Workers=crowd.Workers;
            t.Player=crowd.Player;
            foreach(var w in t.Workers)
            {
                w.X=t.HomeX;
                w.Z=t.HomeZ;
            }
        }
        t.SetStock(Good.Plank,0);
        t.Sites.Add(new Site {Kind=Kind.Woodcutter,X=-6,Z=-5,Complete=true});
        t.Sites[4].Stores[(int)Good.Log]=2;
        t.Sites.Add(new Site {Kind=Kind.Sawmill,X=0,Z=-5,Complete=true});
        t.Sites.Add(new Site {Kind=Kind.Cottage,X=5,Z=-5});
        if(capacity) Pad(t,749);
        t.Sites.Add(new Site {Kind=Kind.Cottage,X=-10,Z=-5});
        return t;
    }

    static void Pad(Town t,int size)
    {
        for(int i=0;t.Sites.Count<size;i++)
            t.Sites.Add(new Site {Kind=Kind.Woodcutter,Complete=true,Suspended=true,
                X=-30-5*(i%30),Z=30+5*(i/30)});
    }

    internal static BatchCrew Crew(Town t) => new BatchCrew(t.Workers[0],t.Workers[1],t.Workers[2]);

    static int Query(Town t,int mode)
    {
        int last=t.Sites.Count-1;
        var claims=t.Claims;
        int result=claims.FreeLogs(t.Sites[4])+claims.Inbound(Good.Bread)+claims.Materials(last).Planks+
            (claims.FoodReceiverBusy(3) ? 1 : 0)+(claims.TimberStopBusy(5) ? 1 : 0);
        if(mode==0) return result;
        var crew=Crew(t);
        const int end=Town.SupperTick;
        if(mode==2)
        {
            var food=t.CompareOvens(1,stackalloc int[]{2,3},crew,end);
            var timber=t.CompareProjects(4,5,stackalloc int[]{6,last},crew,end,BatchDrive.Hand);
            return result+food[0].First+food[1].First+timber[0].First+timber[1].First;
        }
        var a=t.ForecastBread(1,2,crew,end);
        var b=t.ForecastBread(1,3,crew,end);
        var c=t.ForecastPlank(4,5,6,crew,end,BatchDrive.Hand);
        var d=t.ForecastPlank(4,5,last,crew,end,BatchDrive.Hand);
        if(a.Status!=BatchStatus.Conditional || b.Status!=BatchStatus.Conditional ||
            c.Status!=BatchStatus.Conditional || d.Status!=BatchStatus.Conditional)
            throw new Exception($"Missing comparison {a.Limit} {b.Limit} {c.Limit} {d.Limit}");
        return result+a.First+b.First+c.First+d.First;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static Town Restored(Town t,out long retained)
    {
        var warm=BreadRouteChecks.Copy(t);
        Query(warm,1);
        long before=GC.GetTotalMemory(true);
        var copies=new Town[4];
        for(int i=0;i<copies.Length;i++)
        {
            copies[i]=BreadRouteChecks.Copy(t);
            Query(copies[i],2);
        }
        retained=(GC.GetTotalMemory(true)-before)/copies.Length;
        GC.KeepAlive(t);
        GC.KeepAlive(warm);
        return copies[0];
    }

    static void Measure(Town offers,Town live,int mode,int count,int pair)
    {
        var times=new long[count];
        int sum=0;
        long bytes=0;
        for(int i=0;i<count;i++)
        {
            long baseline=GC.GetAllocatedBytesForCurrentThread();
            long start=Stopwatch.GetTimestamp();
            if(live!=null) live.Tick(.05f);
            sum+=Query(offers,mode);
            times[i]=Stopwatch.GetTimestamp()-start;
            bytes+=GC.GetAllocatedBytesForCurrentThread()-baseline;
        }
        if(live==null && bytes!=0) throw new Exception($"Warmed query allocated {bytes} bytes");
        Array.Sort(times);
        double us=1e6/Stopwatch.Frequency;
        Console.WriteLine(FormattableString.Invariant(
            $"adults={offers.Adults} sites={offers.Sites.Count} live={live!=null} mode={mode} pair={pair} count={count} p50={times[count/2]*us:F2} p99={times[count*99/100-1]*us:F2} bytes={bytes} sum={sum}"));
    }

    public static void Run()
    {
        foreach(var (adults,capacity) in new[]{(8,false),(32,false),(32,true)})
        {
            var offers=Restored(Offers(adults,capacity),out long retained);
            Console.WriteLine($"Restored {adults} capacity={capacity} retained={retained}");
            var live=adults==8 ? Town.NewValley(32,mode:Difficulty.Easy) : Town.CrowdedValley();
            if(adults==8) { live.DayTick=Town.DaySeconds*20/4; live.ReleaseControl(); }
            if(capacity) Pad(live,750);
            if(offers.Adults!=adults || (capacity && (offers.Sites.Count!=750 || live.Sites.Count!=750)))
                throw new Exception("Profile scale changed");
            const int count=2000;
            for(int mode=0;mode<=2;mode++)
            {
                for(int i=0;i<100;i++) Query(offers,mode);
                Measure(offers,null,mode,count,0);
            }
            Measure(offers,BreadRouteChecks.Copy(live),0,count,0);
            for(int pair=1;pair<=5;pair++)
            {
                int first=pair%2==1 ? 1 : 2;
                Measure(offers,BreadRouteChecks.Copy(live),first,count,pair);
                Measure(offers,BreadRouteChecks.Copy(live),3-first,count,pair);
            }
        }
    }
}
