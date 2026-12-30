using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class LargeRoomChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    public static void Run()
    {
        var villageHall=new Site { Kind=Kind.Hall,Complete=true };
        villageHall.Furnish();
        var inside=new RoomVisit(villageHall);
        Check(inside.Width==13 && inside.Rows==12 && RoomVisit.Valid(villageHall),"Hall floor and storage");
        Check(inside.Step(inside.Door+1) && inside.Feet>=13*11 && inside.Step(inside.Door),"Walk the extra hall row");
        for(int facing=0;facing<4;facing++)
        {
            var yard=Town.Yard(0,0,Kind.Hall,facing);
            int x=Town.GateX(0,facing),z=Town.GateZ(0,facing);
            var body=Town.Body(0,0,facing,Kind.Hall);
            Check(yard.Width*yard.Height==12*Town.Subdivisions*Town.Subdivisions &&
                body.Overlaps(Town.StepArea(-2*x,-2*z)) && !body.Overlaps(Town.StepArea(x,z)) &&
                !Town.Yard(0,0).Overlaps(Town.StepArea(-2*x,-2*z)),"Hall expands behind gate only");
        }
        foreach(var kind in new[]{Kind.Longhouse,Kind.LoftHouse})
        {
            var t=Town.NewVillage(9,Difficulty.Easy);
            t.TakeCharge();
            t.AcknowledgeMail();
            t.Trees.Clear();
            t.SetStock(Good.Plank,12);
            t.SetStock(Good.Stone,6);
            Check(t.Place(kind,-5,0),"Place "+kind);
            t.Tick(100);
            var home=t.Sites[1];
            Check(home.HomeBeds==6 && home.Occupants==2 && home.Status=="Six beds",
                kind+" status must report capacity, saw "+home.Status);
        }

        var hall=new Site { Kind=Kind.Longhouse,Complete=true };
        hall.Furnish();
        var room=new RoomVisit(hall);
        Check(RoomVisit.Valid(hall) && room.Width>13 && room.Count==7 && room.Beds==6,"Longhouse furniture");
        foreach(int mat in new[]{room.Door-6,room.Door,room.Door+6})
            Check(room.IsDoor(mat) && room.Open(mat) && !room.Place(mat,Furnishing.Chest),"Keep veranda entrances clear");

        var loft=new Site { Kind=Kind.LoftHouse };
        Check(RoomVisit.Valid(loft) && !new RoomVisit(loft).ChangeLevel(2),"No upper storeys during construction");
        loft.Complete=true;
        loft.Furnish();
        room=new RoomVisit(loft);
        Check(RoomVisit.Valid(loft) && loft.Levels==3 && !room.ChangeLevel(3),"Three loft floors");
        for(int level=0;level<3;level++)
        {
            Check(room.ChangeLevel(level) && room.Level==level && room.Feet==room.Door &&
                room.Count==3 && room.Beds==2 && !room.Place(room.Width*4,Furnishing.Bed),"Loft landing and bed limit");
            int chest=Enumerable.Range(0,room.Cells).Single(i=>room.ItemAt(i)==Furnishing.Store);
            Check(room.ChestSlots==null && room.Toggle(chest),"Separate chest selection");
            room.SelectChest(chest);
            room.ChestSlots[0]=new PackSlot {Good=Good.Grain,Count=level+1};
            Check(!room.CanEdit(chest) && !room.Shared,"Protect private inventory");
            int extra=room.Width*3+4;
            Check(room.Place(extra,Furnishing.Store) && RoomVisit.Valid(loft),"Add a chest at the same spot on each floor");
        }
        var options=new JsonSerializerOptions { IncludeFields=true,IgnoreReadOnlyProperties=true };
        var saved=JsonSerializer.Deserialize<Site>(JsonSerializer.Serialize(loft,options),options);
        Check(RoomVisit.Valid(saved),"Loft storage restored");
        var restored=new RoomVisit(saved);
        for(int level=2;level>=0;level--)
        {
            Check(restored.ChangeLevel(level),"Return to loft floor");
            restored.SelectChest(Enumerable.Range(0,restored.Cells).Single(i=>restored.ItemAt(i)==Furnishing.Chest));
            Check(restored.ChestSlots[0].Count==level+1,"Distinct restored inventories");
            int extra=restored.Width*3+4;
            Check(restored.ItemAt(extra)==Furnishing.Store,"Keep each floor’s added chest");
            restored.Remove(extra);
            int bed=Enumerable.Range(0,restored.Cells).First(i=>restored.ItemAt(i)==Furnishing.Bed);
            restored.Remove(bed);
            Check(restored.Beds==1 && restored.Place(bed,Furnishing.Bed) && RoomVisit.Valid(saved),"Replace a bed on its own level");
        }
        saved.Floor[2*restored.Cells+restored.Door]=Furnishing.Bed;
        Check(!RoomVisit.Valid(saved),"Reject invalid upper floor");
    }
}
