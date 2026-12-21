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

    public static void Run()
    {
        var t=new Town();
        t.Trees.Clear();
        Check(!t.Unlocked(Kind.Carpenter) && !t.Unlocked(Kind.HaulingPost) &&
            !t.Unlocked(Kind.Forester) && !t.Unlocked(Kind.Tavern),"Lock trades");
        foreach(var study in new[]{Study.Practice,Study.Sawing,Study.Joinery,Study.Hospitality,Study.Handcarts})
            t.StudyProgress[(int)study]=t.StudyCost(study);
        t.Stock[(int)Good.Plank]=7;
        t.Stock[(int)Good.Stone]=6;
        Check(t.Place(Kind.Carpenter,-5,0) && t.Place(Kind.Tavern,5,0) &&
            t.Place(Kind.HaulingPost,0,-5) && t.Place(Kind.Cottage,-5,5),"Place trades "+t.Sites.Count);
        Wait(t,()=>t.Sites.TrueForAll(s=>s.Complete),"Raise trades");
        Check(!t.Place(Kind.HaulingPost,5,5) && !t.Invite(2),"Single post and no bare tavern");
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
        Wait(t,()=>t.Sites[2].Furnished,"Delivered");
        Check(!t.Sites[4].Furnished && !t.OrderFurniture(1,4),"Target and protected planks");
        t.Stock[(int)Good.Bread]=t.SupperCost;
        Check(!t.Invite(2),"Reserve supper");
        t.Stock[(int)Good.Bread]++;
        Check(t.Invite(2),"Invite pair");
        t.Stock[(int)Good.Bread]--;
        Wait(t,()=>!t.Workers.Exists(w=>w.Task==Work.Gather),"Guests return");
        Check(t.Sites[2].Gatherings==0 && t.Available(Good.Bread)==t.SupperCost,"Recheck at service");
        t.Stock[(int)Good.Bread]++;
        Check(t.Invite(2),"Another visit");
        Wait(t,()=>t.Sites[2].Gatherings==1,"Share one loaf");
        Check(t.Available(Good.Bread)==t.SupperCost,"Supper intact");
        var shed=new Site {Kind=Kind.Woodcutter,X=-5,Z=-5,Complete=true,Forester=false};
        t.Sites.Add(shed);
        shed.Stores[(int)Good.Log]=3;
        t.Sites[3].SupplyHall=true;
        Wait(t,()=>t.Available(Good.Log)==3,"Rack to hall");
        Check(shed.Logs==0 && t.ValidTrades(),"No phantom timber");
        t.Haulers=3;
        t.Stock[(int)Good.Log]=t.BinLimit-1;
        shed.Stores[(int)Good.Log]=4;
        Wait(t,()=>t.Workers.Exists(w=>w.Task==Work.FetchHall),"Post collects a final load");
        Check(t.Workers.FindAll(w=>w.Task==Work.FetchHall).Count==1,"Reserve the last storage slot once");
        t.Suspend(3);
        t.Tick(6);
        Check(shed.Logs==4 && t.Available(Good.Log)==t.BinLimit-1,"Paused post releases rack");
        t.Suspend(3);
        Wait(t,()=>t.Available(Good.Log)==t.BinLimit,"Fill last slot");
        Check(shed.Logs==3 && t.Carried(Good.Log)==0,"No second log beyond capacity");
        t.Stock[(int)Good.Plank]=4;
        Check(t.OrderFurniture(1,4),"Order cottage furniture");
        Wait(t,()=>t.Sites[4].Furnished,"Furnish cottage");
        Check(t.FurnishedHomes==1 && t.ValidTrades(),"Count furnished homes separately");
        Console.WriteLine("Passed furniture custody, supper reserve, tavern gathering and staffed hall hauling.");
    }
}
