using System;
using Hills;
using System.Text.Json;

static class TimberChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }
    static Town Valley()
    {
        var t=Town.NewValley(7,mode:Difficulty.Easy);
        t.SetPlanning(false);
        t.ReleaseControl();
        t.Trees.Clear();
        t.SetStock(Good.Plank,0);
        t.SetStock(Good.Log,1);
        return t;
    }

    static int Delivery(int x,int z,bool wheel)
    {
        var t=Valley();
        Check(t.CanPlace(Kind.Sawmill,x,z) && (t.MillBank(x,z)!=0)==wheel,"Mill site "+x+","+z);
        t.Sites.Add(new Site{Kind=Kind.Sawmill,Complete=true,X=x,Z=z});
        var fields=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        Town restored=null;
        int work=0;
        for(int tick=1;tick<=900;tick++)
        {
            t.Tick(.05f);
            restored?.Tick(.05f);
            if(work==10 && restored==null)
                restored=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,fields),fields);
            if(t.Workers.Exists(w=>w.Task==Work.Processing && w.SiteIndex==1)) work++;
            if(t.Available(Good.Plank)==0) continue;
            Console.WriteLine($"Mill {x},{z} work {work}, delivery {tick}");
            Check(work==(wheel ? 60 : 80) && t.Today.Goods[(int)Good.Plank].Made==2 && t.Available(Good.Log)==0,"Cut one log");
            Check(JsonSerializer.Serialize(t,fields)==JsonSerializer.Serialize(restored,fields),"Mid-cut replay");
            return tick;
        }
        throw new Exception("No plank delivery");
    }

    internal static void Haulers()
    {
        var t=Valley();
        t.SetStock(Good.Log,4);
        Check(t.SetHaulers(2) && t.AssignHauler(1,0),"Name a porter alongside the automatic one");
        foreach(int x in new[]{-4,4})
            t.Sites.Add(new Site { Kind=Kind.Sawmill,Complete=true,Feeder=true,X=x,Z=-7 });
        var named=t.Workers[0];
        var other=t.HaulerAt(2);
        var former=t.Workers[1];
        former.Task=Work.HaulLog;
        former.HaulTrip=1;
        former.Cargo=Good.Log;
        t.CheckMillDispatch();
        Check(named.Task==Work.Idle && other.HaulTrip==2 && other.Cargo==Good.Log &&
            other.SiteIndex==1 && t.Available(Good.Log)==3,"Only the free slot takes the first load");
        former.HaulTrip=0;
        t.CheckMillDispatch();
        Check(named.HaulTrip==1 && named.SiteIndex==2 && t.Available(Good.Log)==2,"Second mill takes the released slot");

        t=Valley();
        t.Sites.Add(new Site { Kind=Kind.Sawmill,Complete=true,Feeder=true,X=-4,Z=-7 });
        t.HaulerAt(1).Task=Work.Sleeping;
        t.CheckMillDispatch();
        long start=GC.GetAllocatedBytesForCurrentThread();
        for(int i=0;i<100;i++) t.CheckMillDispatch();
        long bytes=GC.GetAllocatedBytesForCurrentThread()-start;
        Check(bytes==0 && t.Available(Good.Log)==1,"Waiting for a porter allocated "+bytes+" bytes");
    }

    public static void Run()
    {
        Haulers();
        Check(Town.Dimensions(Kind.Sawmill)==(5,3),"Full sawmill footprint");
        var valley=Valley();
        for(int facing=0;facing<4;facing++)
        {
            int bank=(facing&1)==0 ? 4 : 5;
            int row=(facing&1)==0 ? -10 : 9;
            Check(valley.CanPlace(Kind.Sawmill,bank,row,facing) &&
                valley.SawTicks(bank,row,facing)==60 && valley.SawTicks(bank-1,row,facing)==80,
                "Wheel follows the rotated bank setback "+facing);
        }
        Check(new Site{Kind=Kind.Sawmill} is {RoomWidth:19,RoomRows:9} &&
            new Site{Kind=Kind.Warehouse} is {RoomWidth:15,RoomRows:13},"Workshop interiors");
        int inland=Delivery(-4,-10,false), water=Delivery(4,-10,true), near=Delivery(-8,0,false);
        Check(water==inland-20 && near<water,"Equal routes favour water but a short trip can win");
        var t=Valley();
        Check(t.LogDistance(5,4,0)==(Kind.Hall,9) && t.LogDistance(5,4,1)==(Kind.Hall,7),"Rotate toward hall");
        t.SetStock(Good.Log,0);
        Check(t.LogDistance(5,4,0).distance<0,"No unreserved logs");
        var rack=new Site{Kind=Kind.Woodcutter,X=-4,Z=4,Complete=true};
        rack.Stores[(int)Good.Log]=1;
        t.Sites.Add(rack);
        var far=new Site{Kind=Kind.Woodcutter,X=-4,Z=-4,Complete=true};
        far.Stores[(int)Good.Log]=1;
        t.Sites.Add(far);
        Check(t.LogDistance(5,4,0)==(Kind.Woodcutter,9),"Nearest rack");
        t.HaulPriority=2;
        Check(t.LogDistance(5,4,0).distance==17,"Priority rack");
        var mill=new Site{Kind=Kind.Sawmill,Complete=true,X=5,Z=4};
        t.Sites.Add(mill);
        t.Tick(.05f);
        Check(t.Workers.Exists(w=>w.Task==Work.FetchLog && w.PickupZ==far.Z),"Dispatch follows preview");
        far.Suspended=true;
        Check(t.LogDistance(5,4,0).distance==9,"Skip closed rack");
        t.Workers[0].Task=Work.FetchLog;
        t.Workers[0].PickupX=rack.X;
        t.Workers[0].PickupZ=rack.Z;
        Check(t.LogDistance(5,4,0).distance<0,"Ignore reserved log");
        t=Valley();
        var tree=new Plot{Kind=PlotKind.Sapling,GX=Town.Fine(-3),GZ=Town.Fine(3)};
        t.Trees.Add(tree);
        Check(t.TreeDistance(-3,0,0)<0,"Immature tree");
        tree.Ripe=true;
        Check(t.TreeDistance(-3,0,0)==2 && t.TreeDistance(-3,0,2)==4,"Door to mature tree");
        t.Workers[0].Task=Work.Chop;
        t.Workers[0].PickupX=-3;
        t.Workers[0].PickupZ=3;
        Check(t.TreeDistance(-3,0,0)<0,"Claimed tree");
        t.Bridges.Clear();
        tree.GX=Town.Fine(12);
        Array.Fill(t.Discovered,-1);
        Check(t.TreeDistance(-3,0,0)<0,"Unbridged river");
        t.Bridges.Add(t.CrossingZ);
        Check(t.TreeDistance(-3,0,0)>0,"Bridge enables visible target");
        Array.Clear(t.Discovered);
        tree.GX=Town.Fine(20);
        Check(t.TreeDistance(-3,0,0)<0,"Unexplored target");
        Console.WriteLine("Passed timber sites, water power, gate distance, priority and reservations.");
    }
}

namespace Hills
{
    public partial class Town
    {
        internal void CheckMillDispatch() => DispatchTimber(Roster(true,fixedCrew:true));
    }
}
