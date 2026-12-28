using System;
using System.Text.Json;
using Hills;

static class OrientationChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    public static void Run()
    {
        // The proposed door and first existing gate connect before a later gate fails.
        var access=new Town();
        access.Sites.Add(new Site {Kind=Kind.Cottage,X=-5,Z=0,Complete=true});
        access.Sites.Add(new Site {Kind=Kind.Cottage,X=-9,Z=0,Complete=true});
        var last=access.Sites[^1];
        Check(access.CanPlace(Kind.Cottage,5,0,0,out bool blocked) && !blocked,"All gates reachable");
        last.X=-5;
        last.Z=-1;
        Check(!access.CanPlace(Kind.Cottage,5,0,0,out blocked) && blocked,"Last door inside the first wall");
        last.X=-9;
        last.Z=0;
        Check(access.CanPlace(Kind.Cottage,5,0,0,out blocked) && !blocked,"Retry with the door clear");

        var span=new Town();
        Check(span.CanPlace(Kind.Cottage,5,0) && span.BuildBridge(0),"Order bridge on open land");
        for(int facing=0;facing<4;facing++)
            Check(!span.CanPlace(Kind.Cottage,5,0,facing),"Reserved landing");
        Check(span.TakeControl(span.Workers.IndexOf(span.BridgeBuilder)) && span.CanPlace(Kind.Cottage,5,0),"Release cancelled crossing");
        span.Bridges.Add(0);
        Check(!span.CanPlace(Kind.FamilyCottage,4,0) && span.CanPlace(Kind.Cottage,4,0) && span.CanPlace(Kind.Cottage,3,0) &&
            span.NearBridge(12,2) && !span.NearBridge(13,2) && span.NearBridge(5,-2) &&
            span.CanPlace(Kind.Cottage,5,-3),"One open tile on both banks and corners");
        var yard=new Town();
        Check(yard.Place(Kind.Cottage,5,0,1),"Order riverside cottage");
        int stock=yard.Available(Good.Plank);
        Check(!yard.BuildBridge(0) && yard.BridgeBuilder==null && stock==yard.Available(Good.Plank),"No dispatch or charge");
        yard.Bridges.Add(0);
        Check(!yard.ValidBridges(),"Reject conflicting checkpoint");
        yard.Bridges.Clear();
        for(int i=0;i<40 && !yard.Sites[1].Complete;i++) yard.Tick(1);
        Check(yard.Sites[1].Complete && !yard.BuildBridge(0) && yard.Demolish(1) && !yard.BuildBridge(0),"Keep shell clear");
        yard.Tick(25);
        Check(!yard.Dismantling.Exists(s=>s.X==5) && yard.BuildBridge(0),"Reuse cleared bank");

        var offsets=new[]{(0,1),(-1,0),(0,-1),(1,0)};
        for(int turn=0;turn<4;turn++)
        {
            var t=new Town();
            var (dx,dz)=offsets[turn];
            int x=-5+dx,z=dz;
            var village=new Town();
            var longhouse=new Site{Kind=Kind.Longhouse,X=-5,Z=0,Facing=turn,Complete=true};
            village.Sites.Add(longhouse);
            Check(village.TakeControl(0),"Guide a visitor");
            for(int door=-1;door<=1;door++)
            {
                var point=Town.HouseEntrance(longhouse,door);
                Check(point==(x+2*door*dz,z-2*door*dx) &&
                    !Town.Body(-5,0,turn,Kind.Longhouse).Overlaps(Town.StepArea(point.X,point.Z)),
                    "Rotated longhouse frontage");
                village.Workers[0].X=point.X;
                village.Workers[0].Z=point.Z;
                Check(village.AtDoor(longhouse) && village.NearbyBuilding()==longhouse &&
                    village.EntranceIndex(longhouse)==door,"Reach each veranda door");
            }
            Check(!t.CanPlace(Kind.Cottage,-5,0,-1) && !t.CanPlace(Kind.Cottage,-5,0,4),"Invalid facing");
            var farm=new Site{Kind=Kind.Farm,X=-5,Z=0,Facing=turn,Field=new[]{new CropSquare(-4,3),new CropSquare(-3,3)}};
            Check(farm.BedAt(0)==(-4,3) && farm.BedAt(1)==(-3,3),"Turning the barn keeps marked plots fixed");
            t.Workers.Add(new Worker{X=x,Z=z});
            Check(t.CanPlace(Kind.Cottage,-5,0,turn) && !t.CanPlace(Kind.Cottage,-5,0,(turn+2)%4),"Keep visitors outside the walls");
            t.Workers.RemoveAt(t.Workers.Count-1);
            Check(t.BuildRoad(x,z,x+dz,z-dx),"Frontage road");
            Check(!t.CanPlace(Kind.Cottage,-5,0,(turn+2)%4),"Back wall cannot cover road");
            Check(t.Place(Kind.Cottage,-5,0,turn) && t.ValidRoads(),"Open frontage");
            var s=t.Sites[1];
            Check(s.GateX==x && s.GateZ==z && t.TravelTime(0,1,x,z)>=0 && t.TravelTime(0,1,-5-dx,-dz)<0,"Gate and rear wall");
            var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
            t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
            s=t.Sites[1];
            Check(s.Facing==turn && s.GateX==x && s.GateZ==z,"Restore plan");
            Check(t.SetCrew(1,3),"Full crew");
            for(int i=0;i<600 && !t.Workers.Exists(w=>w.BuildTicks>0);i++) t.Tick(.05f);
            Check(t.Workers.Exists(w=>w.BuildTicks>0 && w.X==x && w.Z==z),"Hammer at the gate");
            t.Tick(20);
            Check(s.Complete,"Builders reached gate");
            Check(t.Demolish(1) && t.DismantlingGate(x,z)?.Facing==turn,"Keep shell facing");
            Check(t.Recoveries.Exists(r=>r.X==x && r.Z==z && r.Good==Good.Plank),"Stage salvage at the gate");
            t.Tick(1);
            Check(t.ValidDismantling() && t.Workers.Exists(w=>w.Task==Work.Dismantle && w.PickupX==x && w.PickupZ==z),"Dismantling gate");
            t.Tick(20);
            Check(t.Dismantling.Count==0 && t.TravelTime(0,1,-5,0)>=0,"Reopen yard");
        }
        Console.WriteLine("Passed four rotated frontages, building recovery, construction and demolition.");
    }
}
