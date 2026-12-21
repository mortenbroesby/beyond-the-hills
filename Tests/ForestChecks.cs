using System;
using System.Text.Json;
using Hills;

static class ForestChecks
{
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }

    static void Until(Town t,Func<bool> done)
    {
        for(int i=0;i<2400 && !done();i++) t.Tick(.05f);
        Check(done(),"Grove stalled: "+t.Sites[1].Status);
    }

    public static void Run()
    {
        foreach(bool birch in new[]{true,false})
        {
            var t=new Town { FirSeeds=1 };
            t.Trees.Clear();
            foreach(var topic in new[]{Study.Practice,Study.Sawing,Study.Nursery})
                t.StudyProgress[(int)topic]=t.StudyCost(topic);
            var lodge=new Site { Kind=Kind.Forester, Complete=true, X=-5 };
            t.Sites.Add(lodge);
            t.Plots.Add(new Plot { Kind=PlotKind.Flowers,GX=Town.Fine(-5),GZ=Town.Fine(-4) });
            Check(!t.SetGrove(1,-5,1,birch) && !t.SetGrove(1,-90,0,birch),"Reject invalid grove");
            Check(t.SetGrove(1,-5,-4,birch) && t.ValidGroves(),"Designate woodland");
            t.Sites.Add(new Site {Kind=Kind.Forester,Complete=true,X=-1,Z=-4});
            Check(!t.SetGrove(2,-4,-4,!birch),"No overlapping groves");
            t.Sites.RemoveAt(2);
            t.Suspend(1);
            t.Tick(6);
            Check(t.FirSeeds==1 && t.Trees.Count==0,"No planting while suspended");
            t.Suspend(1);
            Until(t,()=>t.Workers.Exists(w=>w.Task==Work.Replant));
            Check(t.FirSeeds==1,"Do not spend before arrival");
            var options=new JsonSerializerOptions { IncludeFields=true, IgnoreReadOnlyProperties=true };
            t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
            lodge=t.Sites[1];
            Check(t.ValidGroves() && lodge.Birch==birch,"Grove restored");
            Until(t,()=>t.Trees.Count==1);
            var tree=t.Trees[0];
            Check(t.GroveCount(lodge)==1 && t.FirSeeds==0 && tree.Birch==birch &&
                (tree.GX!=Town.Fine(-5) || tree.GZ!=Town.Fine(-4)),"Plant only clear ground");
            t.Tick(24);
            Check(tree.Ripe==birch,"Birch matures first");
            t.Sites.Add(new Site {Kind=Kind.Woodcutter,Complete=true,Forester=false,X=-1,Z=-5});
            Until(t,()=>!t.Trees.Contains(tree));
            Until(t,()=>t.GroveCount(lodge)==1);
            Check(t.Sites[2].Logs==1 && t.Available(Good.Log)==(birch ? 0 : 1),"Harvest yield and reseeding");
            lodge.GroveX=int.MinValue;
            Check(!t.ValidGroves(),"Reject invalid saved grove");
        }
        Console.WriteLine("Passed grove placement, delivery, birch and fir growth, replanting and recovery.");
    }
}
