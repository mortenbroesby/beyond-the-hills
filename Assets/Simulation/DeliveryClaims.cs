using System.Collections.Generic;

namespace Hills
{
    // Read live tasks again after every assignment or handoff.
    internal readonly struct DeliveryClaims
    {
        readonly List<Worker> workers;

        internal DeliveryClaims(List<Worker> workers) => this.workers=workers;

        internal bool FoodReceiverBusy(int index)
        {
            foreach(var w in workers)
                if(w.SiteIndex==index && w.Task is Work.Out or Work.Processing or Work.FetchFood or Work.DeliverFood)
                    return true;
            return false;
        }

        internal bool TimberStopBusy(int index)
        {
            foreach(var w in workers)
                if(w.SiteIndex==index && w.Task is Work.FetchLog or Work.HaulLog or Work.Out)
                    return true;
            return false;
        }

        // A pickup can reuse its own reserved slot. A loaded return always
        // consumes room, including both logs when a cart is full.
        internal int Inbound(Good good,Worker pickup=null)
        {
            int units=0;
            foreach(var w in workers)
            {
                if(w.Task==Work.Back && w.Cargo==good) units+=w.LoadCount;
                else if(w==pickup) continue;
                else if(w.Task==Work.FetchFood && w.SiteIndex==0 && w.Product==good) units++;
                else if(good==Good.Plank && w.Task==Work.Out && w.Product==Good.Plank && w.HaulTrip>0) units++;
                else if(good==Good.Log && w.Task==Work.FetchHall) units++;
            }
            return units;
        }

        internal int FreeLogs(Site shed)
        {
            int available=shed.Logs;
            foreach(var w in workers)
                if(w.Task is Work.FetchLog or Work.FetchHall or Work.FetchFuel &&
                    w.PickupX==shed.X && w.PickupZ==shed.Z) available--;
            return available;
        }

        internal BuildingCost Materials(int index)
        {
            int planks=0,stone=0;
            foreach(var w in workers)
            {
                if(w.SiteIndex!=index || w.Task!=Work.Out) continue;
                if(w.Cargo==Good.Plank) planks++;
                if(w.Cargo==Good.Stone) stone++;
            }
            return new BuildingCost(planks,stone);
        }
    }

    public partial class Town
    {
        internal DeliveryClaims Claims => new DeliveryClaims(Workers);

        (Worker carrier,int slot) FreePorter(WorkerScheduler roster,bool excludeHuts)
        {
            foreach(var w in Workers)
            {
                if(w.Task!=Work.Idle) continue;
                int slot=FreeHaulSlot(w,roster);
                if(slot>0 && (!excludeHuts || !HasHut(w))) return (w,slot);
            }
            return default;
        }
    }
}
