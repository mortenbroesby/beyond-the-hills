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

    static void Appointments()
    {
        var t=new Town();
        var rack=new Site { Kind=Kind.Woodcutter,Complete=true,X=-7,Z=4 };
        t.Sites.Add(rack);
        rack.Stores[(int)Good.Log]=Site.LogCapacity;
        Check(t.AssignHut(1,0),"Appoint a cutter");
        t.Sites.Add(new Site { Kind=Kind.Quarry,Complete=true,X=5 });
        t.Tick(.05f);
        Check(rack.Status=="Rack full" && t.Workers[0].SiteIndex==2,"Cutter helps elsewhere at capacity");
        rack.Stores[(int)Good.Log]--;
        Until(t,()=>t.Workers[0].Task==Work.Chop);
        Until(t,()=>t.Workers[0].Cargo==Good.Log);
        Check(t.AssignHut(1,2) && rack.Status=="Waiting for "+t.Workers[0].Name && t.Workers[0].Cargo==Good.Log,"Replacement keeps the load");
        Until(t,()=>rack.Logs==Site.LogCapacity);
        Check(t.Carried(Good.Log)==0 && t.HutWorker(rack)==t.Workers[2],"Log arrives once");
        rack.Stores[(int)Good.Log]--;
        Until(t,()=>t.Workers[2].Task==Work.Chop);
        Check(t.AutomaticWorkshop(1) && !t.HasHut(t.Workers[2]) && t.Workers[2].Task==Work.Chop,"Release without interrupting");
        Check(t.AssignHut(1,1),"Appoint before suspension");
        t.Suspend(1);
        Check(!t.HasHut(t.Workers[2]) && !t.HasHut(t.Workers[1]) && t.ValidForaging(),"Suspend releases the cutter");

        var change=new Town { FirSeeds=1 };
        change.Trees.Clear();
        foreach(var topic in new[]{Study.Practice,Study.Sawing,Study.Nursery})
            change.Knowledge[(int)topic]=true;
        change.Sites.Add(new Site {Kind=Kind.Woodcutter,X=5,Complete=true});
        change.Sites.Add(new Site {Kind=Kind.Forester,X=-5,Complete=true});
        change.Tick(.05f);
        Check(!change.Workers.Exists(w=>w.SiteIndex==1 && w.Task==Work.Replant),"Cutters cannot plant");
        Check(change.MarkWood(2,WoodOrder.Birch,new[]{(-5,-4)}),"Mark a grove for the lodge");
        change.Tick(.05f);
        Check(change.FirSeeds==1 && !change.Workers.Exists(w=>w.SiteIndex==1 && w.Task==Work.Replant),
            "Recheck grove management before spending a seed");
        Until(change,()=>change.Trees.Count==1);
        Check(change.Trees[0].Species==WoodOrder.Birch && change.GroveCount(change.Sites[2])==1,"Spend the last seed in the new grove");
    }

    static void Painting()
    {
        var t=new Town();
        t.Knowledge[(int)Study.Nursery]=true;
        t.RegisterSite(new Site {Kind=Kind.Forester,Complete=true,X=-7,Z=0});
        t.RegisterSite(new Site {Kind=Kind.Woodcutter,Complete=true,X=6,Z=4});
        t.RegisterSite(new Site {Kind=Kind.Woodcutter,Complete=true,X=-7,Z=6});
        bool Paint(int i,WoodOrder op,params (int X,int Z)[] cells)=>t.MarkWood(i,op,cells);
        Check(!Paint(1,WoodOrder.Birch,(-3,3),(0,0)) && !t.Sites[1].GroveSet,"Atomic invalid brush");
        var road=t.PlanRoad(-5,-4,-4,-4);
        Check(Paint(1,WoodOrder.Fir,(-5,-4)) && !road.IsCurrent(t) && !t.CanRoad(-5,-4),"Planting reserves ground");
        Check(Paint(1,WoodOrder.Release,(-5,-4)) && t.CanRoad(-5,-4),"Return unplanted land");
        Check(Paint(1,WoodOrder.Birch,(-3,3)) && Paint(1,WoodOrder.Fir,(-3,5)) &&
            t.GroveCount(t.Sites[1])==2 && t.Trees[0].Wild,"Mixed successor plan leaves old trees intact");
        Check(Paint(1,WoodOrder.Release,(-3,5)) && t.Trees.Count==3,"Release without cutting");
        Check(Paint(2,WoodOrder.Cut,(-3,3)) && t.ValidGroves(),"Limit the cutters");
        Until(t,()=>t.Workers.Exists(w=>w.Task==Work.Chop));
        Check(Paint(3,WoodOrder.Protect,(-3,3)),"Protect an active target");
        Check(t.TimberOutlook().Ready==0,"Protected trees excluded from the forecast");
        t.Tick(25);
        Check(t.Trees.Count==3 && !t.Workers.Exists(w=>w.Task==Work.Chop),"No other cuts or stale swing");
        t=BreadRouteChecks.Copy(t);
        Check(t.ValidGroves() && t.ProtectedTree(-3,3) && t.LimitCutting && t.OpenCutting(2),"Restore separate protection");
        t.Tick(90);
        Check(t.Trees.Count==1 && t.Trees[0].GX==Town.Fine(-3) && t.Trees[0].GZ==Town.Fine(3),"Both cutters respect protection");
        Check(Paint(2,WoodOrder.Unprotect,(-3,3)),"Explicitly release protection");
        Until(t,()=>t.Trees.Count==0);
    }

    static void StandingProduce()
    {
        foreach(var (species,crop) in new[]{(WoodOrder.Apple,WoodLoad.Apples),(WoodOrder.Pine,WoodLoad.Resin),(WoodOrder.Oak,WoodLoad.Acorns)})
        {
            var t=new Town { FirSeeds=1 };
            t.Trees.Clear();
            foreach(var topic in new[]{Study.Practice,Study.Sawing,Study.Nursery,Study.Metalworking})
                t.Knowledge[(int)topic]=true;
            t.RegisterSite(new Site {Kind=Kind.Forester,Complete=true,X=-5});
            t.RegisterSite(new Site {Kind=Kind.Woodcutter,Complete=true,X=6,Z=4});
            Check(t.MarkWood(1,species,new[]{(-5,-3)}),"Mark producer");
            if(species!=WoodOrder.Apple) Check(t.MarkWood(2,WoodOrder.Protect,new[]{(-5,-3)}),"Retain producer");
            Until(t,()=>t.Trees.Count==1);
            t.Tick(species.GrowthTicks()/20f);
            Until(t,()=>t.Workers.Exists(w=>w.WoodBasket==crop));
            Check(t.Resin==0 && t.Berries==0 && t.FirSeeds==0 && t.TimberOutlook().Ready==0,"Standing produce in transit");
            t=BreadRouteChecks.Copy(t);
            Check(t.ValidGroves(),"Restore "+crop);
            Until(t,()=>t.Workers.TrueForAll(w=>w.WoodBasket==WoodLoad.None));
            t.Tick(8);
            Check(t.Trees.Count==1 && t.Trees[0].PickedDay==t.Day && t.Berries+t.Resin==1,"Once per day "+crop);
            if(crop==WoodLoad.Resin)
            {
                t.Sites.Add(new Site { Kind=Kind.Kiln,Complete=true,X=5 });
                t.SetStock(Good.Log,1);
                Check(t.OrderBatch(3),"Order charcoal");
                Until(t,()=>t.Workers.Exists(w=>w.Task==Work.Fire));
                Check(t.Resin==1,"Resin stays in stock during delivery");
                t.Suspend(3);
                Until(t,()=>t.Available(Good.Log)==1);
                Check(t.Resin==1 && t.Charcoal==0,"Recall preserves resin");
                t.Suspend(3);
                Check(t.OrderBatch(3),"Order charcoal again");
                Until(t,()=>t.Resin==0);
                Check(t.Workers.Find(w=>w.Task==Work.Fire).Timer<90,"Use resin on ignition");
                t=BreadRouteChecks.Copy(t);
                t.Resin=1; // Another delivery after ignition must wait for the next firing.
                Until(t,()=>t.Charcoal==2);
                Check(t.Resin==1,"One resin per batch across restore");
            }
            else Check(t.Berries==1 && t.Today.Fresh.Made==1,"Food reaches supper");
            int day=t.Day;
            while(t.Day==day) t.Tick(.05f);
            Until(t,()=>t.Trees[0].PickedDay==t.Day);
            Check(t.FirSeeds==0,"No seed spent on a second harvest");
        }
    }

    public static void Run()
    {
        StandingProduce();
        Appointments();
        Painting();
        foreach(var mode in new[]{Difficulty.Easy,Difficulty.Normal})
        {
            var village=Town.InhabitedVillage(7,mode,appointMayor:true);
            Check(village.StudyCost(Study.Nursery)==30,"Early Forestry price");
            int first=0,last=0,lateLogs=0;
            while(village.Day<=12)
            {
                village.Tick(.05f);
                if(village.DayTick%100!=0) continue;
                var grove=village.Sites.Find(s=>s.Kind==Kind.Forester && s.GroveSet);
                if(grove==null) continue;
                if(first==0) first=grove.Grove.Count;
                last=grove.Grove.Count;
                if(village.Day==9 && village.DayTick==0)
                {
                    Console.WriteLine($"Before draw {village.TimberOutlook()}");
                    // Simulate a late shipment, leaving all booked pickups intact.
                    foreach(var s in village.Sites)
                        if(s.Kind==Kind.Woodcutter && !village.Workers.Exists(w=>w.PickupX==s.X && w.PickupZ==s.Z &&
                            w.Task is Work.FetchLog or Work.FetchHall or Work.FetchFuel)) s.Stores[(int)Good.Log]=0;
                    village.SetStock(Good.Log,0);
                    village.SetStock(Good.Plank,0);
                }
                if(village.Day>9 && village.DayTick==0) lateLogs+=village.Yesterday.Goods[(int)Good.Log].Made;
            }
            Console.WriteLine($"{mode} grove {first} to {last}, late logs {lateLogs}");
            Check(first==4 && last>first && lateLogs>0,"Sustain and expand "+mode);
            int index=village.Sites.FindIndex(s=>s.Kind==Kind.Forester);
            var lodge=village.Sites[index];
            var cell=lodge.Grove[0];
            Check(village.MarkWood(index,WoodOrder.Oak,new[]{(cell.X,cell.Z)}) && !lodge.MayorField,"Take charge of a grove");
            village.Tick(Town.DaySeconds);
            Check(lodge.Grove.Count==last && lodge.Grove.Exists(p=>p.X==cell.X && p.Z==cell.Z && p.Order==WoodOrder.Oak),
                "Personal orders survive mayor reviews");
            Check(village.Learned(Study.Nursery) && village.Sites.Exists(s=>s.Kind==Kind.Forester && s.Complete && s.GroveSet)
                && village.Trees.Exists(t=>!t.Wild),$"Mayor renews {mode} woodland");
        }
        foreach(var (species,logs,ticks) in new[]{(WoodOrder.Birch,1,450),(WoodOrder.Fir,2,900),(WoodOrder.Pine,4,1600),(WoodOrder.Oak,8,2700)})
        {
            var t=new Town { FirSeeds=1 };
            t.Trees.Clear();
            foreach(var topic in new[]{Study.Practice,Study.Sawing,Study.Nursery})
                t.Knowledge[(int)topic]=true;
            var lodge=new Site { Kind=Kind.Forester, Complete=true, X=-5 };
            t.Sites.Add(lodge);
            t.Plots.Add(new Plot { Kind=PlotKind.Flowers,GX=Town.Fine(-5),GZ=Town.Fine(-4) });
            Check(!t.MarkWood(1,WoodOrder.Fir,new[]{(-5,1)}) && !t.MarkWood(1,WoodOrder.Fir,new[]{(-90,0)}),"Reject invalid grove");
            Check(t.MarkWood(1,species,new[]{(-5,-3)}) && t.ValidGroves(),"Designate woodland");
            t.Sites.Add(new Site {Kind=Kind.Forester,Complete=true,X=-1,Z=-4});
            Check(!t.MarkWood(2,species,new[]{(-5,-3)}),"No overlapping groves");
            t.Sites.RemoveAt(2);
            t.Suspend(1);
            t.Tick(6);
            Check(t.FirSeeds==1 && t.Trees.Count==0,"No planting while suspended");
            t.Suspend(1);
            Check(t.AssignHut(1,3),"Appoint the forester");
            Until(t,()=>t.Workers[3].Task==Work.Replant);
            Check(t.FirSeeds==1,"Do not spend before arrival");
            var options=new JsonSerializerOptions { IncludeFields=true, IgnoreReadOnlyProperties=true };
            t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
            lodge=t.Sites[1];
            Check(t.ValidGroves() && t.ValidForaging() && t.HutWorker(lodge)==t.Workers[3] && lodge.Grove[0].Order==species,"Grove and forester restored");
            Until(t,()=>t.Trees.Count==1);
            var tree=t.Trees[0];
            Check(t.GroveCount(lodge)==1 && t.FirSeeds==0 && tree.Species==species && tree.Logs==logs &&
                (tree.GX!=Town.Fine(-5) || tree.GZ!=Town.Fine(-4)),"Plant only clear ground");
            var outlook=t.TimberOutlook();
            Check(outlook.Ready==0 && outlook.Growing==logs && outlook.Hall==0 && outlook.Next==SimulationClock.NormalSeconds(ticks-tree.Age),"Forecast "+species);
            while(tree.Age<ticks-1 && !tree.Ripe) t.Tick(.05f);
            Check(!tree.Ripe && tree.ExtraStrikes==logs/2,"Wait for "+species);
            t.Tick(.05f);
            Check(tree.Ripe && t.TimberOutlook().Ready==logs && t.TimberOutlook().Growing==0,"Mature "+species);
            t.Sites.Add(new Site {Kind=Kind.Woodcutter,Complete=true,X=-1,Z=-5});
            Check(!t.AssignHut(2,3) && t.AssignHut(2,4),"Exclusive forestry trades");
            Until(t,()=>!t.Trees.Contains(tree));
            Check(t.Available(Good.Log)==0 && t.Carried(Good.Log)+t.Reserved(Good.Log)==logs &&
                t.Today.Goods[(int)Good.Log].Made==logs && t.FirSeeds==0,"Physical sections before delivery "+species);
            t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
            lodge=t.Sites[1];
            Until(t,()=>t.GroveCount(lodge)==1 && t.Available(Good.Log)==logs-1);
            Check(t.Sites[2].Logs==1 && t.Available(Good.Log)==logs-1,"Harvest yield and reseeding");
            Check(t.Trees.Count==1 && t.FirSeeds==0,"Only the marked grove is replanted");
            lodge.Grove[0]=new Woodland(int.MinValue,0,species);
            Check(!t.ValidGroves(),"Reject invalid saved grove");
        }
        Console.WriteLine("Passed grove placement, delivery, four timber species, replanting and recovery.");
    }
}
