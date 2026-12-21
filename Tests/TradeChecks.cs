using System;
using System.Text.Json;
using Hills;

static class TradeChecks
{
    static void Check(bool valid,string why)
    {
        if(!valid) throw new Exception(why);
    }

    static void Wait(Town t,Func<bool> done,string reason)
    {
        for(int i=0;i<1800 && !done();i++) t.Tick(.05f);
        Check(done(),reason);
    }

    static void CheckBunks(Town original)
    {
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        Town Restore(Town source) => JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(source,options),options);
        var t=Restore(original);
        t.SetStock(Good.Plank,6);
        long before=t.Sites[4].ResidentFaces;
        Check(!t.OrderBunks(2) && t.OrderBunks(4) && !t.OrderBunks(4) && !t.OrderFurniture(1,4) &&
            t.Beds==2 && t.PlannedBeds()==2 && t.Available(Good.Plank)==5,"Cottage only, one paid order");
        t.Suspend(1);
        Wait(t,()=>t.Available(Good.Plank)==6,"Cancelled bunks refunded");
        Check(t.PlannedBeds()==0 && t.Flow(0,Good.Plank).Used==4,"Refund is not consumption");
        t.Suspend(1);
        Check(t.OrderBunks(4),"Reorder");
        Wait(t,()=>t.Workers.Exists(w=>w.Task==Work.DeliverFurniture),"Bunks on the road");
        t=Restore(t);
        Check(t.ValidTrades() && t.Beds==2 && t.PlannedBeds()==2,"Saved delivery");
        Wait(t,()=>t.Beds==4,"Bunks delivered");
        t=Restore(t);
        var home=t.Sites[4];
        Check(t.PlannedBeds()==0 && t.Flow(0,Good.Plank).Used==5,"Installed bunks consume once");
        Check(t.ValidTrades() && t.ValidHomes() && (home.ResidentFaces&before)==before &&
            t.Workers.FindAll(w=>t.HomeOf(w)==home).Count==4 && !t.OrderBunks(4) &&
            t.NeedsFurniture(home),"Four residents and separate dining set");
        var damaged=Restore(t);
        damaged.Sites[4].Bunks=false;
        Check(!damaged.ValidHomes(),"Reject four residents in a basic home");
        damaged.Sites[2].Bunks=true;
        Check(!damaged.ValidTrades(),"Reject bunks in the tavern");
        Check(t.Demolish(4) && t.ValidHomes() && t.Beds==0 &&
            t.Recoveries.Exists(r=>r.Furniture),"Salvage bunks and release beds");
        t=Restore(original);
        t.SpareFurniture=1;
        int planks=t.Available(Good.Plank);
        Check(t.OrderBunks(4) && t.SpareFurniture==0 && t.Available(Good.Plank)==planks,
            "Reuse a recovered set");
        Wait(t,()=>t.Beds==4,"Deliver recovered bunks");
    }

    public static void Run()
    {
        var t=new Town();
        t.Trees.Clear();
        Check(!t.Unlocked(Kind.Carpenter) && !t.Unlocked(Kind.HaulingPost) &&
            !t.Unlocked(Kind.Forester) && !t.Unlocked(Kind.Tavern),"Lock trades");
        foreach(var study in new[]{Study.Practice,Study.Sawing,Study.Joinery,Study.Hospitality,Study.Handcarts})
            t.StudyProgress[(int)study]=t.StudyCost(study);
        t.SetStock(Good.Plank,7);
        t.SetStock(Good.Stone,6);
        Check(t.Place(Kind.Carpenter,-5,0) && t.Place(Kind.Tavern,5,0) &&
            t.Place(Kind.HaulingPost,0,-5) && t.Place(Kind.Cottage,-5,5),"Place trades "+t.Sites.Count);
        Wait(t,()=>t.Sites.TrueForAll(s=>s.Complete),"Raise trades");
        Check(!t.Place(Kind.HaulingPost,5,5) && !t.Invite(2),"Single post and no bare tavern");
        CheckBunks(t);
        int stock=t.Available(Good.Plank);
        Check(t.OrderFurniture(1,4) && !t.OrderFurniture(1,4),"Order a single set");
        Wait(t,()=>t.Workers.Exists(w=>w.Task==Work.DeliverFurniture),"Finished furniture");
        t.Suspend(1);
        Wait(t,()=>t.Available(Good.Plank)==stock,"Interrupted set returned");
        t.Suspend(1);
        Check(t.OrderFurniture(1,2),"Tavern furniture");
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
        Check(t.ValidTrades(),"Recover joinery");
        Wait(t,()=>t.InsideAtWork(t.Sites[1])?.Task==Work.Joinery,"Making furniture inside");
        Wait(t,()=>t.Sites[2].Furnished,"Delivered");
        Check(!t.Sites[4].Furnished && !t.OrderFurniture(1,4),"Target and protected planks");
        t.SetStock(Good.Bread,t.SupperCost);
        Check(!t.Invite(2),"Reserve supper");
        t.SetStock(Good.Bread,t.Available(Good.Bread)+1);
        Check(t.Invite(2),"Invite pair");
        t.SetStock(Good.Bread,t.Available(Good.Bread)-1);
        Wait(t,()=>!t.Workers.Exists(w=>w.Task==Work.Gather),"Guests return");
        Check(t.Sites[2].Gatherings==0 && t.Available(Good.Bread)==t.SupperCost,"Recheck at service");
        t.SetStock(Good.Bread,t.Available(Good.Bread)+1);
        Check(t.Invite(2),"Another visit");
        Wait(t,()=>t.Sites[2].Gatherings==1,"Share one loaf");
        var guest=t.InsideAtWork(t.Sites[2]);
        Check(guest!=null && t.InsideAtWork(t.Sites[2],guest)!=null,"Both guests sharing supper");
        Check(t.Available(Good.Bread)==t.SupperCost,"Supper intact");
        var shed=new Site {Kind=Kind.Woodcutter,X=-5,Z=-5,Complete=true,Forester=false};
        t.Sites.Add(shed);
        shed.Stores[(int)Good.Log]=3;
        t.Sites[3].SupplyHall=true;
        Wait(t,()=>t.Available(Good.Log)==3,"Rack to hall");
        Check(shed.Logs==0 && t.ValidTrades(),"No phantom timber");
        t.Haulers=3;
        int logLimit=t.Available(Good.Log)+t.SpaceFor(Good.Log);
        t.SetStock(Good.Log,logLimit-1);
        shed.Stores[(int)Good.Log]=4;
        Wait(t,()=>t.Workers.Exists(w=>w.Task==Work.FetchHall),"Post collects a final load");
        Check(t.Workers.FindAll(w=>w.Task==Work.FetchHall).Count==1,"Reserve the last storage slot once");
        t.Suspend(3);
        t.Tick(6);
        Check(shed.Logs==4 && t.Available(Good.Log)==logLimit-1,"Paused post releases rack");
        t.Suspend(3);
        Wait(t,()=>t.Available(Good.Log)==logLimit,"Fill last slot");
        Check(shed.Logs==3 && t.Carried(Good.Log)==0,"No second log beyond capacity");
        t.SetStock(Good.Plank,4);
        Check(t.OrderFurniture(1,4),"Order cottage furniture");
        Wait(t,()=>t.Sites[4].Furnished,"Furnish cottage");
        Check(t.FurnishedHomes==1 && t.ValidTrades(),"Count furnished homes separately");
        Console.WriteLine("Passed furniture custody, supper reserve, tavern gathering and staffed hall hauling.");
    }
}
