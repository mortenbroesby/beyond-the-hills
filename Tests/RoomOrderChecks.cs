using System;
using System.Linq;
using Hills;

static class RoomOrderChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Room orders: "+detail);
    }

    public static void Run()
    {
        var t=new Town();
        var loft=new Site { Kind=Kind.LoftHouse,Complete=true,X=-5,Z=0 };
        loft.Furnish();
        t.RegisterSite(loft);
        var room=new RoomVisit(loft);
        int beds=t.Beds;
        Check(room.ChangeLevel(2) && !t.OrderPiece(room,room.Door,Furnishing.Store),"keep door clear");
        Check(!t.OrderPiece(room,4,Furnishing.Bed),"respect existing bed limit");
        room.Remove(1);
        Check(t.OrderPiece(room,1,Furnishing.Bed) && !t.OrderPiece(room,1,Furnishing.Store),"one order per site");
        int stock=t.Available(Good.Plank);
        t.Tick(25);
        Check(room.ItemAt(1)==Furnishing.Bed && t.Beds==beds && stock==t.Available(Good.Plank),"replace upstairs bed for free");
        t.SetStock(Good.Plank,0);
        room=new RoomVisit(loft);
        Check(room.ChangeLevel(2),"top floor");
        int cell=Enumerable.Range(0,room.Cells).First(i=>room.Place(i,Furnishing.Store,true));
        Check(!t.OrderPiece(room,cell,Furnishing.Store),"no spare plank");
        t.SetStock(Good.Plank,10);
        Check(t.OrderPiece(room,cell,Furnishing.Store) && !room.Place(cell,Furnishing.Chest),"protect plan");
        t.Tick(.1f);
        Check(t.RoomBuilder(loft)?.Cargo==Good.Plank && room.ItemAt(cell)==Furnishing.None && t.ValidRoomOrders(),"real trip");
        var restored=BreadRouteChecks.Copy(t);
        Check(restored.ValidRoomOrders(),"delivery restore");
        restored.Tick(30);
        var built=restored.Sites[1];
        Check(built.Floor[2*room.Cells+cell]==Furnishing.Store && built.RoomOrder==Furnishing.None &&
            restored.Available(Good.Plank)==9 && built.Chests.Count(c=>c.Built)==1 && RoomVisit.Valid(built),"build once on selected floor");
        Check(t.CancelPiece(loft) && !t.CancelPiece(loft),"cancel once");
        t.Tick(30);
        Check(t.Available(Good.Plank)==10 && room.ItemAt(cell)==Furnishing.None && t.ValidRoomOrders(),"load returns");
        Check(t.OrderPiece(room,cell,Furnishing.Store),"reorder");
        t.Tick(.1f);
        Check(t.Demolish(1),"remove site");
        t.Tick(30);
        Check(t.Available(Good.Plank)==10 && t.ValidRoomOrders(),"demolition returns load");
        var shop=new Site { Kind=Kind.Warehouse,Complete=true,X=-5,Z=0 };
        t=new Town();
        shop.Furnish();
        t.RegisterSite(shop);
        room=new RoomVisit(shop);
        cell=Enumerable.Range(0,room.Cells).First(i=>room.Place(i,Furnishing.Store,true));
        foreach(var w in t.Workers) w.Task=Work.Standby;
        stock=t.Available(Good.Plank);
        Check(t.OrderPiece(room,cell,Furnishing.Store),"queue with no free hands");
        t.Tick(.1f);
        Check(t.RoomBuilder(shop)==null && t.Available(Good.Plank)==stock && room.Planned(cell),"wait before paying");
        shop.RoomCell=room.Door;
        Check(!t.ValidRoomOrders(),"reject bad save location");
        shop.RoomCell=cell;
        t.Workers[0].Task=Work.Idle;
        t.Tick(.1f);
        Check(t.RoomBuilder(shop)!=null,"resume on free hand");
        t.Suspend(1);
        t.Tick(25);
        Check(t.RoomBuilder(shop)==null && t.ValidRoomOrders() && room.Planned(cell) &&
            t.Available(Good.Plank)==stock,"pause and refund");
        t.Suspend(1);
        t.Tick(25);
        Check(shop.RoomOrder==Furnishing.None && room.ItemAt(cell)==Furnishing.Store &&
            t.Available(Good.Plank)==stock-1,"resume once");
        Console.WriteLine("Passed village furniture placement, bed limits, delivery, recovery and refunds.");
    }
}
