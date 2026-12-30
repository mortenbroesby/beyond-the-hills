using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class StonePlotChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception(detail);
    }
    static Town ValleyTown(Valley map=Valley.Meadow)
    {
        var t=Town.NewValley(7,map,Difficulty.Easy);
        t.SetPlanning(false);
        t.ReleaseControl();
        t.Trees.Clear();
        Array.Fill(t.Discovered,-1);
        t.SetStock(Good.Stone,0);
        return t;
    }
    static Town Quarry(int x,int z)
    {
        var t=ValleyTown();
        Check(t.CanPlace(Kind.Quarry,x,z),"Valid quarry "+x+","+z);
        t.Sites.Add(new Site{Kind=Kind.Quarry,Complete=true,X=x,Z=z});
        for(int tick=1;tick<=1800;tick++)
        {
            t.Tick(.05f);
            if(t.Sites[1].MadeToday==0) continue;
            Console.WriteLine($"Quarry {x},{z} first cut at {tick}: {t.Sites[1].MadeToday} stone");
            return t;
        }
        throw new Exception("No quarry production");
    }
    static readonly JsonSerializerOptions Fields=new(){IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Town Copy(Town t) => JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,Fields),Fields);
    static void Until(Town t,Func<bool> done)
    {
        for(int i=0;i<1800 && !done();i++) t.Tick(.05f);
        Check(done(),"Work stalled "+t.Sites[1].Status);
    }
    static void Stone(Town far)
    {
        Check(far.FarBankCuts==7 && far.HighlandCuts==8 && far.Today.Goods[(int)Good.Stone].Made==2 &&
            far.Available(Good.Stone)==0 && far.Veins.SequenceEqual(new[]{6,12,18}),"Track completed batch only");
        Check(far.Carried(Good.Stone)==2 && far.Sites[1].ReadyCount==0,"Carry both stones together");
        var replay=Copy(far);
        far.Tick(18);
        replay.Tick(18);
        Check(JsonSerializer.Serialize(far,Fields)==JsonSerializer.Serialize(replay,Fields) &&
            far.Available(Good.Stone)>=2,"Replay staged stone and carrier");
        var held=Copy(far);
        // Start another crossing and suspend the quarry before the carrier reaches stock.
        Until(held,()=>held.Workers.Any(w=>w.PairedStone));
        int carrier=held.Workers.FindIndex(w=>w.PairedStone),before=held.Available(Good.Stone);
        held.Suspend(1);
        Until(held,()=>!held.Workers[carrier].PairedStone);
        Check(held.Available(Good.Stone)==before+2 && !held.Workers[carrier].PairedStone,"Finish custody after suspension");
        held.Workers[carrier].PairedStone=true;
        Check(!held.ValidIndustry(),"Reject pair without cargo");

        var tight=ValleyTown();
        var mine=new Site{Kind=Kind.Quarry,X=14,Complete=true};
        tight.Sites.Add(mine);
        Until(tight,()=>tight.Workers.Any(w=>w.Task==Work.Processing));
        int capacity=tight.SpaceFor(Good.Stone);
        var full=Copy(tight);
        full.SetStock(Good.Stone,capacity);
        Until(full,()=>full.Sites[1].ReadyCount==2);
        full=Copy(full);
        full.SetStock(Good.Stone,capacity-2);
        Until(full,()=>full.Carried(Good.Stone)>0);
        Check(full.Carried(Good.Stone)==2 && full.Sites[1].ReadyCount==0,"Restore held rich cut as one pickup");
        tight.SetStock(Good.Stone,capacity-1);
        Until(tight,()=>tight.Carried(Good.Stone)==1);
        Check(mine.ReadyCount==1 && tight.Carried(Good.Stone)==1,"Split a load at one free slot");
        tight.Tick(20);
        Check(tight.Available(Good.Stone)==capacity && tight.Overflow==0 && mine.ReadyCount==1,"Reserve inbound stone");
        tight.SetStock(Good.Stone,capacity-1);
        Until(tight,()=>tight.Available(Good.Stone)==capacity);
        Check(mine.ReadyCount==0 && mine.MadeToday==2,"Collect held stone once after freeing room");

        var t=ValleyTown();
        Check(t.CanPlace(Kind.Quarry,-10,-27) && t.SeamAt(-10,-27)==StoneSeam.Highland,"Meadow highland");
        var quarry=new Site{Kind=Kind.Quarry,X=-10,Z=-27,Complete=true};
        t.Sites.Add(quarry);
        Until(t,()=>t.Workers.Any(w=>w.Task==Work.Processing));
        t.Suspend(1);
        t.Tick(9);
        Check(t.HighlandCuts==8 && quarry.MadeToday==0 && quarry.QuarryCuts==0,"No cut spent on interrupted work");
        t.Suspend(1);
        for(int cut=1;cut<=Town.RichCuts;cut++)
        {
            Until(t,()=>quarry.MadeToday==2*cut);
            Check(t.HighlandCuts==Town.RichCuts-cut && t.FarBankCuts==8,"Independent seams");
        }
        Until(t,()=>t.Available(Good.Stone)>=16);
        Check(t.Today.Goods[(int)Good.Stone].Made==16,"Sixteen stones delivered from eight cuts");
        Check(t.Demolish(1),"Retire spent quarry");
        var replacement=new Site{Kind=Kind.Quarry,X=-10,Z=-27,Complete=true};
        t.Sites.Add(replacement);
        Until(t,()=>replacement.MadeToday>0);
        Check(replacement.MadeToday==1 && t.HighlandCuts==0,"Rebuilding keeps ordinary output");
        t.HighlandCuts=-1;
        Check(!t.ValidIndustry(),"Invalid depletion");
        var gold=ValleyTown();
        gold.Sites.Add(new Site{Kind=Kind.Quarry,X=-10,Z=-27,Complete=true});
        Until(gold,()=>gold.Workers.Any(w=>w.Task==Work.Processing));
        var cutter=gold.Workers.First(w=>w.Task==Work.Processing);
        cutter.Slots[0]=new PackSlot{Tool=Gear.Pickaxe,Count=1,Fit=Fitting.Gold};
        cutter.Equipped=0;
        Until(gold,()=>gold.Sites[1].MadeToday>0);
        Check(gold.Sites[1].MadeToday==3 && gold.HighlandCuts==7,"Gold fitting adds one independently");
    }

    static Town Homes(int spacing)
    {
        var t=ValleyTown();
        foreach(var (x,z) in new[]{(-spacing,0),(0,spacing),(spacing,0),(0,-spacing)})
            t.Sites.Add(new Site{Kind=Kind.Cottage,Complete=true,X=x,Z=z});
        t.FillHomes();
        t.Day=43;
        t.DayTick=Town.SupperTick-1;
        t.HeatingTrial=true;
        t.SetStock(Good.Log,3);
        t.SetStock(Good.Bread,8);
        return t;
    }

    static void Warmth()
    {
        var close=Homes(4);
        var open=Homes(5);
        Check(open.HeatDemand==2 && open.HeatTarget==6 && close.HeatDemand==1 && close.HeatTarget==3 &&
            close.WinterOutlook(true).Warm==3 && open.WinterOutlook(true).Warm==1,"Three supper forecast");
        var off=Copy(close);
        off.HeatingTrial=false;
        foreach(var t in new[]{open,close,off}) t.Tick(.05f);
        Check(open.Available(Good.Log)==1 && close.Available(Good.Log)==2 && off.Available(Good.Log)==3,"Two, one or no logs");
        Check(close.HeatEighths(4,0,true)==1 && open.HeatEighths(5,0,true)==2,"Furniture stacks");
        var t2=ValleyTown();
        var neighbour=new Site{Kind=Kind.Cottage,X=-5,Z=-4};
        t2.Sites.Add(neighbour);
        Check(!t2.Sheltered(-5,0),"Incomplete neighbour");
        neighbour.Complete=true;
        Check(t2.Sheltered(-5,0) && t2.HeatDemand==0,"Empty house shelters neighbour without heat");
        Check(t2.Demolish(1) && !t2.Sheltered(-5,0),"Demolition changes exposure");
        var hill=Town.RiverMeadow(9,Difficulty.Easy,false);
        Array.Fill(hill.Discovered,-1);
        Check(hill.Sheltered(-9,-9),"Known ridge");
        Array.Clear(hill.Discovered);
        Check(!hill.Sheltered(-9,-9),"No hidden ridge advice");
    }

    public static void Run()
    {
        var plain=Quarry(-13,0);
        var far=Quarry(14,0);
        Check(plain.Sites[1].MadeToday==1 && far.Sites[1].MadeToday==2,"Far bank seam");
        Check(plain.Sites[1].QuarryCuts==1 && far.Sites[1].QuarryCuts==1,"One excavation per batch");
        var restored=Copy(plain);
        var pit=restored.Sites[1];
        Check(pit.QuarryCuts==1,"Retain local depth");
        pit.QuarryCuts=26;
        Until(restored,()=>pit.QuarryCuts==27);
        int made=pit.MadeToday;
        Until(restored,()=>pit.MadeToday>made);
        Check(pit.QuarryCuts==27 && restored.ValidIndustry(),"Deepest quarry keeps producing");
        pit.QuarryCuts=28;
        Check(!restored.ValidIndustry(),"Impossible fourth layer");
        pit.QuarryCuts=0;
        restored.Sites[0].QuarryCuts=1;
        Check(!restored.ValidIndustry(),"No excavation under hall");
        Stone(far);
        Warmth();
        Console.WriteLine("Passed shared seams, replacement, gold, shelter and heat reserves.");
    }
}
