using System;
using Hills;

static class SiteWorkChecks
{
    static void Check(bool ok,string why)
    {
        if(!ok) throw new Exception("Site work: "+why);
    }

    public static void Run()
    {
        var t=new Town();
        var hut=new Site { Kind=Kind.Farm,X=5,Complete=true,HutFace=t.Workers[0].Face };
        t.RegisterSite(hut);
        t.RegisterSite(new Site { Kind=Kind.Quarry,X=-5,Complete=true });
        Check(t.Demolish(2),"queue demolition");
        var room=new RoomVisit(t.Sites[0]);
        int cell=0;
        while(cell<room.Cells && !t.OrderPiece(room,cell,Furnishing.Store)) cell++;
        Check(cell<room.Cells,"order hall chest");
        int stock=t.Available(Good.Plank),hammers=t.FreeHammers;
        foreach(var w in t.Workers) w.Task=Work.Standby;
        t.Tick(.05f);
        Check(t.FreeHammers==hammers && t.Available(Good.Plank)==stock && t.RoomBuilder(room.House)==null,"wait");
        t.Workers[0].Task=t.Workers[1].Task=Work.Idle;
        t.Tick(.05f);
        Check(t.Workers[1].Task==Work.Dismantle && t.Workers[1].BorrowedHammer &&
            t.FreeHammers==hammers-1 && t.Workers[1].HammerPickup==Worker.PickupDuration,"first unappointed worker");
        Check(t.RoomBuilder(room.House)==t.Workers[0] && t.Workers[0].Cargo==Good.Plank &&
            !t.Workers[0].BorrowedHammer && t.Available(Good.Plank)==stock-1,"appointed fallback");
        Recall(false);
        Recall(true);
        Console.WriteLine("Passed competing work, hammer custody, pickup recall and site indices.");
    }

    static void Recall(bool remove)
    {
        var t=new Town();
        var farm=new Site { Kind=Kind.Farm,X=-5,Complete=true };
        var mill=new Site { Kind=Kind.Windmill,X=5,Complete=true };
        t.RegisterSite(farm);
        t.RegisterSite(mill);
        var carrier=t.Workers[0];
        carrier.Task=Work.Out;
        carrier.SiteIndex=1;
        carrier.Cargo=Good.Plank;
        var pickup=t.Workers[1];
        pickup.Task=Work.FetchFood;
        pickup.SiteIndex=2;
        pickup.PickupX=farm.X;
        pickup.PickupZ=farm.Z;
        var other=t.Workers[2];
        other.SiteIndex=2;
        other.Task=Work.Out;
        if(remove) Check(t.Demolish(1),"remove farm");
        else t.Suspend(1);
        Check(carrier.Task==Work.Back && carrier.Cargo==Good.Plank && carrier.SiteIndex==-1 &&
            pickup.Task==Work.Back && pickup.SiteIndex==-1,"release work and retain load");
        Check(other.Task==Work.Out && other.SiteIndex==(remove ? 1 : 2) && t.Sites[other.SiteIndex]==mill,"retain destination");
    }
}
