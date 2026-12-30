namespace Hills
{
    public partial class Town
    {
        bool WalkResident(Worker w) => NeighboursOpen && w!=null && !w.Adventurer && Workers.Contains(w);

        public string Interest(Worker w) => WalkResident(w) ? Stories[w.Name].Interest : "";
        public int VisitHour(Worker w) => WalkResident(w) ? Stories[w.Name].Hour : -1;

        string ChildAt(Site home)
        {
            foreach(var child in Children)
                if((home.ResidentFaces & (1L<<child.Face))!=0) return ChildName(child);
            return null;
        }

        public string Housemate(Worker w)
        {
            if(!WalkResident(w) || HomeOf(w) is not Site home) return null;
            var child=ChildAt(home);
            if(child!=null) return child;
            foreach(var other in Workers)
                if(w!=other && !other.Adventurer && (home.ResidentFaces & (1L<<other.Face))!=0) return other.Name;
            return null;
        }

        public string ConversationWith(Worker w)
        {
            if(!WalkResident(w)) return "";
            var story=Stories[w.Name];
            int visits=w.Talks+w.InnTalks;
            if(visits<=1) return story.Hello;
            if(visits==2) return story.Later;
            if(w.BuildingTeacher!=0 && visits%4==3)
                return $"{ResidentName(w.BuildingTeacher-1)} taught me to set a peg. I still hear the rhythm.";
            if(visits%3==0) return RecallWish(w);
            var mate=Housemate(w);
            var friend=Closest(w);
            if(mate!=null && visits%2==1)
                return HomeOf(w) is Site house && ChildAt(house)!=null ?
                    $"{mate} loves that pinwheel. We take turns making wind." :
                    $"{mate} and I always leave a chair for you, Runa.";
            if(visits%4==0 && friend!=null && Meetings(w,friend)>=2)
                return $"When {friend.Name} comes by, let’s make room for three.";
            if(visits%2==1) return $"I could talk about {story.Interest.ToLowerInvariant()} all day, Runa.";
            return $"I try to take a walk around {story.Hour:00}:00. Come find me then.";
        }

        bool FreeForWalk(Worker w,WorkerScheduler scheduler) =>
            !w.Adventurer && (Controlled<0 || Workers[Controlled]!=w) && Eligible(w) && scheduler.Available(w) &&
            w.BuilderSlot==0 && w.HaulSlot==0 && !HasHut(w) && !w.Basket && !w.Catch && !w.BorrowedHammer &&
            w.Freight.Empty && !w.CarriesSeed &&
            w.Steps==0 && w.X==HomeX && w.Z==HomeZ;

        int WalkPreference(Worker guest,Worker companion,Site place)
        {
            bool host=HomeOf(companion)==place;
            if(host && (Meetings(guest,companion)>0 || HomeOf(guest)==place && ChildAt(place)!=null)) return 0;
            var profile=Stories[guest.Name];
            if(WishVisit(guest,companion,place)) return 1;
            if(place.Kind==profile.First || place.Kind==profile.Second) return 2;
            return host ? 3 : 4;
        }

        public (Worker Friend,Site Place,string Issue) WalkOffer(Worker guest)
        {
            if(!WalkResident(guest)) return (null,null,"Meet a villager after the hall opens");
            if(MoonUp || DayTick>=SupperTick) return (null,null,"Try in daylight before supper");
            if(Workers.Exists(w=>w.Task is Work.Visit or Work.StrollHome or Work.Square or Work.Bonfire))
                return (null,null,"Wait until the other visitors return");
            var scheduler=DispatchRoster();
            if(!FreeForWalk(guest,scheduler)) return (null,null,"Wait until "+guest.Name+" is free at the hall");
            Worker friend=null;
            var home=HomeOf(guest);
            int best=-1;
            foreach(var other in Workers)
            {
                if(other==guest || !FreeForWalk(other,scheduler)) continue;
                // Prefer a housemate, then a teacher, when meeting counts match.
                int score=4*Meetings(guest,other)+(home!=null && HomeOf(other)==home ? 2 : 0)
                    +(guest.BuildingTeacher==other.Face+1 ? 1 : 0);
                if(friend==null || score>best || score==best && other.Face<friend.Face)
                {
                    friend=other;
                    best=score;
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
            int idle=0;
            long waiting=0;
            int count=0;
            foreach(var w in Workers)
            {
                if(!FreeForWalk(w,scheduler)) continue;
                idle++;
                if(VisitHour(w)!=Hour) continue;
                waiting|=1L<<w.Face;
                count++;
            }
            if(idle<4 || count==0) return false;
            return InviteWalk(NextVisitor(waiting,count));
        }

        // Stable turns among eligible neighbours, independent of roster order.
        Worker NextVisitor(long waiting,int count)
        {
            int turn=(Day-1)%count;
            for(int face=0;face<FaceSlots;face++)
                if((waiting & (1L<<face))!=0 && turn--==0)
                    return Workers.Find(w=>w.Face==face);
            return null;
        }
    }
}
