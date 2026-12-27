using System;

namespace Hills
{
    public partial class Town
    {
        public Good RackInput(Site s) => s.Kind switch
        {
            Kind.Woodcutter => Good.Log,
            Kind.Windmill => Good.Grain,
            Kind.Bakery => Recipe && BakeBiscuits && s.Stores[(int)Good.Flour]==0 ? Good.Bread : Good.Flour,
            _ => Good.None
        };

        public Good RackOutput(Site s) => s.Kind==Kind.Woodcutter ? Good.Log : s.Ready;

        // Also checked at commit time. A porter can claim a unit while the panel is open.
        public string RackBlock(RoomVisit room,Good good,bool give)
        {
            if(room==null || !room.AtRack || !GuidingHero || !AtDoor(room.House)) return "Walk to the rack";
            var s=room.House;
            if(s.Suspended) return "Workplace suspended";
            if(good==Good.None || good!=(give ? RackInput(s) : RackOutput(s))) return "Stock changed";
            var hero=Workers[Controlled];
            int index=Sites.IndexOf(s);
            if(give)
            {
                if(hero.Count(good)==0) return $"No {good} in pack";
                if(good==Good.Log) return CanDeliverLog(s) ? null : "Full or booked";
                if(FoodDelivery.Reserved(Workers,index)) return "Busy or delivery due";
                if(s.Ready!=Good.None) return "Collect finished goods first";
                if(good==Good.Bread)
                    return s.Stores[(int)good]<ProductionCatalog.Batch(Good.Biscuit).Amount ? null : "Enough bread";
                return FoodDelivery.Accepts(s,good) ? null : "Input occupied";
            }
            if(hero.Room(good)==0) return "Pack full";
            if(s.Kind==Kind.Woodcutter)
                return s.Logs==0 ? "Rack empty" : FreeLogs(s)<=0 ? "Reserved" : null;
            return PickupBlock(s,index);
        }

        public string PlankPickupBlock(Site s)
        {
            if(!GuidingHero || !AtGate(s) || s.Kind!=Kind.Sawmill) return "Approach sawmill";
            if(s.Suspended) return "Suspended";
            if(s.Ready!=Good.Plank || s.ReadyCount==0) return "No planks ready";
            if(Workers[Controlled].Room(Good.Plank)==0) return "Pack full";
            return PickupBlock(s,Sites.IndexOf(s));
        }

        public bool TakePlank(Site s) => PlankPickupBlock(s)==null && CollectOutput(s,Good.Plank);

        string PickupBlock(Site s,int index)
        {
            int free=s.ReadyCount;
            foreach(var w in Workers)
            {
                if(Fetching(w,s)) free--;
                // A mill collector expects Ready on arrival. Never convert that trip
                // into a new production batch by taking its final board.
                if(s.Kind==Kind.Sawmill && w.SiteIndex==index && w.Task==Work.Out) free--;
            }
            return free>0 ? null : "Reserved for pickup";
        }

        public bool UseRack(RoomVisit room,Good good,bool give)
        {
            if(RackBlock(room,good,give)!=null) return false;
            var s=room.House;
            if(good==Good.Log) return give ? DeliverLog(s) : TakeLog(s);
            var hero=Workers[Controlled];
            if(give)
            {
                int slot=Array.FindIndex(hero.Slots,item=>item.Good==good && item.Count>0);
                GrainSeeds+=hero.Slots[slot].Remove(1).Fresh;
                s.Stores[(int)good]++;
                Today.Transfer(good,1);
                return true;
            }
            return CollectOutput(s,good);
        }

        bool CollectOutput(Site s,Good good)
        {
            if(!Workers[Controlled].Add(good,fresh:good==Good.Grain)) return false;
            if(s.ReadyCount==2) s.RichPairReady=false;
            if(--s.ReadyCount==0) s.Ready=Good.None;
            Today.Transfer(good,-1);
            return true;
        }
    }
}
