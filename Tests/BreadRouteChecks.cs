using System;
using System.Linq;
using System.Text.Json;
using Hills;

namespace Hills
{
    public partial class Town
    {
        internal void CheckWaitingWorkshop(int index) => Assign(index,DispatchRoster());
    }
}

static class BreadRouteChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    internal static Town Chain(bool post)
    {
        var t=new Town { GrainSeeds=0 };
        t.SetStock(Good.Bread,0);
        t.Sites.Add(new Site {Kind=Kind.Farm,X=-5,Z=-5,Complete=true,Field=new[]{new CropSquare(-5,-3){Tilled=true}},Beds=new[]{Site.Ripe}});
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

    internal static Town Copy(Town t)
    {
        var options=new JsonSerializerOptions {IncludeFields=true,IgnoreReadOnlyProperties=true};
        return JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
    }

    static void VillageOpening()
    {
        foreach(var map in Enum.GetValues<Valley>())
        foreach(var mode in Enum.GetValues<Difficulty>())
        foreach(int seed in new[]{7,17})
        {
            var village=Town.NewValley(seed,map,mode);
            village.DayTick=Town.DaySeconds*20/4;
            village.ReleaseControl();
            village.Tick((Town.SupperTick-village.DayTick)/20f);
            string start=$"{map} {mode} seed {seed}";
            Check(village.LastSupper==(mode==Difficulty.Hard ? 0 : 8),"Opening provisions "+start);
            village.Tick(Town.DaySeconds-Town.SupperTick/20f);
            Check(village.Beds>=2,"First cottage by dawn "+start);
            village.Tick(Town.SupperTick/20f);
            Check(village.LastSupper==8 && village.Today.Baked>=4,"Local bread for second supper "+start);
            Check(village.PlanningInterval>=33*20,"Return to regular reviews "+start);
        }

        foreach(var map in Enum.GetValues<Valley>())
        {
            var late=Town.NewValley(18,map,Difficulty.Hard);
            late.DayTick=Town.DaySeconds*20/4;
            late.ReleaseControl();
            late.Tick(Town.DaySeconds+(Town.SupperTick-late.DayTick)/20f);
            Check(late.LastSupper==8,"Deliver the last loaf before supper on "+map);
        }

        var town=Town.NewValley(7);
        for(int i=0;i<2;i++) town.Tick(town.PlanningInterval/20f);
        int wait=town.PlanningInterval;
        town.Tick(5);
        Check(wait<=20*20 && town.PausePlanning(),"Pause a shorter opening review");
        town.Tick((Town.NightTick-town.DayTick)/20f);
        town=Copy(town);
        Check(town.SetPlanning(true) && town.PlanningInterval==wait,"Restore the same opening interval");
        town.Tick((Town.DaySeconds*20-town.DayTick-1)/20f);
        Check(town.PlanningTicks==100,"Pause and night preserve elapsed daylight");
        town.Tick((wait-100)/20f);
        Check(town.PlanningReview==3 && town.PlanningTicks==0,"Resume at the saved deadline");
    }

    static void StoneDelivery()
    {
        foreach(var kind in new[]{Kind.Windmill,Kind.Bakery})
        {
            var t=new Town();
            var spare=t.Workers[1];
            t.Workers.RemoveRange(1,t.Workers.Count-1);
            t.SetHaulers(0);
            t.Sites.Add(new Site {Kind=Kind.Quarry,Complete=true,X=-5});
            t.Sites.Add(new Site {Kind=kind,X=5,Planks=1,CrewLimit=3});
            var queue=Copy(t);
            queue.Sites.Insert(2,new Site {Kind=Kind.Cottage,Z=5,Planks=1});
            queue.Tick(.05f);
            Check(queue.Crew(3)==0,"No leapfrogging an earlier construction order");
            var priority=Copy(t);
            priority.Priority=1;
            priority.Tick(.05f);
            Check(priority.Crew(1)==1 && priority.Available(Good.Stone)==3,"Keep the player's workshop first");
            var packed=Copy(t);
            packed.PackedSupper=true;
            packed.Tick(.05f);
            Check(packed.Crew(1)==1,"No rush while supper is packed");
            t.Tick(.05f);
            Check(t.Workers[0].SiteIndex==2 && t.Workers[0].Cargo==Good.Stone,"Send stone before routine quarry work");
            t=Copy(t);
            t.Workers.Add(spare);
            t.Tick(.05f);
            Check(t.Crew(2)==1 && t.Available(Good.Stone)==2 && t.Sites[2].Stones==0,"One stone in transit after restore");
        }
    }

    internal static Town LateFlour(out Town week)
    {
        var t=Town.NewValley(0,Valley.Meadow,Difficulty.Easy);
        t.SetPlanning(true);
        week=Copy(t);
        t.Mode=Difficulty.Normal;
        t.Bridges[0]=-9; // Leave the eastern bakery lane clear.
        t.Trees.Clear();
        t.PackedSupper=false;
        t.SetStock(Good.Bread,2);
        t.SetStock(Good.Grain,0);
        t.SetStock(Good.Flour,0);
        // A single late batch can feed the four remaining diners. The first
        // bakery is nearer the mill but its return journey is much longer.
        t.DayTick=Town.SupperTick-390;
        foreach(var (kind,x,z) in new[]{(Kind.Windmill,-7,4),(Kind.Bakery,-11,4),(Kind.Bakery,3,0)})
        {
            Check(t.Place(kind,x,z),"Place comparison workshop "+x);
            t.Sites[^1].Complete=true;
        }
        t.Sites[1].Ready=Good.Flour;
        t.Sites[1].ReadyCount=1;
        t.OpenDay();
        return t;
    }

    public static void Supper()
    {
        StoneDelivery();
        VillageOpening();
        var t=LateFlour(out var week);
        // Same shortage, no override. A helper finishing at the mill can save
        // the empty leg and get one of the nearer oven's loaves home before supper.
        var local=Copy(t);
        local.Workers[4].X=local.Sites[1].GateX;
        local.Workers[4].Z=local.Sites[1].GateZ;
        Until(local,()=>local.DayTick==Town.SupperTick);
        Console.WriteLine($"Gate helper fed {local.LastSupper}/8, baked {local.Today.Baked}, waiting {local.Today.Ticks(SiteActivity.Flour)}");
        Check(local.LastSupper>=6 && local.Today.Baked==2 && local.ValidEconomy(),
            "The helper gets at least one loaf home for two more diners");

        foreach(var (priority,pause) in new[]{(0,false),(2,false),(3,false),(3,true)})
        {
            var run=Copy(t);
            if(pause) Check(run.PausePlanning(),"Keep Liv appointed");
            run.HaulPriority=priority;
            run.Tick(.05f);
            var trip=run.Workers.Single(w=>w.Task==Work.FetchFood);
            Check(trip.SiteIndex==(priority==2 ? 2 : 3),"Correct receiver booked");
            Until(run,()=>run.Carried(Good.Flour)==1);
            run=Copy(run);
            Check(run.Temporary==pause && run.GuidingHero && run.ValidBreadRoutes() &&
                run.Carried(Good.Flour)==1 && run.HaulPriority==priority,"Restore active flour shipment");
            Until(run,()=>run.DayTick==Town.SupperTick);
            int served=priority==2 ? 4 : 8;
            Check(run.LastSupper==served && run.Today.Fed==served && run.Today.Diners==8 &&
                run.Today.Baked==2 && run.Today.Supper==served/2 && run.Today.Ticks(SiteActivity.Flour)>0,
                "Supper uses delivered loaves only");
            if(pause) Check(run.PlanningTicks==0 && run.SetPlanning(true) && run.Steward==1 &&
                run.HaulPriority==3 && run.GuidingHero,"Resume without losing the order or Runa");
            Until(run,()=>run.Day==2);
            run=Copy(run);
            int left=priority==2 ? 2 : 0;
            Check(run.ValidEconomy() && run.Yesterday.Fed==served && run.Yesterday.Diners==8 &&
                run.Today.Diners==0 && run.Yesterday.Baked==2 && run.Yesterday.Ticks(SiteActivity.Flour)>0 &&
                run.Available(Good.Bread)==left && run.Carried(Good.Bread)==0 && run.Reserved(Good.Bread)==0 &&
                run.Balance(Good.Bread,true)==left-2,"Late bread rolls into tomorrow exactly once");
            Console.WriteLine($"Haul first {priority}, pause {pause}: fed {served}/8, baked 2, stored at dawn {left}, flour wait {run.Yesterday.Ticks(SiteActivity.Flour)} oven ticks");
            if(pause)
            {
                Until(run,()=>run.PlanningRound==1);
                Check(run.Planning && run.Steward==1 && run.HaulPriority==3 && run.GuidingHero,
                    "Liv acts on the next daylight review after the shortage");
            }
            run.Yesterday.Fed=9;
            Check(!run.ValidEconomy(),"Reject a fabricated meal count");
        }

        foreach(bool loaded in new[]{false,true})
        {
            var run=Copy(t);
            run.Tick(.05f);
            if(loaded) Until(run,()=>run.Carried(Good.Flour)==1);
            run=Copy(run);
            Check(SettlementCheckpoint.Accepts(run,false),"Recover chosen flour trip");
            run.Suspend(3);
            Check(!run.Claims.FoodReceiverBusy(3) && run.ValidBreadRoutes(),"Release closed receiver");
            if(loaded)
            {
                run.Suspend(2); // Prevent a new Hall order on the unload step.
                Until(run,()=>run.Available(Good.Flour)==1);
                Check(run.Sites[1].ReadyCount==0 && run.Carried(Good.Flour)==0,"Return one loaded sack");
            }
            else Check(run.Sites[1].ReadyCount==1 && run.Carried(Good.Flour)==0,"Leave unclaimed flour");
            Check(run.ValidEconomy() && run.Today.Baked==0 && run.Available(Good.Bread)==2,"No forecast stock");
        }

        var mayor=Copy(week);
        mayor.Tick(10);
        int elapsed=mayor.PlanningTicks;
        Check(elapsed>0 && mayor.PausePlanning(),"Pause mid-review");
        mayor.Tick(40);
        mayor=Copy(mayor);
        Check(mayor.Sites.Count==1 && mayor.PlanningTicks==elapsed && mayor.Steward==1 && mayor.GuidingHero,
            "Pause construction decisions only");
        Check(mayor.SetPlanning(true),"Reinstate Liv");
        Until(mayor,()=>mayor.PlanningTicks==mayor.PlanningInterval-1);
        Check(mayor.Sites.Count==1,"No early order");
        mayor.Tick(.05f);
        Check(mayor.Sites.Count==2 && mayor.PlanningRound==1 && mayor.PlanningTicks==0,"One order at the retained deadline");
        Check(mayor.PausePlanning() && mayor.SetPlanning(false) && mayor.Steward<0 && !mayor.Temporary,
            "Permanent takeover from a pause");

        for(int i=1;i<=7;i++)
        {
            week.Tick(Town.DaySeconds);
            Check(week.Yesterday.Fed==8 && week.Yesterday.Diners==8 && week.MealsServed==8*i &&
                week.Villagers==8 && week.Steward==1 && week.GuidingHero,"Unattended supper day "+i);
            Check(week.Flow(1).Other==0 && (i!=1 || week.Flow(1).Used==0),"Food reconciles including packed supper");
            foreach(Good good in Enum.GetValues<Good>())
                if(good!=Good.None) Check(week.Flow(1,good).Other==0,$"Unexplained {good} on day {i}");
            if(i==4) Check(week.Beds==8,"Liv houses everyone by the fourth dawn after arrival");
        }
        Check(week.Yesterday.Baked>0 && week.Beds==8 && week.PlanningRound>=10,"Sustained autonomous production");
        Console.WriteLine("Passed late flour comparison, mayor handoff and 56 unattended meals.");
    }

    internal static void GatePickup(bool report=false)
    {
        foreach(bool post in new[]{false,true})
        {
            var t=Chain(post);
            t.Sites[1].Suspended=true;
            var mill=t.Sites[2];
            mill.Ready=Good.Flour;
            mill.ReadyCount=1;
            Check(t.TakeControl(1),"Control one helper");
            foreach(int i in new[]{1,2,3,4})
            {
                t.Workers[i].X=mill.GateX;
                t.Workers[i].Z=mill.GateZ;
            }
            t.Workers[2].Task=Work.Sleeping;
            t.Tick(.05f);
            var trip=t.Workers.Single(w=>w.Task==Work.FetchFood);
            Check(t.Workers[1].Task==Work.Manual,"Keep direct control at pickup");
            Check(trip.SiteIndex==3 && mill.ReadyCount==1 && trip.Cargo==Good.None,"Reserve only the receiver");
            int pickup=1;
            Until(t,()=>{ if(mill.ReadyCount==0) return true; pickup++; return false; });
            Check(trip.Task==Work.DeliverFood && trip.Cargo==Good.Flour,"Load the batch exactly once");
            int delivery=pickup;
            Until(t,()=>{ if(trip.Task!=Work.DeliverFood) return true; delivery++; return false; });
            Check(trip.Cargo==Good.None && t.Sites[3].Stores[(int)Good.Flour]==1,"Deliver one unit to the oven");
            if(report) Console.WriteLine($"post={post} worker={trip.Face} pickup={pickup} delivered={delivery}");
            else
            {
                Check(trip==t.Workers[post ? 6 : 3],"Prefer the first awake helper at the gate after appointed porters");
                if(!post) Check(pickup==2,"Load at the gate on the next step");
            }
        }
    }

    static void EqualBakeryTrips()
    {
        foreach(int preference in new[]{0,2,4,5})
        {
            var t=Chain(false);
            t.Sites[1].Suspended=true;
            t.Sites[1].Z=5;
            var mill=t.Sites[2];
            mill.Ready=Good.Flour;
            mill.ReadyCount=1;
            t.Sites.Add(new Site {Kind=Kind.Bakery,X=-5,Z=-5,Complete=true});
            t.Sites.Add(new Site {Kind=Kind.Bakery,X=15,Z=4,Complete=true});
            float Trip(Site site)=>t.TravelTime(mill.GateX,mill.GateZ,site.GateX,site.GateZ);
            Check(Trip(t.Sites[3])>0 && Trip(t.Sites[3])==Trip(t.Sites[4]) && Trip(t.Sites[5])<0,
                "Two equal bakery trips and a blocked gate");
            t.HaulPriority=preference;
            t.Tick(.05f);
            var trip=t.Workers.Single(w=>w.Task==Work.FetchFood);
            Check(trip.SiteIndex==(preference==4 ? 4 : 3),"Prefer a reachable bakery, then the earliest equal trip");
        }
    }

    internal static void WaitingPickup()
    {
        var waiting=Chain(false);
        void CheckInputs()
        {
            waiting.CheckWaitingWorkshop(2);
            waiting.CheckWaitingWorkshop(3);
        }
        CheckInputs();
        long start=GC.GetAllocatedBytesForCurrentThread();
        for(int i=0;i<20;i++) CheckInputs();
        long bytes=GC.GetAllocatedBytesForCurrentThread()-start;
        Check(waiting.Sites[2].Status=="Needs Grain" && waiting.Sites[3].Status=="Needs Flour",
            "Waiting mill and bakery must report their own missing inputs");
        Check(bytes==0,"Waiting for grain and flour allocated "+bytes+" bytes");

        EqualBakeryTrips();
        var t=Chain(false);
        t.Sites[1].Suspended=true;
        var mill=t.Sites[2];
        mill.Ready=Good.Flour;
        mill.ReadyCount=1;
        Check(t.AssignHut(2,5),"Appoint the miller");
        t.Workers[5].Task=Work.Sleeping;
        t.Workers[0].X=mill.GateX;
        t.Workers[0].Z=mill.GateZ;
        t.Tick(.05f);
        Check(mill.ReadyCount==1 && !t.Workers.Any(w=>w.Task==Work.FetchFood) &&
            !t.Claims.FoodReceiverBusy(3),"Wait without booking while the miller rests");
        t.Sites.Add(new Site {Kind=Kind.Bakery,X=-8,Z=-5,Complete=true});
        t.HaulPriority=4;
        t.Workers[5].Task=Work.Idle;
        t.Tick(.05f);
        var trip=t.Workers.Single(w=>w.Task==Work.FetchFood);
        Check(trip==t.Workers[5] && trip.SiteIndex==4,"Use the named worker and current priority when work resumes");
    }

    static void Orders()
    {
        foreach(bool blocked in new[]{false,true})
        {
            var t=Chain(false);
            t.Sites[1].Suspended=true;
            var mill=t.Sites[2];
            mill.Ready=Good.Flour;
            mill.ReadyCount=1;
            t.Sites.Add(new Site {Kind=Kind.Bakery,X=-8,Z=-5,Complete=true,Suspended=blocked});
            t.Prioritize(3);
            t.HaulPriority=4;
            t.Tick(.05f);
            var trip=t.Workers.Single(w=>w.Task==Work.FetchFood);
            Check(trip.SiteIndex==(blocked?3:4) && t.Priority==3,"Separate flour delivery and labour priorities");
            t.HaulPriority=3;
            Until(t,()=>trip.Task==Work.DeliverFood);
            Check(trip.SiteIndex==(blocked?3:4),"Do not divert a booked order");
        }
        foreach(bool capped in new[]{false,true})
        {
            var route=Chain(false);
            route.Sites[1].Suspended=true;
            route.Sites[2].Ready=Good.Flour;
            route.Sites[2].ReadyCount=1;
            route.Sites.Add(new Site {Kind=Kind.Bakery,X=-8,Z=-5,Complete=true});
            route.SetStock(Good.Bread,4);
            route.Sites[3].StockTarget=capped ? 4 : 0;
            route.Prioritize(4);
            route.HaulPriority=capped ? 3 : 0;
            route.Tick(.05f);
            Check(route.Workers.Single(w=>w.Task==Work.FetchFood).SiteIndex==(capped?4:3),
                "Labour preference does not divert flour and a met target refuses new inputs");
        }
        var queued=Chain(true);
        foreach(int i in new[]{1,2})
        {
            queued.Sites[i].Ready=i==1 ? Good.Grain : Good.Flour;
            queued.Sites[i].ReadyCount=1;
        }
        queued.HaulPriority=2;
        queued.Tick(.05f);
        Check(queued.Workers[6].Product==Good.Flour,"Hauler collects selected output first");

        var t2=Chain(false);
        t2.Sites[1].Suspended=true;
        t2.SetStock(Good.Grain,1);
        t2.SetStock(Good.Flour,4);
        t2.Sites[2].StockTarget=4;
        t2.Prioritize(2);
        t2.HaulPriority=3;
        t2.Sites[3].Suspended=true;
        t2.Tick(.05f);
        Check(t2.Sites[2].Status=="Target reached" && t2.Available(Good.Grain)==1,"Custom target beats labour preference");
        t2.SetStock(Good.Flour,3);
        Until(t2,()=>t2.Workers.Any(w=>w.Product==Good.Flour && w.Task==Work.Processing));
        t2.Sites[2].StockTarget=2;
        Until(t2,()=>t2.Available(Good.Flour)==4);
        Check(t2.Sites[2].MadeToday==1,"Finish one batch after target changes");
        var copy=Copy(t2);
        Check(copy.ValidEconomy() && copy.Sites[2].StockTarget==2 && copy.HaulPriority==3,"Restore workshop orders");
        copy.Sites[2].StockTarget=-1;
        Check(!copy.ValidEconomy(),"Reject a negative goal");
        copy=Copy(t2);
        copy.HaulPriority=copy.Sites.Count;
        Check(!copy.ValidEconomy(),"Reject missing delivery site");
        t2.DayTick=Town.DaySeconds*20-1;
        t2.Tick(.05f);
        Check(t2.Sites[2].MadeToday==0 && t2.Sites[2].StockTarget==2,"Reset production only");
        Check(t2.Demolish(1) && t2.Priority==1 && t2.HaulPriority==2,"Preferences follow their buildings");
        Check(t2.Demolish(2) && t2.HaulPriority==0,"Remove delivery preference");

        var logs=new Town();
        logs.Sites.Add(new Site { Kind=Kind.Woodcutter,X=-5,Complete=true });
        logs.Sites[1].Stores[(int)Good.Log]=1;
        logs.Sites.Add(new Site { Kind=Kind.Sawmill,X=-5,Z=-5,Complete=true });
        logs.Sites.Add(new Site { Kind=Kind.Sawmill,X=3,Z=-5,Complete=true });
        logs.HaulPriority=3;
        logs.Tick(.05f);
        Check(logs.Workers.Any(w=>w.Task==Work.FetchLog && w.SiteIndex==3),"Send the only log to the selected mill");
        var rack=new Town();
        rack.Sites.Add(new Site {Kind=Kind.Woodcutter,X=-4,Complete=true,StockTarget=2});
        rack.Sites[1].Stores[(int)Good.Log]=2;
        rack.Prioritize(1);
        rack.Tick(.05f);
        Check(rack.Sites[1].Status=="Target reached","Woodcutter targets count the local rack");
        rack.Sites[1].StockTarget=Site.LogCapacity+1;
        Check(!rack.ValidEconomy(),"Reject goals beyond the physical rack");

        var field=Chain(false);
        field.Sites[1].StockTarget=2;
        field.SetStock(Good.Grain,2);
        field.Tick(.05f);
        Check(field.Sites[1].Status=="Target reached" && field.Sites[1].Beds[0]==Site.Ripe,
            "Do not pick another sheaf when the goal is met");
        field.Sites[1].StockTarget=0;
        Until(field,()=>field.Sites[1].MadeToday>0);
        Console.WriteLine("Passed independent labour and hauling, targets, dawn and recovery.");
    }

    static void FoodCart()
    {
        var t=Chain(true);
        var mill=t.Sites[2];
        t.Sites[1].Suspended=true;
        mill.Ready=Good.Flour;
        mill.ReadyCount=1;
        var carrier=t.Workers[6];
        Until(t,()=>carrier.Task==Work.FetchFood);
        Check(!t.UsesFoodCart(carrier),"hand carry before research");
        t.Knowledge[(int)Study.Handcarts]=true;
        Check(t.UsesFoodCart(carrier) && carrier.LoadCount==0 && mill.ReadyCount==1,"approach with an empty cart");
        var cancel=Copy(t);
        cancel.Suspend(3);
        Check(!cancel.UsesFoodCart(cancel.Workers[6]) && cancel.Sites[2].ReadyCount==1,"empty cancellation");
        Until(t,()=>carrier.Task==Work.DeliverFood);
        Check(t.UsesFoodCart(carrier) && carrier.LoadCount==1 && carrier.Cargo==Good.Flour &&
            !carrier.CartLog && mill.ReadyCount==0,"cart takes one sack");
        var diverted=Copy(t);
        var porter=diverted.Workers[6];
        Until(diverted,()=>porter.Cursor==porter.Path.Count-1 && porter.Steps is >0 and <=4);
        Check(diverted.ApproachingFoodGate(porter),"current bakery route");
        diverted.Suspend(3);
        Check(!diverted.ApproachingFoodGate(porter),"old route cannot dock at the hall");
        Check(porter.Task==Work.Back && diverted.UsesFoodCart(porter) && porter.LoadCount==1,"return the same sack");
        int stock=diverted.Available(Good.Flour);
        Until(diverted,()=>porter.Cargo==Good.None);
        Check(!diverted.UsesFoodCart(porter) && diverted.Available(Good.Flour)==stock+1,"unload once at hall");
        var restored=Copy(t);
        Check(restored.UsesFoodCart(restored.Workers[6]),"restore loaded cart");
        Until(restored,()=>restored.Workers[6].Cargo==Good.None);
        Check(!restored.UsesFoodCart(restored.Workers[6]) && restored.Sites[3].Stores[(int)Good.Flour]==1,"unload at bakery");

        var hand=Chain(false);
        hand.Knowledge[(int)Study.Handcarts]=true;
        Until(hand,()=>hand.Workers.Any(w=>w.Task==Work.DeliverFood));
        Check(!hand.Workers.Any(hand.UsesFoodCart),"no hauling post trip for a producer");
    }

    public static void Run()
    {
        FoodCart();
        GatePickup();
        WaitingPickup();
        Orders();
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
        baker.Product=Good.Bread;
        Check(ovens.Baking(oven),"Bread uses the oven");
        foreach(bool post in new[]{false,true})
        {
            var t=Chain(post);
            Until(t,()=>t.Workers.Any(w=>w.Cargo==Good.Grain && w.Task!=Work.CarrySheaf));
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
        bad=Copy(booked);
        bad.Workers[6].CarriesSeed=true;
        Check(!bad.ValidBreadRoutes(),"An empty porter cannot already own a seed");
        var interrupted=Copy(booked);
        interrupted.Suspend(2);
        Check(interrupted.Sites[1].ReadyCount==1 && interrupted.Workers[6].Task==Work.Back &&
            !interrupted.Claims.FoodReceiverBusy(2) && interrupted.ValidBreadRoutes(),
            "Closing the receiver releases the pickup without taking the harvest");
        booked.Suspend(1);
        Check(booked.Reserved(Good.Grain)==1 && booked.Carried(Good.Grain)==0 && booked.Workers[6].HaulTrip==0,"Cancel before pickup");
        Check(booked.Demolish(1) && booked.GrainSeeds==1 && booked.Reserved(Good.Grain)==1,"Recover uncollected harvest once");

        var loaded=Chain(true);
        Until(loaded,()=>loaded.Workers.Any(w=>w.Cargo==Good.Grain && w.Task!=Work.CarrySheaf));
        loaded=Copy(loaded);
        Check(loaded.ValidBreadRoutes() && loaded.ValidHauling(),"Restore loaded post trip");
        var delivered=Copy(loaded);
        var porter=delivered.Workers[6];
        FoodDelivery.HandOff(porter,delivered.Sites,ref delivered.GrainSeeds);
        bool rejected=false;
        try { FoodDelivery.HandOff(porter,delivered.Sites,ref delivered.GrainSeeds); }
        catch(InvalidOperationException) { rejected=true; }
        Check(rejected && delivered.Sites[2].Stores[(int)Good.Grain]==1 && delivered.GrainSeeds==1 &&
            porter.Task==Work.Back && porter.Cargo==Good.None,"Reject a repeated handoff before mutation");
        var reopened=Copy(loaded);
        reopened.Sites[1].Policy=Planting.Finish;
        reopened.Suspend(2);
        reopened.Suspend(2);
        Until(reopened,()=>reopened.GrainSeeds==1);
        Check(reopened.Available(Good.Grain)+reopened.Carried(Good.Grain)==1 &&
            reopened.Workers.All(w=>!w.CarriesSeed),"Reissuing returned grain never creates another seed");
        loaded.Suspend(1);
        loaded.Suspend(2);
        Until(loaded,()=>loaded.Available(Good.Grain)==1);
        Check(loaded.GrainSeeds==1 && loaded.Carried(Good.Grain)==0 && loaded.ValidHauling(),"Closed mill returns one load");

        var remote=Chain(false);
        remote.Sites[2].X=15;
        Until(remote,()=>remote.Workers.Any(w=>w.Cargo==Good.Grain && w.Task!=Work.CarrySheaf));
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
            Until(t,()=>t.Workers.Any(w=>w.Cargo==Good.Grain && w.Task!=Work.CarrySheaf));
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
        Until(full,()=>full.Workers.Any(w=>w.Cargo==Good.Grain && w.Task!=Work.CarrySheaf));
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
