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

    public static void Run()
    {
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
        first.Task=Work.Idle;
        first.SiteIndex=-1;
        field.Tick(.05f);
        Check(field.Workers.Exists(w=>w!=first && w.Task==Work.Sow),"Rotate when the previous sower is free too");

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
