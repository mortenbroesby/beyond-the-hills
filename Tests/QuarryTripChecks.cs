using System;
using Hills;

static class QuarryTripChecks
{
    static Town Start(Valley map)
    {
        var t=Town.NewValley(7,map,Difficulty.Easy);
        t.SetPlanning(false);
        t.ReleaseControl();
        t.Trees.Clear();
        Array.Fill(t.Discovered,-1);
        t.SetStock(Good.Stone,0);
        return t;
    }

    static int Trial(Valley map,string label,int x,int z,int facing,bool spent=false)
    {
        var t=Start(map);
        if(!t.CanPlace(Kind.Quarry,x,z,facing)) throw new Exception("Unavailable "+label);
        var q=new Site{Kind=Kind.Quarry,X=x,Z=z,Facing=facing,Complete=true};
        if(spent) t.FarBankCuts=t.HighlandCuts=0;
        float estimate=t.QuarryWalk(x,z,facing);
        t.Sites.Add(q);
        t.Workers.RemoveRange(1,t.Workers.Count-1);
        var walk=t.TravelTime(0,1,q.GateX,q.GateZ)+t.TravelTime(q.GateX,q.GateZ,0,1);
        if(Math.Abs(estimate-walk)>.001f) throw new Exception("Plan must include future walls");
        int first=0,early=0;
        for(int tick=1;tick<=2400;tick++)
        {
            t.Tick(.05f);
            if(first==0 && t.Available(Good.Stone)>0) first=tick;
            if(tick==1200) early=t.Available(Good.Stone);
        }
        Console.WriteLine($"{map} {label} {x} {z} {facing} {t.SeamAt(x,z)} walk {walk} first {first} delivered {early} {t.Available(Good.Stone)} made {q.MadeToday}");
        if(first==0 || q.MadeToday!=t.Available(Good.Stone)+t.Carried(Good.Stone)+q.ReadyCount)
            throw new Exception("Missing or duplicated quarry deliveries");
        return early;
    }
    public static void Run()
    {
        // A single cutter in a cleared valley. Fixed legal plots keep the comparison reproducible.
        foreach(var (map,x,z,facing) in new[]{
            (Valley.Meadow,13,1,1),(Valley.Pine,-20,2,2),(Valley.Crown,13,1,1),(Valley.Inlet,11,1,1)})
        {
            int fresh=Trial(map,"far",x,z,facing);
            int spent=Trial(map,"spent",x,z,facing,true);
            if(fresh!=2*spent) throw new Exception("Fresh seam should double each early delivery");
            if(map!=Valley.Crown) Trial(map,"inland",3,1,1);
        }
        Trial(Valley.Meadow,"river",4,3,1);
        Trial(Valley.Pine,"river",-5,1,3);
        Trial(Valley.Inlet,"river",4,1,1);
        Trial(Valley.Inlet,"coast",1,-21,0);
        Trial(Valley.Meadow,"high",-10,-27,0);
        Trial(Valley.Crown,"high",0,-3,0);
        if(Trial(Valley.Pine,"high",0,7,2)<=Trial(Valley.Pine,"inland",3,1,1))
            throw new Exception("Pine highland should repay the longer walk while fresh");
        var t=Start(Valley.Meadow);
        if(t.QuarryWalk(3,1,1)>=t.QuarryWalk(3,1,3)) throw new Exception("Rotate away from hall");
        Console.WriteLine("Passed matched quarry deliveries and planned walk estimates.");
    }
}
