namespace Hills
{
    public enum CrewState { Unavailable, Ready, Away, Suspended }

    public partial class Town
    {
        public int CrewSize => System.Math.Min(Haulers,HaulerLimit);

        public bool SetHaulers(int count)
        {
            if(count<0 || count>HaulerLimit) return false;
            Haulers=count;
            foreach(var w in Workers) if(w.HaulSlot>count) w.HaulSlot=0;
            return true;
        }

        public bool AutomaticHauler(int slot)
        {
            if(slot<1 || slot>CrewSize) return false;
            foreach(var w in Workers) if(w.HaulSlot==slot) w.HaulSlot=0;
            return true;
        }

        public bool AssignHauler(int slot,int i)
        {
            if(!CanStaffHut(i) || !AutomaticHauler(slot)) return false;
            Workers[i].HaulSlot=slot;
            return true;
        }

        public Worker HaulerAt(int slot)
        {
            if(slot<1 || slot>CrewSize) return null;
            var roster=Roster(true);
            foreach(var w in Workers) if(roster.SlotOf(w)==slot) return w;
            return null;
        }

        public Worker TripCarrier(int slot)
        {
            foreach(var w in Workers) if(slot>0 && w.HaulTrip==slot) return w;
            return null;
        }

        int FreeHaulSlot(Worker w,WorkerScheduler roster)
        {
            int slot=roster.SlotOf(w);
            return slot>0 && TripCarrier(slot)==null ? slot : 0;
        }

        public CrewState PostCrew(Site post)
        {
            if(post.Suspended) return CrewState.Suspended;
            if(FreePorter(Roster(true,fixedCrew:true),excludeHuts:false).carrier!=null)
                return CrewState.Ready;
            // A trip can outlive both an appointment and the position itself.
            foreach(var w in Workers) if(w.HaulTrip>0) return CrewState.Away;
            return CrewState.Unavailable;
        }

        public bool ValidHauling()
        {
            if(Haulers<0 || Haulers>Capacity) return false;
            int named=0, trips=0;
            foreach(var w in Workers)
            {
                int slot=w.HaulSlot, trip=w.HaulTrip;
                if(slot<0 || slot>CrewSize || trip<0 || trip>Capacity) return false;
                if((slot>0 || trip>0) && (w.Adventurer || (Controlled>=0 && Workers[Controlled]==w))) return false;
                if(slot>0)
                {
                    if(HasHut(w) || (named & (1<<slot))!=0) return false;
                    named |= 1<<slot;
                }
                bool boards=w.Task==Work.Out && w.SiteIndex>0 && w.SiteIndex<Sites.Count && Sites[w.SiteIndex].Feeder;
                bool timber=boards || w.YardTrip || w.Task==Work.FetchLog || w.Task==Work.FetchHall || w.Task==Work.HaulLog;
                if(timber && trip==0) return false;
                if(trip==0) continue;
                if((trips & (1<<trip))!=0) return false;
                if(!timber && w.Task is not (Work.FetchFood or Work.DeliverFood) && !(w.Task==Work.Recover && w.Product==Good.None) &&
                    !(w.Task==Work.Back && (w.Cargo is Good.Log or Good.Plank or Good.Grain or Good.Flour or Good.Bread || w.Basket))) return false;
                trips |= 1<<trip;
            }
            return true;
        }
    }
}
