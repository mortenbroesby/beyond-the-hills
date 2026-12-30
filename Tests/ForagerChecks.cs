using System;
using System.Text.Json;
using Hills;

static class ForagerChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static void Until(Town t,Func<bool> done)
    {
        for(int i=0;i<3200 && !done();i++) t.Tick(.05f);
        Check(done(),"Forager stalled at "+t.Sites[1].Status);
    }

    static void UntilGarden(Town t,Func<bool> done)
    {
        for(int i=0;i<1800 && !done();i++) t.Tick(.05f);
        Check(done(),"Shared garden stalled");
    }

    static void FishingHandoff()
    {
        var t=new Town();
        var hut=new Site { Kind=Kind.Fishery,X=5,Z=4,Complete=true };
        t.Sites.Add(hut);
        t.Workers[1].FishingSkill=2;
        t.Tick(.05f);
        var fisher=t.Workers[1];
        Check(t.HutWorker(hut)==fisher && fisher.Task==Work.Fishing,"Remember the experienced fisherman");
        Check(t.TakeControl(1) && fisher.Task==Work.Manual && t.Fish==0 && fisher.FishingSkill==2,"Cancel an unfinished cast");
        t.Tick(2);
        Check(t.HutWorker(hut)==fisher && !t.Workers.Exists(w=>w.Task==Work.Fishing),"No substitute during personal play");
        t.ReleaseControl();
        Until(t,()=>fisher.Task==Work.Fishing);
        hut.HutFace=t.Workers[0].Face;
        Check(!t.ValidForaging(),"Reject a cast for a different worker");
        hut.HutFace=fisher.Face;
        Until(t,()=>fisher.Catch);
        Check(t.TakeControl(1) && t.Fish==0 && t.ValidForaging(),"Keep returning catch");
        var options=new JsonSerializerOptions { IncludeFields=true,IgnoreReadOnlyProperties=true };
        t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
        hut=t.Sites[1];
        fisher=t.Workers[1];
        Until(t,()=>fisher.Task==Work.Manual);
        Check(t.Fish==1 && t.HutWorker(hut)==fisher && t.ValidForaging(),"Restore and deliver one fish");
        Check(t.FishFromShore() && t.AssignHut(1,2) && fisher.Task==Work.Fishing,"Keep independent cast after reassignment");
        t.StopFishing();
        t.ReleaseControl();
        t.SmokedFish=t.Villagers-1;
        t.Tick(2);
        Check(t.HutWorker(hut)==t.Workers[2] && hut.Status=="Supper covered" &&
            !t.Workers.Exists(w=>w.Task==Work.Fishing),"Retain appointment at meal cap");
        t.SmokedFish--;
        Until(t,()=>t.Workers[2].Task==Work.Fishing);
        Check(t.AssignHut(1,0) && t.Workers[2].Task!=Work.Fishing && t.Fish==1,"Replacing a hut cast gives no fish");
        var second=new Site { Kind=Kind.Forager,X=-5,Complete=true };
        t.Sites.Add(second);
        Check(!t.AssignHut(2,0),"No double appointment");
        second.HutFace=hut.HutFace;
        Check(!t.ValidForaging(),"Reject duplicate across professions");
        second.HutFace=-1;
        t.Suspend(1);
        Check(t.HutWorker(hut)==null && t.ValidForaging(),"Suspension releases the fisherman");

        var pair=new Town();
        pair.Sites.Add(new Site {Kind=Kind.Fishery,X=5,Z=4,Complete=true});
        pair.Sites.Add(new Site {Kind=Kind.Fishery,X=5,Z=-4,Complete=true});
        pair.Fish=pair.Villagers;
        pair.Tick(.05f);
        Check(pair.HutWorker(pair.Sites[1])!=null && pair.HutWorker(pair.Sites[2])!=null &&
            pair.ValidForaging(),"Two distinct appointments while supper is covered");
        pair.Prioritize(2);
        pair.Fish--;
        pair.Tick(.05f);
        Check(pair.HutWorker(pair.Sites[2]).Task==Work.Fishing &&
            pair.Workers.FindAll(w=>w.Task==Work.Fishing).Count==1,"Prioritised hut fills the last meal");
        pair.Sites[1].HutFace=99;
        Check(!pair.ValidForaging(),"Reject a missing fisherman");
    }

    static void Handoff()
    {
        var t=new Town();
        t.Sites.Add(new Site {Kind=Kind.Forager,X=5,Complete=true});
        t.Tick(.05f);
        int i=t.Workers.IndexOf(t.HutWorker(t.Sites[1]));
        int other=i==1 ? 2 : 1;
        Check(t.TakeControl(i) && t.Workers[i].Task==Work.Manual,"Immediate personal control");
        t.Tick(2);
        Check(t.HutWorker(t.Sites[1])==t.Workers[i] && t.Sites[1].Status=="Under your control" &&
            !t.Workers.Exists(w=>w.Task==Work.Forage),"Keep workplace during personal play");
        Check(t.TakeControl(other),"Switch residents");
        Until(t,()=>t.Workers[i].Task==Work.Forage);
        t.ReleaseControl();
        Until(t,()=>t.Workers[i].Basket);
        Check(t.TakeControl(i) && t.ValidForaging(),"Take over a loaded forager");
        var options=new JsonSerializerOptions { IncludeFields=true,IgnoreReadOnlyProperties=true };
        Town Restore() => JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
        t=Restore();
        t.Workers[i].PickupX++;
        Check(!t.ValidForaging(),"Reject a loaded trip away from the hut");
        t.Workers[i].PickupX--;
        Until(t,()=>t.Workers[i].Task==Work.Manual);
        Check(t.WaitingBaskets(t.Sites[1])==1 && t.Berries==0 && !t.Workers[i].Basket,
            "Basket stays at hut before pickup");
        t=Restore();
        Check(t.ValidForaging() && t.Controlled==i && t.HutWorker(t.Sites[1])==t.Workers[i],"Restore personal appointment");
        Until(t,()=>t.Berries>0);
        Check(t.Berries==1 && t.WaitingBaskets(t.Sites[1])==0,"One berry credited");
        t.ReleaseControl();
        Until(t,()=>t.Workers[i].Task==Work.Forage);
        t.TakeControl(i);
        Check(t.AssignHut(1,other),"Replace during personal control");
        t.ReleaseControl();
        Until(t,()=>t.Workers[other].Task==Work.Forage);
        Check(t.HutWorker(t.Sites[1])==t.Workers[other] && !t.HasHut(t.Workers[i]),"Replacement wins");
        t.TakeControl(other);
        t.Suspend(1);
        t.ReleaseControl();
        t.Tick(2);
        Check(t.HutWorker(t.Sites[1])==null && t.ValidForaging(),"Suspension releases the appointment");
    }

    static void FarmCrew()
    {
        var options=new JsonSerializerOptions { IncludeFields=true,IgnoreReadOnlyProperties=true };
        Town Restore(Town source) => JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(source,options),options);
        var t=Town.NewValley(mode:Difficulty.Easy);
        t.SetPlanning(false);
        var farm=new Site { Kind=Kind.Farm,X=5,Complete=true,Field=FieldOrderChecks.Prepared(3,3),Beds=new int[2] };
        t.Sites.Add(farm);
        t.GrainSeeds=1;
        Check(!t.AssignHut(1,t.Adventurer) && t.AssignHut(1,2) && !t.AssignHut(1,2,true) &&
            t.AssignHut(1,3,true) && !t.CanStaffHut(3) && t.ValidForaging(),"Distinct field roles");
        var busy=Restore(t);
        busy.Workers[2].X=4;
        busy.Workers[2].GoHome();
        busy.Tick(.05f);
        Check(busy.Sites[1].Status.Contains("finishing") && !busy.Workers.Exists(w=>w.Task==Work.Sow),
            "No substitute during another trip");
        Until(busy,()=>busy.Workers[2].Task==Work.Sow);
        var blocked=Restore(t);
        blocked.GrainSeeds=0;
        blocked.Tick(.05f);
        Check(blocked.FarmNeedsSeed && blocked.Sites[1].Status=="Needs grain seeds","No free planting");
        blocked.GrainSeeds=1;
        blocked.SetStock(Good.Grain,blocked.SpaceFor(Good.Grain));
        blocked.Tick(.05f);
        Check(blocked.Sites[1].Status=="Grain store full" && blocked.GrainSeeds==1,"Wait for storage");
        blocked.SetStock(Good.Grain,0);
        blocked.AutomaticField(1,false);
        foreach(var w in blocked.Workers) if(!w.Adventurer) w.Task=Work.Sleeping;
        blocked.Tick(.05f);
        Check(blocked.Sites[1].Status=="Needs a farmer","Automatic labour shortage");
        blocked.Workers[1].Task=Work.Idle;
        blocked.Tick(.05f);
        Check(blocked.Workers[1].Task==Work.Sow,"Resume automatic staffing when a worker returns");

        var bad=Restore(t);
        bad.Sites[1].HarvestFace=farm.HutFace;
        Check(!bad.ValidForaging(),"Duplicate farm assignment");
        bad.Sites[1].HarvestFace=Worker.HeroFace;
        Check(!bad.ValidForaging(),"Hero is not a field worker");
        bad.Sites[1].HarvestFace=99;
        Check(!bad.ValidForaging(),"Missing harvester");
        bad.Sites[1].HarvestFace=farm.HarvestFace;
        bad.Sites[1].Kind=Kind.Woodcutter;
        Check(!bad.ValidForaging(),"Harvest role outside a farm");
        t.Tick(.05f);
        Check(t.Workers[2].Task==Work.Sow && t.GrainSeeds==1 && t.AssignHut(1,4),"Replace during sowing");
        var paused=Restore(t);
        paused.Suspend(1);
        paused.Tick(20);
        Check(paused.GrainSeeds==1 && !paused.Sites[1].Sown && paused.CanStaffHut(3) && paused.CanStaffHut(4) &&
            !paused.AssignHut(1,2),"Suspend before spending seed");
        Until(t,()=>farm.Sown);
        Check(t.GrainSeeds==0 && t.Workers[2].Task==Work.Back,"Finish one sowing trip");
        Until(t,()=>t.Workers[4].Task==Work.TendField);
        t=Restore(t);
        farm=t.Sites[1];
        Until(t,()=>t.Workers[3].Task==Work.Harvest);
        Check(t.AssignHut(1,5,true) && t.Workers[3].Task==Work.Harvest,"Replace during harvest");
        Until(t,()=>t.Workers[3].CarriesSeed);
        Check(!farm.Sown && t.GrainSeeds==0 && t.Available(Good.Grain)==0,"Grain still travelling");
        t=Restore(t);
        farm=t.Sites[1];
        Check(t.ValidForaging() && t.HutWorker(farm)==t.Workers[4] && t.HutWorker(farm,true)==t.Workers[5] &&
            t.Profession(t.Workers[5])=="Harvester","Restore both appointments");
        Check(t.AutomaticField(1,false) && farm.HutFace<0 && farm.HarvestFace==5,"Dismiss just the farmer");
        t.Suspend(1);
        t.Tick(25);
        Check(t.Available(Good.Grain)==1 && t.GrainSeeds==1 && t.CanStaffHut(5),"One seed and one grain after suspension");

        var night=Town.NewValley(mode:Difficulty.Easy);
        night.SetPlanning(false);
        var plot=new Site {Kind=Kind.Farm,Complete=true,X=5,Field=FieldOrderChecks.Prepared(3,3),Beds=new int[2]};
        night.Sites.Add(plot);
        night.DayTick=Town.NightTick;
        Check(night.AssignHut(1,3),"Appoint before rest");
        night.Tick(2);
        Check(!plot.Sown && plot.Status.Contains("rest") && night.HutWorker(plot)==night.Workers[3],"Honour rest");
        night.DayTick=Town.DaySeconds*20-1;
        Until(night,()=>night.Workers[3].Task==Work.Sow);
        Check(night.AutomaticField(1,false) && night.AssignHut(1,2,true),"Automatic farmer and named harvest");
        Until(night,()=>night.Workers[2].Task==Work.Harvest);
        Check(night.AutomaticField(1,true) && !night.HasHut(night.Workers[2]),"Release the harvest role");
        Console.WriteLine("Passed farm staffing, rest, reassignment, seed custody and saved grain delivery.");
    }

    static void PaintedBushes()
    {
        var t=new Town();
        t.Trees.Clear();
        Array.Fill(t.Discovered,-1);
        var hut=new Site { Kind=Kind.Forager,X=5,Complete=true };
        t.Sites.Add(hut);
        var edge=new CropSquare(hut.GateX,hut.GateZ-12);
        var outside=new CropSquare(edge.X+1,edge.Z);
        Check(!t.MarkBushes(1,edge,outside) && !t.MarkBushes(1,edge,edge) &&
            !t.MarkBushes(1,edge,new CropSquare(hut.X,hut.Z)) && hut.Patches.Count==0,"Atomic circle and occupancy");
        Check(t.MarkBushes(1,edge) && !t.MarkBushes(1,edge),"Mark once at radius 12: "+t.BushIssue(1,new[]{edge}));
        Until(t,()=>t.HutWorker(hut)?.PickupZ==edge.Z);
        Check(hut.Patches[0].Pending && hut.Patches[0].Age==0 && t.ValidForaging(),"No growth while walking");
        var options=new JsonSerializerOptions { IncludeFields=true,IgnoreReadOnlyProperties=true };
        t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
        hut=t.Sites[1];
        Check(t.ValidForaging() && hut.Patches[0].Pending,"Restore a distant planting order");
        hut.Patches[0].Picked=true;
        Check(!t.ValidForaging(),"A pending stake cannot have a mature canopy");
        hut.Patches[0].Picked=false;
        Until(t,()=>hut.Patches.Count==4 && !hut.Patches[0].Pending);
        Check(hut.Patches[0].Age>0 && !hut.Patches[0].Ripe && t.ValidForaging(),"Three starters plus a growing bush");
        hut.Patches[0].Age=BerryPatch.Ripen;
        Until(t,()=>t.HutWorker(hut)?.Basket==true);
        Check(!hut.Patches[0].Ripe && t.Berries==0 && t.ValidForaging(),"Distant harvest returns physically");
        t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
        Check(t.ValidForaging() && t.Sites[1].Patches[0].Picked,"A picked bush retains its canopy");
        Until(t,()=>t.Berries==1);
    }

    static void Clusters()
    {
        for(int facing=0;facing<4;facing++)
        {
            var t=new Town();
            t.Trees.Clear();
            t.Finds.Clear();
            Array.Fill(t.Discovered,-1);
            var hut=new Site { Kind=Kind.Forager,X=-6,Z=-5,Facing=facing,Complete=true,MayorField=true };
            t.Sites.Add(hut);
            Until(t,()=>hut.Patches.Count==9 && !hut.Patches.Exists(p=>p.Pending));
            Check(t.ValidForaging(),"Recover the automatic garden");
            foreach(var p in hut.Patches)
            {
                int dx=p.X-hut.X,dz=p.Z-hut.Z;
                Check(Math.Max(Math.Abs(dx),Math.Abs(dz))>=3,"Keep the verge clear");
                Check(dx*(hut.GateX-hut.X)+dz*(hut.GateZ-hut.Z)<=1 || dx!=0 && dz!=0,"Open gate approach");
                Check(hut.Patches.FindAll(q=>Math.Abs(q.X-p.X)<=1 && Math.Abs(q.Z-p.Z)<=1).Count==3,
                    "Three loose groups with grass between them");
            }
        }

        // Only a single square is available. Leave it to hand painting.
        var tight=new Town();
        tight.Trees.Clear();
        tight.Finds.Clear();
        Array.Fill(tight.Discovered,-1);
        var stand=new Site { Kind=Kind.Forager,X=-6,Z=-5,Complete=true };
        tight.Sites.Add(stand);
        for(int x=-10;x<=-2;x++)
        for(int z=-9;z<=-1;z++)
            if((x!=-9 || z!=-5) && tight.GardenGround(x,z))
                tight.Plots.Add(new Plot {GX=Town.Fine(x),GZ=Town.Fine(z),Kind=PlotKind.Flowers});
        Until(tight,()=>tight.HutWorker(stand)?.Status=="Need clear ground");
        Check(stand.Patches.Count==0 && tight.MarkBushes(1,new CropSquare(-9,-5)),
            "No isolated automatic planting and hand painting remains exact");
        Until(tight,()=>!stand.Patches[0].Pending);
        Check(stand.Patches[0].X==-9 && stand.Patches[0].Z==-5,"Manual pick survives planting");
    }

    public static void Run()
    {
        Clusters();
        PaintedBushes();
        FarmCrew();
        FishingHandoff();
        Handoff();
        var garden=Town.NewValley(3,Valley.Meadow,Difficulty.Easy);
        garden.SetPlanning(false);
        garden.CarryOn();
        UntilGarden(garden,()=>garden.Workers.Exists(w=>w.Task==Work.Garden));
        var helper=garden.Workers.Find(w=>w.Task==Work.Garden);
        Check(helper!=garden.Workers[garden.Controlled],"Another villager plants");
        garden.Hold();
        garden.Tick(4);
        Check(garden.Plots.Count==0,"Hold cancels delegated planting");
        garden.CarryOn();
        UntilGarden(garden,()=>garden.DeliveredGrain);
        Check(garden.Available(Good.Grain)==1 && garden.GardenSeeds>0,"Shared seed and harvest custody");

        var field=new Town();
        field.Sites.Add(new Site {Kind=Kind.Farm,X=5,Complete=true,Field=FieldOrderChecks.Prepared(3,3),Beds=new int[2]});
        field.Tick(.05f);
        var first=field.Workers.Find(w=>w.Task==Work.Sow);
        Check(first!=null,"First sower");
        UntilGarden(field,()=>field.Workers.Exists(w=>w!=first && w.Task==Work.Sow));
        UntilGarden(field,()=>field.Workers.Exists(w=>w.Task==Work.TendField));
        UntilGarden(field,()=>field.Workers.Exists(w=>w.Task==Work.Harvest));
        UntilGarden(field,()=>field.Available(Good.Grain)>=2);
        Check(field.GrainSeeds+Array.FindAll(field.Sites[1].Beds,n=>n>0).Length+
            field.Workers.FindAll(w=>w.CarriesSeed).Count==4,"Two beds preserve grain seed");

        foreach(bool staffed in new[]{false,true})
        {
            var village=new Town();
            var stand=new Site { Kind=Kind.Forager,X=5,Complete=true };
            village.Sites.Add(stand);
            if(staffed)
            {
                village.Sites.Add(new Site { Kind=Kind.HaulingPost,X=-5,Complete=true });
                Check(village.AssignHauler(1,1),"Appoint basket carrier");
            }
            village.Tick(.05f);
            var picker=village.HutWorker(stand);
            Until(village,()=>picker.Basket);
            Check(village.Berries==0 && stand.Baskets==0,"Fruit on the way to hut");
            if(staffed)
            {
                village.Day=3;
                village.DayTick=Town.NightTick;
                village.Tick(10);
                Check(!picker.Basket && stand.Baskets==1 && village.Berries==0,"Night delivery waits at hut");
                village.DayTick=Town.DaySeconds*20-1;
            }
            Until(village,()=>village.Workers.Exists(w=>w.Task==Work.Recover));
            var porter=village.Workers.Find(w=>w.Task==Work.Recover);
            Check(porter!=picker && (!staffed || (porter==village.Workers[1] && village.TripCarrier(1)==porter && village.ValidHauling())) && porter.PickupX==5 &&
                porter.PickupZ==1 && village.WaitingBaskets(stand)==1 && !picker.Basket && village.Berries==0,"Hut pickup and Post priority");
            village.Suspend(1);
            Until(village,()=>village.Berries>0);
            village.Tick(10);
            Check(village.Berries==1 && village.WaitingBaskets(stand)==0,"Single hall credit");
        }

        var pair=new Town();
        pair.Sites.Add(new Site {Kind=Kind.Forager,X=5,Complete=true});
        pair.Sites.Add(new Site {Kind=Kind.Forager,X=-5,Complete=true});
        pair.Tick(.05f);
        Check(pair.Workers.FindAll(w=>w.Task==Work.Forage).Count==2 && pair.ValidForaging(),"One worker per hut");
        pair.Sites[2].HutFace=pair.Sites[1].HutFace;
        Check(!pair.ValidForaging(),"Reject duplicate assignment");

        var t=new Town();
        Check(t.Place(Kind.Forager,5,0) && !t.AssignHut(1,1),"Build before assigning");
        Until(t,()=>t.Sites[1].Complete);
        t.DayTick=0; // Give the foraging cycle a full day before supper.
        var hut=t.Sites[1];
        Until(t,()=>t.HutWorker(hut)!=null);
        var original=t.HutWorker(hut);
        int chosen=original==t.Workers[1] ? 2 : 1;
        Check(t.AssignHut(1,chosen) && original.Task!=Work.Forage,"Automatic worker can be changed");
        Check(t.Workers.FindAll(w=>w.Task==Work.Forage).Count<=1,"Only one forager per hut");
        Until(t,()=>hut.Patches.Count==3);
        Check(t.HutWorker(hut)==t.Workers[chosen] && t.Berries==0,"Named worker and growing time");
        foreach(var p in hut.Patches)
        {
            int dx=p.X-hut.X,dz=p.Z-hut.Z;
            Check(dx*dx+dz*dz<=16 && t.GardenGround(p.X,p.Z) && t.Known(p.X,p.Z),"Local open patches");
        }
        Until(t,()=>t.Workers[chosen].Basket);
        Check(t.Berries==0 && t.ValidForaging(),"No food until delivery");
        var options=new JsonSerializerOptions { IncludeFields=true,IgnoreReadOnlyProperties=true };
        t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
        hut=t.Sites[1];
        Check(t.HutWorker(hut)==t.Workers[chosen] && t.ValidForaging(),"Restore basket and job");
        t.Suspend(1);
        Until(t,()=>t.Berries==1);
        t.Tick(12);
        Check(t.Berries==1,"Suspension stops picking");
        t.Suspend(1);
        Until(t,()=>t.Workers.Exists(w=>w.Basket));
        Check(t.Demolish(1),"Remove hut");
        t.Tick(12);
        Check(t.Berries==2 && t.ValidForaging(),"One last delivery");
        t.PackedSupper=false;
        t.DayTick=Town.SupperTick-1;
        t.Tick(.05f);
        Check(t.LastSupper==2 && t.Berries==0,"Each basket feeds one neighbour");
        Console.WriteLine("Passed named fishing and foraging, local growth, recovery, interruption and supper.");
    }
}
