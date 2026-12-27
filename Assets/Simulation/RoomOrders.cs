using System;

namespace Hills
{
    public partial class Site
    {
        public Furnishing RoomOrder;
        public int RoomCell;
        [NonSerialized] public int RoomRevision;
    }

    public partial class Town
    {
        const int FittingTicks=60;
        static bool FitsRoom(Worker w,Site s) => w.Task==Work.FitRoom && w.PickupX==s.X && w.PickupZ==s.Z;
        public Worker RoomBuilder(Site s)
        {
            foreach(var w in Workers) if(FitsRoom(w,s)) return w;
            return null;
        }

        public bool OrderPiece(RoomVisit room,int cell,Furnishing item)
        {
            if(room==null || room.Merchant || room.Ruin!=null || item is not (Furnishing.Store or Furnishing.Bed)) return false;
            var s=room.House;
            if(!Sites.Contains(s) || !s.Enterable || s.Suspended || s.RoomOrder!=Furnishing.None ||
                item==Furnishing.Store && SparePlanks<1 || !room.Place(cell,item,true)) return false;
            s.RoomOrder=item;
            s.RoomCell=room.StorageCell(cell);
            return true;
        }

        public bool CancelPiece(Site s)
        {
            if(s==null || s.RoomOrder==Furnishing.None || !Sites.Contains(s)) return false;
            RoomBuilder(s)?.GoHome();
            s.RoomOrder=Furnishing.None;
            s.RoomCell=0;
            return true;
        }

        void ScheduleRoomOrders()
        {
            foreach(var s in Sites)
            {
                if(s.RoomOrder==Furnishing.None || s.Suspended || RoomBuilder(s)!=null ||
                    s.RoomOrder==Furnishing.Store && SparePlanks<1 || !GateReachable(s)) continue;
                var w=Workers.Find(person=>person.Task==Work.Idle && !person.Adventurer && !HasHut(person)) ??
                    Workers.Find(person=>person.Task==Work.Idle && !person.Adventurer);
                if(w==null) return;
                if(s.RoomOrder==Furnishing.Store)
                {
                    Take(Good.Plank,1);
                    w.Cargo=Good.Plank;
                }
                w.SiteIndex=-1;
                w.PickupX=s.X;
                w.PickupZ=s.Z;
                w.Task=Work.FitRoom;
                w.Timer=FittingTicks;
                w.Revision=-1;
                w.Status=w.Cargo==Good.Plank ? "Bringing a plank for a chest" : "On the way to fit a bed";
            }
        }

        static bool FitPiece(Site s,Furnishing item,int cell,bool preview)
        {
            var room=new RoomVisit(s);
            return cell>=0 && room.ChangeLevel(cell/room.Cells) && room.Place(cell%room.Cells,item,preview);
        }

        void StepRoomOrder(Worker w)
        {
            var s=Sites.Find(site=>FitsRoom(w,site));
            if(s==null || s.Suspended || !GateReachable(s)) { w.GoHome(); return; }
            if(!Walk(w,s.GateX,s.GateZ)) return;
            w.Status=s.RoomOrder==Furnishing.Store ? "Building a chest" : "Fitting a bed";
            if(--w.Timer>0) return;
            var item=s.RoomOrder;
            int cell=s.RoomCell;
            s.RoomOrder=Furnishing.None;
            s.RoomCell=0;
            if(FitPiece(s,item,cell,false))
            {
                s.RoomRevision++;
                if(item==Furnishing.Store)
                {
                    w.Cargo=Good.None;
                    s.Chests.Find(c=>c.Cell==cell).Built=true;
                    Today.Consume(Good.Plank);
                    Supply.Shelve();
                }
            }
            w.GoHome();
        }

        public bool ValidRoomOrders()
        {
            foreach(var s in Sites)
            {
                if(s.RoomOrder==Furnishing.None) { if(s.RoomCell!=0) return false; continue; }
                if(s.RoomOrder is not (Furnishing.Store or Furnishing.Bed) || !s.Enterable ||
                    !FitPiece(s,s.RoomOrder,s.RoomCell,true)) return false;
            }
            foreach(var w in Workers)
            {
                if(w.Task!=Work.FitRoom) continue;
                var s=Sites.Find(site=>FitsRoom(w,site));
                if(s==null || s.Suspended || s.RoomOrder==Furnishing.None || RoomBuilder(s)!=w ||
                    w.SiteIndex!=-1 || w.Timer<1 || w.Timer>FittingTicks || w.Adventurer ||
                    w.Cargo!=(s.RoomOrder==Furnishing.Store ? Good.Plank : Good.None)) return false;
            }
            return true;
        }
    }
}
