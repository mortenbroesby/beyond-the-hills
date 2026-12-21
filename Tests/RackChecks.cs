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
        Check(hero.Add(Good.Bread,3) && !t.UseRack(bakery,Good.Bread,true),"locked recipe");
        t.Recipe=t.BakeBiscuits=true;
        Check(t.UseRack(bakery,Good.Bread,true) && t.UseRack(bakery,Good.Bread,true) &&
            !t.UseRack(bakery,Good.Bread,true),"two ingredients");
        bakery.House.Ready=Good.Bread;
        bakery.House.ReadyCount=2;
        porter.Task=Work.FetchFood;
        porter.PickupX=bakery.House.X;
        porter.PickupZ=bakery.House.Z;
        Check(t.UseRack(bakery,Good.Bread,false) && !t.UseRack(bakery,Good.Bread,false) &&
            bakery.House.ReadyCount==1,"leave one loaf for pickup");
        porter.Task=Work.Idle;
        var shed=Visit(Kind.Woodcutter);
        Check(hero.Add(Good.Log,1,true) && t.UseRack(shed,Good.Log,true),"stack");
        porter.Task=Work.FetchHall;
        porter.PickupX=shed.House.X;
        porter.PickupZ=shed.House.Z;
        Check(!t.UseRack(shed,Good.Log,false),"reserved log");
        porter.Task=Work.Idle;
        Check(t.UseRack(shed,Good.Log,false),"free log");
        var saw=Visit(Kind.Sawmill);
        Check(!t.UseRack(shed,Good.Log,true) && t.UseRack(saw,Good.Log,true),"wrong site");
        saw.House.Ready=Good.Plank;
        saw.House.ReadyCount=1;
        porter.Task=Work.Out;
        porter.SiteIndex=t.Sites.IndexOf(saw.House);
        Check(!t.UseRack(saw,Good.Plank,false),"worker collecting boards");
        porter.Task=Work.Idle;
        saw.House.Suspended=true;
        Check(!t.UseRack(saw,Good.Plank,false),"suspended");
        saw.House.Suspended=false;
        while(hero.Add(Good.Plank)) {}
        Check(!t.UseRack(saw,Good.Plank,false) && saw.House.ReadyCount==1,"full pack");
        Console.WriteLine("Passed rack proximity, recipe, reservations, seed custody, pack capacity and recovery.");
    }
}
