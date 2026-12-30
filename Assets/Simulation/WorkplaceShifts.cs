using System;

namespace Hills
{
    public enum WorkshopStop { None, Blocked, Suspended }

    // One elapsed tick at a workplace, not hours of labour. A carrier can occupy both ends.
    public enum SiteActivity
    {
        Flour, Labour, Delivery, Baking, Collection, Full, Paused, Target, Stocked, Route,
        Pickup, Grain, Seeds, Milling, Fieldwork, Growing, Resting,
        Logs, Trees, Rack, Cutting, Planting, Sawing, Quarrying, Order, Charcoal, Ore, Burning, Smelting
    }

    [Serializable]
    public sealed class WorkplaceShift
    {
        public const int FoodSlots=(int)SiteActivity.Resting+1;
        public const int Slots=(int)SiteActivity.Smelting+1;
        public int[] Time=new int[Slots];
        public SiteActivity Last;
        // Feeder outages and manual stops share the Paused time total.
        public bool WaitingForPower;
        public int Made;
        public int Observed
        {
            get { int total=0; foreach(int ticks in Time) total+=ticks; return total; }
        }
        public int Working => Ticks(SiteActivity.Fieldwork)+Ticks(SiteActivity.Milling)+Ticks(SiteActivity.Baking)
            +Ticks(SiteActivity.Cutting)+Ticks(SiteActivity.Planting)+Ticks(SiteActivity.Sawing)
            +Ticks(SiteActivity.Quarrying)+Ticks(SiteActivity.Burning)+Ticks(SiteActivity.Smelting);
        public int Missing => Ticks(SiteActivity.Seeds)+Ticks(SiteActivity.Grain)+Ticks(SiteActivity.Flour)
            +Ticks(SiteActivity.Logs)+Ticks(SiteActivity.Trees)+Ticks(SiteActivity.Charcoal)+Ticks(SiteActivity.Ore);
        public int Ticks(SiteActivity state) => Time[(int)state];

        public bool Valid()
        {
            if(Made<0 || Made>Town.DaySeconds*20 || Time?.Length!=Slots || (uint)Last>=Slots) return false;
            int left=Town.DaySeconds*20;
            foreach(int n in Time)
            {
                if(n<0 || n>left) return false;
                left-=n;
            }
            return left==Town.DaySeconds*20 || Ticks(Last)>0;
        }
    }

    public partial class Site
    {
        public WorkplaceShift Shift=new WorkplaceShift(), PreviousShift=new WorkplaceShift(), EarlierShift=new WorkplaceShift();
        [NonSerialized] internal SiteActivity? Observation;
    }

    public partial class Town
    {
        // The last observation describes one oven, not every bakery in the village.
        public Site StalledBakery()
        {
            Site paused=null;
            foreach(var s in Sites)
            {
                if(s.Kind!=Kind.Bakery || !s.Complete || s.Shift.Observed==0) continue;
                if(s.Suspended)
                {
                    if(s.Shift.Last==SiteActivity.Paused) paused??=s;
                    continue;
                }
                if(s.Shift.Last is SiteActivity.Flour or SiteActivity.Labour or SiteActivity.Target) return s;
            }
            return paused;
        }

        public readonly struct CraftRecord
        {
            public readonly int Sites,Observed,Cutting,Made,OtherTicks;
            public readonly SiteActivity Other;

            internal CraftRecord(Town town,RegionalCraft craft,bool yesterday)
            {
                if(craft is not (RegionalCraft.Millwrights or RegionalCraft.Stonecutters))
                    throw new ArgumentOutOfRangeException(nameof(craft));
                this=default;
                bool mill=craft==RegionalCraft.Millwrights;
                var kind=mill ? Kind.Sawmill : Kind.Quarry;
                var cutting=mill ? SiteActivity.Sawing : SiteActivity.Quarrying;
                Span<int> totals=stackalloc int[WorkplaceShift.Slots];
                totals.Clear();
                foreach(var site in town.Sites)
                {
                    if(site.Kind!=kind || !site.Complete) continue;
                    var shift=yesterday ? site.PreviousShift : site.Shift;
                    if(shift.Observed==0) continue;
                    Sites++;
                    Made+=yesterday ? shift.Made : site.MadeToday;
                    for(int i=0;i<totals.Length;i++) totals[i]+=shift.Time[i];
                }
                Cutting=totals[(int)cutting];
                for(int i=0;i<totals.Length;i++)
                {
                    Observed+=totals[i];
                    if(i==(int)cutting || totals[i]<=OtherTicks) continue;
                    OtherTicks=totals[i];
                    Other=(SiteActivity)i;
                }
            }
        }

