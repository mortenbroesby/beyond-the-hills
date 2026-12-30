using Hills;
using System;
using System.Text.Json;

static class RackChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Room supplies: "+detail);
    }

    public static void Run()
    {
        var t=Town.NewValley(17,Valley.Meadow,Difficulty.Easy);
        var hero=t.Workers[t.Controlled];
        var porter=t.Workers[0];
        RoomVisit Visit(Kind kind)
        {
            var s=new Site { Kind=kind,Complete=true,X=-5,Z=t.Sites.Count*4 };
            t.Sites.Add(s);
            hero.X=s.GateX;
            hero.Z=s.GateZ;
            var room=new RoomVisit(s);
            int goal=room.RackApproach();
            Check(goal>=0 && !room.AtRack,"approach from door");
            while(room.Feet!=goal) Check(room.Step(room.NextStep(goal)),"walk");
            Check(room.AtRack,"adjacent");
            return room;
        }
        var farm=Visit(Kind.Farm);
        farm.House.Ready=Good.Grain;
        farm.House.ReadyCount=1;
        porter.Task=Work.FetchFood;
        porter.PickupX=farm.House.X;
        porter.PickupZ=farm.House.Z;
        Check(!t.UseRack(farm,Good.Grain,false),"reserved sheaf");
        porter.Task=Work.Idle;
        Check(!t.UseRack(new RoomVisit(farm.House),Good.Grain,false),"too far inside");
        Check(t.UseRack(farm,Good.Grain,false) && hero.FreshGrain==1 && farm.House.Ready==Good.None,"fresh pickup");
        var sealedFloor=new Site { Kind=Kind.Farm,Complete=true };
        int width=sealedFloor.RoomWidth;
        var blocked=new RoomVisit(sealedFloor);
        for(int row=0;row<4;row++)
            foreach(int offset in row==0 || row==3 ? new[]{-2,0} : new[]{-3,2})
                Check(blocked.Place(row*width+width/2+offset,Furnishing.Chest),"place blocking chest");
        Check(RoomVisit.Valid(sealedFloor) && blocked.RackApproach()<0,"no teleport into a blocked rack");
        var mill=Visit(Kind.Windmill);
        porter.Task=Work.DeliverFood;
        porter.SiteIndex=t.Sites.IndexOf(mill.House);
        int seeds=t.GrainSeeds;
        Check(!t.UseRack(mill,Good.Grain,true) && hero.FreshGrain==1,"incoming delivery");
        porter.Task=Work.Idle;
        Check(t.UseRack(mill,Good.Grain,true) && !t.UseRack(mill,Good.Grain,true) &&
            t.GrainSeeds==seeds+1 && hero.FreshGrain==0,"seed exactly once");
        var options=new JsonSerializerOptions { IncludeFields=true,IgnoreReadOnlyProperties=true };
        var restored=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
        Check(restored.Sites[^1].Stores[(int)Good.Grain]==1 && restored.GrainSeeds==seeds+1 &&
            restored.Workers[restored.Controlled].FreshGrain==0,"restore");
        var bakery=Visit(Kind.Bakery);
        Check(hero.Add(Good.Bread,3) && !t.UseRack(bakery,Good.Bread,true),"bread is output only");
        bakery.House.Ready=Good.Bread;
        bakery.House.ReadyCount=2;
        porter.Task=Work.FetchFood;
        porter.PickupX=bakery.House.X;
        porter.PickupZ=bakery.House.Z;
        Check(t.UseRack(bakery,Good.Bread,false) && !t.UseRack(bakery,Good.Bread,false) &&
            bakery.House.ReadyCount==1,"leave one loaf for pickup");
        porter.Task=Work.Idle;
        foreach(var kind in new[]{Kind.Woodcutter,Kind.Fishery,Kind.Forester,Kind.Quarry,Kind.HaulingPost})
        {
            var yard=new Site { Kind=kind,Complete=true,X=5,Z=-4 };
            t.Sites.Add(yard);
            hero.X=yard.GateX;
            hero.Z=yard.GateZ;
            Check(t.AtGate(yard) && !t.AtDoor(yard) && t.NearbyBuilding()!=yard,"outdoor "+kind);
            t.Sites.Remove(yard);
        }
        var shed=new Site { Kind=Kind.Woodcutter,Complete=true,X=-5,Z=4 };
        t.Sites.Add(shed);
        hero.X=shed.GateX;
        hero.Z=shed.GateZ;
        Check(hero.Add(Good.Log,1,true) && t.DeliverLog(shed),"stack");
        porter.Task=Work.FetchHall;
        porter.PickupX=shed.X;
        porter.PickupZ=shed.Z;
        Check(t.LogPickupBlock(shed)=="Reserved" && !t.TakeLog(shed),"reserved log");
        porter.Task=Work.Idle;
        Check(t.TakeLog(shed),"free log");
        var saw=new Site { Kind=Kind.Sawmill,Complete=true,X=5,Z=-4 };
        saw.Furnish();
        t.Sites.Add(saw);
        saw.Shift.Last=SiteActivity.Logs;
        saw.Shift.Time[(int)SiteActivity.Logs]=1;
        saw.Status="Needs Log";
        Check(Town.StopAt(saw)==WorkshopStop.Blocked,"missing timber stop");
        Check(!t.AtGate(saw) && !t.DeliverLog(saw) && saw.Status=="Needs Log","distant mill");
        hero.X=saw.GateX;
        hero.Z=saw.GateZ;
        Check(t.AtGate(saw) && !t.AtDoor(saw) && t.NearbyBuilding()!=saw,"outdoor sawmill");
        Check(!t.DeliverLog(shed) && t.DeliverLog(saw),"wrong site");
        Check(saw.Status=="Log received" && saw.Shift.Last==SiteActivity.Logs && saw.Logs==1,"immediate sawmill receipt");
        Check(Town.StopAt(saw)==WorkshopStop.None && saw.Shift.Ticks(SiteActivity.Logs)==1,"clear stop without erasing time");
        saw.Status="Store full";
        saw.Shift.Last=SiteActivity.Full;
        saw.Shift.Time[(int)SiteActivity.Full]=1;
        Check(hero.Add(Good.Log) && t.DeliverLog(saw) && saw.Status=="Store full" &&
            Town.StopAt(saw)==WorkshopStop.Blocked,"keep output blockage");
        saw.Ready=Good.Plank;
        saw.ReadyCount=1;
        porter.Task=Work.Out;
        porter.SiteIndex=t.Sites.IndexOf(saw);
        Check(!t.TakePlank(saw),"worker collecting boards");
        porter.Task=Work.Idle;
        saw.Suspended=true;
        Check(!t.TakePlank(saw),"suspended");
        saw.Suspended=false;
        int planks=hero.Count(Good.Plank);
        Check(t.TakePlank(saw) && !t.TakePlank(saw) && hero.Count(Good.Plank)==planks+1 && saw.Ready==Good.None,"single free board");
        saw.Ready=Good.Plank;
        saw.ReadyCount=1;
        while(hero.Add(Good.Plank)) {}
        Check(!t.TakePlank(saw) && saw.ReadyCount==1,"full pack");
        Console.WriteLine("Passed rack proximity, recipe, reservations, seed custody, pack capacity and recovery.");
    }
}
