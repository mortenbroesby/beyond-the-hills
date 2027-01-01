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
        var villageHall=new Site { Kind=Kind.Hall };
        Check(RoomVisit.Valid(villageHall) && !new RoomVisit(villageHall).ChangeLevel(0),"Unfinished hall stays closed");
        villageHall.Complete=true;
        villageHall.Furnish();
        var inside=new RoomVisit(villageHall);
        Check(inside.Width==17 && inside.Rows==16 && RoomVisit.Valid(villageHall),"Hall floor and storage");
        Check(inside.Step(inside.Door+1) && inside.Feet>=17*15 && inside.Step(inside.Door),"Walk the extra hall row");
        for(int row=12;row<16;row++)
            for(int col=0;col<17;col++)
            {
                int cell=row*inside.Width+col;
                bool rack=col<5 || col>=12;
                Check(inside.HallRack(cell)==rack && inside.Open(cell)!=rack,"Hall stacks and entrance aisle");
            }
        Check(!inside.Place(inside.Width*14+3,Furnishing.Chest),"Keep timber clear");
        Check(!inside.Open(inside.Width*8+16) && inside.Open(inside.Width*8+15),"Hearth edge");
        int far=inside.Width*14+5;
        Check(inside.Place(far,Furnishing.Chest),"Furnish the expanded hall");
        var options=new JsonSerializerOptions { IncludeFields=true,IgnoreReadOnlyProperties=true };
        var recovered=JsonSerializer.Deserialize<Site>(JsonSerializer.Serialize(villageHall,options),options);
        Check(RoomVisit.Valid(recovered) && new RoomVisit(recovered).ItemAt(far)==Furnishing.Chest,"Restore expanded hall furniture");
        for(int facing=0;facing<4;facing++)
        {
            var yard=Town.Yard(0,0,Kind.Hall,facing);
            int x=Town.GateX(0,facing),z=Town.GateZ(0,facing);
            var body=Town.Body(0,0,facing,Kind.Hall);
            Check(yard.Width*yard.Height==30*Town.Subdivisions*Town.Subdivisions &&
                body.Overlaps(Town.StepArea(-4*x,-4*z)) && !body.Overlaps(Town.StepArea(x,z)) &&
                !Town.Yard(0,0).Overlaps(Town.StepArea(-4*x,-4*z)),"Hall reserves four tiles behind the marker with an open front lane");
        }
        foreach(var kind in new[]{Kind.Longhouse,Kind.LoftHouse})
        {
            var t=Town.NewVillage(9,Difficulty.Easy);
            t.TakeCharge();
            t.AcknowledgeMail();
            t.Trees.Clear();
            t.SetStock(Good.Plank,12);
            t.SetStock(Good.Stone,6);
            Check(t.Place(kind,-6,0),"Place "+kind);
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