        public CraftRecord CraftShift(RegionalCraft craft,bool yesterday) => new CraftRecord(this,craft,yesterday);

        static bool Tracked(Site site) => site.HasOrders || site.Complete && Furnace(site.Kind);

        // A suspension is immediate, even while the clock is paused.
        // Shift.Last defaults to Flour before dispatch and on the new day.
        public static WorkshopStop StopAt(Site site)
        {
            if(site.Complete && site.Kind is Kind.Hall or Kind.Warehouse)
            {
                // Local receiving space, independent of the goods sampled outside.
                foreach(var chest in site.Chests)
                {
                    if(site.Floor[chest.Cell]!=Furnishing.Store) continue;
                    foreach(var slot in chest.Slots)
                        if(slot.Empty || slot.Count<slot.Limit) return WorkshopStop.None;
                }
                return WorkshopStop.Blocked;
            }
            if(!Tracked(site)) return WorkshopStop.None;
            if(site.Suspended) return WorkshopStop.Suspended;
            var last=site.Shift.Last;
            if(site.Shift.Ticks(last)==0) return WorkshopStop.None;
            // A hand delivery can resolve the recorded shortage between dispatch ticks.
            if(site.Kind==Kind.Sawmill && last==SiteActivity.Logs && site.Logs>0) return WorkshopStop.None;
            bool blocked=last switch {
                SiteActivity.Full or SiteActivity.Rack or SiteActivity.Route or SiteActivity.Logs or
                SiteActivity.Trees or SiteActivity.Grain or SiteActivity.Flour or SiteActivity.Seeds or
                SiteActivity.Ore or SiteActivity.Charcoal => true,
                SiteActivity.Paused => site.Feeder && site.Shift.WaitingForPower,
                _ => false
            };
            return blocked ? WorkshopStop.Blocked : WorkshopStop.None;
        }

        static SiteActivity AtWork(Site site,Worker w)
        {
            if(w.Task==Work.Processing) return site.Kind switch {
                Kind.Bakery=>SiteActivity.Baking, Kind.Quarry=>SiteActivity.Quarrying,
                Kind.Sawmill=>SiteActivity.Sawing, _=>SiteActivity.Milling };
            if(w.Task==Work.Fire)
                return w.X!=site.GateX || w.Z!=site.GateZ || w.Steps!=0 ? SiteActivity.Delivery :
                    site.Kind==Kind.Kiln ? SiteActivity.Burning : site.ForgeOutput ? SiteActivity.Collection :
                    w.Metal==MetalLoad.Charge ? SiteActivity.Smelting : SiteActivity.Delivery;
            if(w.Task is Work.Chop or Work.Replant)
                return w.X!=w.PickupX || w.Z!=w.PickupZ || w.Steps!=0 ? SiteActivity.Collection :
                    w.Task==Work.Chop ? SiteActivity.Cutting : SiteActivity.Planting;
            if(w.Task is Work.FetchLog or Work.HaulLog || site.Kind==Kind.Woodcutter && w.Task==Work.Out)
                return SiteActivity.Delivery;
            if(w.Task is Work.FetchFood or Work.DeliverFood or Work.CarrySheaf || w.Cargo!=Good.None)
                return SiteActivity.Delivery;
            if(w.Task is Work.Till or Work.Sow or Work.Harvest or Work.TendField)
            {
                var (x,z)=site.BedAt(w.Field);
                if(w.X==x && w.Z==z && w.Steps==0) return SiteActivity.Fieldwork;
            }
            return SiteActivity.Collection;
        }

        // Named appointments can run before general dispatch. Commit only the final observation.
        void RecordShifts()
        {
            foreach(var s in Sites)
            {
                if(!Tracked(s)) continue;
                if(!s.Observation.HasValue) throw new InvalidOperationException($"Missing {s.Kind} dispatch observation");
                var state=s.Observation.Value;
                s.Shift.Last=state;
                s.Shift.WaitingForPower=state==SiteActivity.Paused && s.Feeder && !s.Suspended;
                s.Shift.Time[(int)state]++;
                if(s.Kind==Kind.Bakery) Today.Time[(int)state]++;
                s.Observation=null;
            }
        }
    }
}
