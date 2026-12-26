namespace Hills
{
    public partial class Town
    {
        bool WalkResident(Worker w) => NeighboursOpen && w!=null && !w.Adventurer && Workers.Contains(w);

        static (string Interest,int Hour,Kind First,Kind Second) WalkProfile(Worker w) => (w.Face%4) switch
        {
            0 => ("Woodland paths",10,Kind.Woodcutter,Kind.Forester),
            1 => ("Fresh bread",11,Kind.Bakery,Kind.Windmill),
            2 => ("Woodworking",15,Kind.Sawmill,Kind.Carpenter),
            _ => ("Kitchen gardens",14,Kind.Farm,Kind.Forager)
        };

        public string Interest(Worker w) => WalkResident(w) ? WalkProfile(w).Interest : "";
        public int VisitHour(Worker w) => WalkResident(w) ? WalkProfile(w).Hour : -1;

        bool FreeForWalk(Worker w,WorkerScheduler scheduler) =>
            !w.Adventurer && (Controlled<0 || Workers[Controlled]!=w) && Eligible(w) && scheduler.Available(w) &&
            w.BuilderSlot==0 && w.HaulSlot==0 && !HasHut(w) && !w.Basket && !w.Catch && !w.BorrowedHammer &&
            w.Freight.Empty && !w.CarriesSeed &&
            w.Steps==0 && w.X==HomeX && w.Z==HomeZ;

        int WalkPreference(Worker guest,Worker companion,Site place)
        {
            bool host=HomeOf(companion)==place;
            if(host && Meetings(guest,companion)>0) return 0;
            var profile=WalkProfile(guest);
            if(place.Kind==profile.First || place.Kind==profile.Second) return 1;
            return host ? 2 : 3;
        }

        public (Worker Friend,Site Place,string Issue) WalkOffer(Worker guest)
        {
            if(!WalkResident(guest)) return (null,null,"Meet a villager after the hall opens");
            if(MoonUp || DayTick>=SupperTick) return (null,null,"Try in daylight before supper");
            if(Workers.Exists(w=>w.Task is Work.Visit or Work.StrollHome or Work.Square))
                return (null,null,"Wait until the other visitors return");
            var scheduler=DispatchRoster();
            if(!FreeForWalk(guest,scheduler)) return (null,null,"Wait until "+guest.Name+" is free at the hall");
            Worker friend=null;
            int best=-1;
            foreach(var other in Workers)
            {
                if(other==guest || !FreeForWalk(other,scheduler)) continue;
                int meetings=Meetings(guest,other);
                if(friend==null || meetings>best || meetings==best && other.Face<friend.Face)
                {
                    friend=other;
                    best=meetings;
                }
            }
            if(friend==null) return (null,null,"Another free neighbour is needed at the hall");
            var plan=PlanVisit(guest,companion:friend);
            return plan.Gate==0 ? (friend,null,"No nearby visit fits before supper") : (friend,Sites[plan.Gate],null);
        }

        public bool InviteWalk(Worker guest)
        {
            var offer=WalkOffer(guest);
            if(offer.Issue!=null) return false;
            // Both start at the hall, with the same route, clock and walking speed.
            int gate=Sites.IndexOf(offer.Place);
            BeginVisit(guest,gate);
            BeginVisit(offer.Friend,gate);
            return true;
        }

        bool StartNeighbourWalk(WorkerScheduler scheduler)
        {
            Worker guest=null;
            int idle=0;
            foreach(var w in Workers)
            {
                if(!FreeForWalk(w,scheduler)) continue;
                idle++;
                if(VisitHour(w)==Hour && (guest==null || w.Face<guest.Face)) guest=w;
            }
            return idle>=4 && guest!=null && InviteWalk(guest);
        }
    }
}
