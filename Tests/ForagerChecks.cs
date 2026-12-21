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

    static void Handoff()
    {
        var t=new Town();
        t.Sites.Add(new Site {Kind=Kind.Forager,X=5,Complete=true});
        t.Tick(.05f);
        int i=t.Workers.IndexOf(t.Forager(t.Sites[1]));
        int other=i==1 ? 2 : 1;
        Check(t.TakeControl(i) && t.Workers[i].Task==Work.Manual,"Immediate personal control");
        t.Tick(2);
        Check(t.Forager(t.Sites[1])==t.Workers[i] && t.Sites[1].Status=="Under your control" &&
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
        Check(t.ValidForaging() && t.Controlled==i && t.Forager(t.Sites[1])==t.Workers[i],"Restore personal appointment");
        Until(t,()=>t.Berries>0);
        Check(t.Berries==1 && t.WaitingBaskets(t.Sites[1])==0,"One berry credited");
        t.ReleaseControl();
        Until(t,()=>t.Workers[i].Task==Work.Forage);
        t.TakeControl(i);
        Check(t.AssignForager(1,other),"Replace during personal control");
        t.ReleaseControl();
        Until(t,()=>t.Workers[other].Task==Work.Forage);
        Check(t.Forager(t.Sites[1])==t.Workers[other] && !t.IsForager(t.Workers[i]),"Replacement wins");
        t.TakeControl(other);
        t.Suspend(1);
        t.ReleaseControl();
        t.Tick(2);
        Check(t.Forager(t.Sites[1])==null && t.ValidForaging(),"Suspension releases the appointment");
    }

    public static void Run()
    {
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
        field.Sites.Add(new Site {Kind=Kind.Farm,X=5,Complete=true});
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
            if(staffed) village.Sites.Add(new Site { Kind=Kind.HaulingPost,X=-5,Complete=true });
            village.Tick(.05f);
            var picker=village.Forager(stand);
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
            Check(porter!=picker && (!staffed || village.IsHauler(porter)) && porter.PickupX==5 &&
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
        pair.Sites[2].ForagerFace=pair.Sites[1].ForagerFace;
        Check(!pair.ValidForaging(),"Reject duplicate assignment");

        var t=new Town();
        Check(t.Place(Kind.Forager,5,0) && !t.AssignForager(1,1),"Build before assigning");
        Until(t,()=>t.Sites[1].Complete);
        var hut=t.Sites[1];
        Until(t,()=>t.Forager(hut)!=null);
        var original=t.Forager(hut);
        int chosen=original==t.Workers[1] ? 2 : 1;
        Check(t.AssignForager(1,chosen) && original.Task!=Work.Forage,"Automatic worker can be changed");
        Check(t.Workers.FindAll(w=>w.Task==Work.Forage).Count<=1,"Only one forager per hut");
        Until(t,()=>hut.Patches.Count==3);
        Check(t.Forager(hut)==t.Workers[chosen] && t.Berries==0,"Named worker and growing time");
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
        Check(t.Forager(hut)==t.Workers[chosen] && t.ValidForaging(),"Restore basket and job");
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
        Console.WriteLine("Passed named foraging, local growth, recovery, interruption and supper.");
    }
}
