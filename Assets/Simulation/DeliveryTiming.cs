using System;

namespace Hills
{
    [Serializable]
    public struct LoadedTrip
    {
        public int From, To, Units, Revision, Ticks;
        public Good Product;
        public bool SameLoad(LoadedTrip other) => From==other.From && To==other.To &&
            Units==other.Units && Product==other.Product;
    }

    [Serializable]
    public struct CrossingTrial
    {
        public LoadedTrip Before;
        public int Row, Forecast, Actual;
        public bool Crossed;
    }

    public partial class Worker
    {
        public LoadedTrip CarryingTrip;
        public long LoadedAt;
    }

    public partial class Site
    {
        public LoadedTrip LastDelivery;
    }

    public partial class Town
    {
        public CrossingTrial Shortcut;
        [NonSerialized] public int ReceiptRevision;

        void BeginDelivery(Worker w,Site from,Site to)
        {
            w.CarryingTrip=default;
            if(from.Number<=0 || to.Number<=0 || w.X!=from.GateX || w.Z!=from.GateZ) return;
            w.LoadedAt=VillageTime;
            w.CarryingTrip=new LoadedTrip { From=from.Number,To=to.Number,Product=w.Cargo,
                Units=w.LoadCount,Revision=MapRevision };
        }

        public Site DeliveryGate(int number)
        {
            foreach(var s in Sites) if(s.Number==number) return s;
            return null;
        }

        // Called only at a successful handoff, before the carrier releases the load.
        void ReceiveDelivery(Worker w,Site destination)
        {
            var trip=w.CarryingTrip;
            w.CarryingTrip=default;
            if(trip.From==0 || trip.To!=destination.Number || trip.Revision!=MapRevision ||
                trip.Product!=w.Cargo || trip.Units!=w.LoadCount || w.X!=destination.GateX ||
                w.Z!=destination.GateZ || DeliveryGate(trip.From) is not Site source) return;
            long elapsed=VillageTime-w.LoadedAt;
            if(elapsed<=0 || elapsed>int.MaxValue) return;
            trip.Ticks=(int)elapsed;
            source.LastDelivery=trip;
            ReceiptRevision++;
            if(Shortcut.Actual!=0 || !Shortcut.Before.SameLoad(trip) ||
                MapRevision!=Shortcut.Before.Revision+1 || !Bridges.Contains(Shortcut.Row)) return;
            Shortcut.Actual=trip.Ticks;
            // A stable map keeps the actual route in Path until the next job.
            int middle=Cell(RiverX(Shortcut.Row),Shortcut.Row);
            for(int i=0;i<w.Cursor;i++)
                if(w.Path[i]==middle) { Shortcut.Crossed=true; break; }
        }

        public CrossingTrial PreviewDelivery(int row)
        {
            if(Bridges.Count==0 || BridgeIssue(row)!=null) return default;
            var routes=navigation ??= new RouteSearch();
            CrossingTrial best=default;
            int saving=0;
            foreach(var source in Sites)
            {
                var trip=source.LastDelivery;
                if(trip.Ticks<=0 || trip.From!=source.Number || trip.Revision!=MapRevision ||
                    DeliveryGate(trip.To) is not Site target) continue;
                int a=Cell(source.GateX,source.GateZ), b=Cell(target.GateX,target.GateZ);
                int before=routes.Find(this,a,b,null,false);
                int after=routes.Find(this,a,b,null,false,bridgeRow:row);
                if(after<=0 || before-after<=saving) continue;
                saving=before-after;
                best=new CrossingTrial { Before=trip,Row=row,Forecast=after };
            }
            return best;
        }
    }
}
