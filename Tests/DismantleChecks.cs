using System;
using System.Text.Json;
using Hills;

static class DismantleChecks
{
    static void Check(bool ok,string why)
    {
        if(!ok) throw new Exception(why);
    }

    static void Until(Town t,Func<bool> done)
    {
        for(int i=0;i<800 && !done();i++) t.Tick(.05f);
        Check(done(),"Dismantling stalled");
    }

    public static void Run()
    {
        var t=new Town();
        var hut=new Site{Kind=Kind.Woodcutter,X=-5,Z=0,Complete=true,HutFace=t.Workers[0].Face};
        t.Sites.Add(hut);
        foreach(var w in t.Workers) w.Task=Work.Standby;
        Check(t.Demolish(1) && !t.HasHut(t.Workers[0]),"Release appointment on confirmation");
        t.Tick(9);
        Check(t.DismantlingAt(-5,0) && t.Dismantling[0].Remaining==120 && t.Dismantling[0].Stage==3 &&
            t.TravelTime(0,1,-5,0)<0 && !t.CanPlace(Kind.Cottage,-5,0),"Unstaffed shell remains solid");
        t.Workers[0].Task=Work.Idle;
        t.Tick(.1f);
        Check(t.Workers[0].Task==Work.Dismantle && t.Workers[0].HammerPickup>0 &&
            t.Dismantling[0].Remaining==120 && t.ValidDismantling(),"No work during hammer pickup");
        Until(t,()=>t.Workers[0].X<0);
        Check(t.Dismantling[0].Remaining==120,"No work in transit");
        Until(t,()=>t.Dismantling[0].Stage==2);
        t.TakeControl(0);
        int left=t.Dismantling[0].Remaining;
        t.Tick(2);
        Check(t.Dismantling[0].Remaining==left,"No progress on recall");
        t.Workers[1].Task=Work.Idle;
        Until(t,()=>t.Dismantling[0].Stage==1);
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
        Check(t.ValidDismantling(),"Restore staffed final stage");
        t.Workers[1].Timer++;
        Check(!t.ValidDismantling(),"Reject inconsistent clearance progress");
        t.Workers[1].Timer--;
        Until(t,()=>t.Dismantling.Count==0);
        Check(t.TravelTime(0,1,-5,0)>=0,"Final clearance opens route");
        t=new Town();
        t.Sites.Add(new Site{Kind=Kind.Woodcutter,X=-5,Z=0,Complete=true});
        t.Sites.Add(new Site{Kind=Kind.Sawmill,X=4,Z=0,Complete=true});
        var porter=t.Workers[0];
        porter.Task=Work.FetchLog;
        porter.SiteIndex=2;
        porter.PickupX=-5;
        porter.PickupZ=0;
        Check(t.Demolish(1) && porter.Task==Work.Back && porter.SiteIndex==-1,
            "Recall the sawmill porter heading to a removed log rack");
        t=new Town();
        Check(t.Appoint(1) && t.Place(Kind.Woodcutter,-5,0),"Delegated build");
        t.Cancel(1);
        Check(t.Planning && t.Steward==1 && t.CanPlace(Kind.Woodcutter,-5,0) &&
            t.NextOrder().Project!=Kind.Woodcutter,"Steward respects cancellation while manual build remains available");
        t.Day++;
        Check(t.NextOrder().Project==Kind.Woodcutter,"Cooldown expires after one day");
        Console.WriteLine("Passed staffed dismantling, interruption, footprint, recovery and temporary stewardship veto.");
    }
}
