using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class BreadRouteChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static Town Chain(bool post)
    {
        var t=new Town { GrainSeeds=0 };
        t.SetStock(Good.Bread,0);
        t.Sites.Add(new Site {Kind=Kind.Farm,X=-5,Z=-5,Complete=true,Beds=new[]{Site.Ripe,0}});
        t.Sites.Add(new Site {Kind=Kind.Windmill,X=0,Z=-5,Complete=true});
        t.Sites.Add(new Site {Kind=Kind.Bakery,X=5,Z=-5,Complete=true});
        if(post)
        {
            t.Sites.Add(new Site {Kind=Kind.HaulingPost,X=-5,Complete=true});
            Check(t.AssignHauler(1,6),"Appoint bread carrier");
        }
        else t.SetHaulers(0);
        return t;
    }

    static void Until(Town t,Func<bool> done)
    {
        for(int i=0;i<1800 && !done();i++) t.Tick(.05f);
        Check(done(),"Bread trip timed out");
    }

    static Town Copy(Town t)
    {
        var options=new JsonSerializerOptions {IncludeFields=true,IgnoreReadOnlyProperties=true};
        return JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
    }

    public static void Run()
    {
        var ovens=Chain(true);
        var oven=ovens.Sites[3];
        Check(!ovens.Baking(oven),"Idle bakery must be cold");
        Until(ovens,()=>ovens.Baking(oven));
        Check(oven.Stores[(int)Good.Flour]==1 && oven.ReadyCount==0 && !ovens.Baking(ovens.Sites[2]),
            "Flour stays in the working oven until completion");
        var paused=Copy(ovens);
        Check(paused.Baking(paused.Sites[3]),"Restored fire");
        ovens.Suspend(3);
        Check(!ovens.Baking(oven) && oven.Stores[(int)Good.Flour]==1,"Cold oven retains flour");
        Until(paused,()=>paused.Sites[3].ReadyCount==2);
        Check(!paused.Baking(paused.Sites[3]) && paused.Sites[3].Stores[(int)Good.Flour]==0,
            "Two loaves replace the flour");
        var baker=ovens.Workers[1];
        oven.Suspended=false;
        baker.Task=Work.Processing;
        baker.SiteIndex=3;
        baker.Product=Good.Biscuit;
        Check(ovens.Baking(oven),"Biscuits also use the oven");
        foreach(bool post in new[]{false,true})
        {
            var t=Chain(post);
            Until(t,()=>t.Carried(Good.Grain)>0);
            t.Suspend(1);
            Check(t.Workers.Any(w=>w.SiteIndex==2 && w.Cargo==Good.Grain && (!post || w.HaulTrip==1)),"Grain goes directly to mill");
            t=Copy(t);
            Until(t,()=>t.Carried(Good.Flour)>0);
            Check(t.Workers.Any(w=>w.SiteIndex==3 && w.Cargo==Good.Flour) && t.GrainSeeds==1,"Flour goes directly to bakery");
            Until(t,()=>t.Available(Good.Bread)==2);
            Check(t.Available(Good.Grain)==0 && t.Available(Good.Flour)==0 && t.Today.Baked==2,"Only bread went to the hall");
            t.DayTick=Town.SupperTick-1;
            t.Tick(.05f);
            Check(t.Today.Supper==2 && t.Available(Good.Bread)==0,"Supper eats both loaves once");
        }
        var booked=Chain(true);
        Until(booked,()=>booked.Workers[6].Task==Work.FetchFood);
        booked=Copy(booked);
        Check(booked.ValidBreadRoutes() && booked.ValidHauling() && booked.Reserved(Good.Grain)==1,"Restore reserved pickup");
        var bad=Copy(booked);
        bad.Workers[6].Product=Good.Flour;
        Check(!bad.ValidBreadRoutes(),"Reject a false pickup");
        booked.Suspend(1);
        Check(booked.Reserved(Good.Grain)==1 && booked.Carried(Good.Grain)==0 && booked.Workers[6].HaulTrip==0,"Cancel before pickup");
        Check(booked.Demolish(1) && booked.GrainSeeds==1 && booked.Reserved(Good.Grain)==1,"Recover uncollected harvest once");

        var loaded=Chain(true);
        Until(loaded,()=>loaded.Carried(Good.Grain)>0);
        loaded=Copy(loaded);
        Check(loaded.ValidBreadRoutes() && loaded.ValidHauling(),"Restore loaded post trip");
        loaded.Suspend(1);
        loaded.Suspend(2);
        Until(loaded,()=>loaded.Available(Good.Grain)==1);
        Check(loaded.GrainSeeds==1 && loaded.Carried(Good.Grain)==0 && loaded.ValidHauling(),"Closed mill returns one load");

        var remote=Chain(false);
        remote.Sites[2].X=15;
        Until(remote,()=>remote.Carried(Good.Grain)>0);
        remote.Suspend(1);
        Until(remote,()=>remote.Available(Good.Grain)==1);
        Check(remote.Sites[2].Stores[(int)Good.Grain]==0,"Do not route through a missing bridge");

        var pending=Chain(true);
        pending.Suspend(2);
        Until(pending,()=>pending.Workers[6].Task==Work.FetchFood);
        pending.SetStock(Good.Grain,pending.SpaceFor(Good.Grain));
        pending.Tick(8);
        Check(pending.Reserved(Good.Grain)==1 && pending.Carried(Good.Grain)==0 && pending.GrainSeeds==0,
            "Full public storage leaves the uncollected harvest and seed at the farm");
        pending.SetStock(Good.Grain,0);
        Until(pending,()=>pending.Available(Good.Grain)==1);
        Check(pending.Reserved(Good.Grain)==0 && pending.GrainSeeds==1,"Freeing space restarts the pickup");

        int Travel(bool paved)
        {
            var t=Chain(false);
            t.Trees.Clear();
            if(paved) Check(t.BuildRoad(-5,-4,0,-4),"Road between gates");
            Until(t,()=>t.Carried(Good.Grain)>0);
            int start=t.DayTick;
            Until(t,()=>t.Sites[2].Stores[(int)Good.Grain]==1);
            return t.DayTick-start;
        }
        Check(Travel(true)==Travel(false),"Decorative roads preserve gate travel time");

        var full=Chain(false);
        Check(full.AssignHut(2,2),"Name resting miller");
        full.Workers[2].Task=Work.Sleeping;
        full.Workers[1].Chest[0]=new PackSlot {Good=Good.Flour,Count=1};
        full.SetStock(Good.Grain,full.SpaceFor(Good.Grain));
        Until(full,()=>full.Carried(Good.Grain)>0);
        Check(full.Workers.Any(w=>w.Task==Work.DeliverFood && w.Cargo==Good.Grain),"Empty local input works with a full hall");
        Until(full,()=>full.Sites[2].Stores[(int)Good.Grain]==1);
        Check(full.Workers[1].Chest[0].Count==1 && full.Carried(Good.Flour)==0,"Leave private flour alone");
        foreach(bool overrideOrder in new[]{false,true})
        {
            var day=new Town();
            day.SetStock(Good.Bread,0);
            day.SetStock(Good.Flour,1);
            day.Sites.Add(new Site {Kind=Kind.Quarry,X=-5,Complete=true});
            day.Sites.Add(new Site {Kind=Kind.Bakery,X=5,Complete=true});
            for(int i=1;i<day.Workers.Count;i++) day.Workers[i].Task=Work.Sleeping;
            if(overrideOrder) day.Prioritize(1);
            day.Tick(.05f);
            Check(day.Workers[0].SiteIndex==(overrideOrder?1:2),"Player priority before supper, supper before automatic quarry");
        }
        Console.WriteLine("Passed local bread delivery and supper with and without a post.");
    }
}
