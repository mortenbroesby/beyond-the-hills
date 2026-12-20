using System;

namespace Hills
{
    public partial class Town
    {
        public const int DaySeconds = 240, SupperTick = 170*20, NightTick = 190*20;
        public int Day = 1, DayTick, MealsServed, LastSupper;
        public bool Guidance = true, ForgeGuide, FoundSeeds, DeliveredGrain;
        public bool FarmNeedsSeed => GrainSeeds == 0 &&
            Sites.Exists(s => s.Kind == Kind.Farm && s.Complete && !s.Suspended && !s.Sown) &&
            !Workers.Exists(w => w.CarriesSeed && w.Cargo == Good.Grain);
        public string Phase => DayTick < 60*20 ? "Morning" : DayTick < 120*20 ? "Midday" :
            DayTick < NightTick ? "Evening" : "Night";
        public int SupperCost => (Workers.Count + 1)/2;
        public int Beds
        {
            get
            {
                int beds = 0;
                foreach (Site s in Sites) if (s.Kind == Kind.Cottage && s.Complete) beds += 2;
                return beds;
            }
        }

        public Site HomeOf(Worker w)
        {
            int resident = Workers.IndexOf(w);
            if (resident < 0) return null;
            foreach (Site s in Sites)
            {
                if (s.Kind != Kind.Cottage || !s.Complete) continue;
                if (resident < 2) return s;
                resident -= 2;
            }
            return null;
        }

        public string Mood(Worker w) => w.MissedMeals > 1 ? "Hungry" : w.MissedMeals == 1 ? "Peckish" :
            HomeOf(w) == null ? "Unsettled" : "Happy";

        // Offer a single short outing after deliveries and construction have picked
        // their workers. Leave at least two people at the hall for new orders.
        void StartVisit()
        {
            const int interval = 12*20, margin = 20*20;
            if (DayTick < margin || DayTick >= SupperTick-margin || DayTick%interval != 0 || Sites.Count<2) return;
            int turn = DayTick/interval + Day*3;
            int idle = 0, visiting = 0;
            Worker guest = null;
            for (int i=0; i<Workers.Count; i++)
            {
                Worker w = Workers[(i+turn)%Workers.Count];
                if (w.Task==Work.Visit || w.Task==Work.StrollHome) visiting++;
                if (w.Task!=Work.Idle) continue;
                idle++;
                if (guest==null) guest=w;
            }
            if (idle<3 || visiting>=2) return;
            for (int i=0; i<Sites.Count; i++)
            {
                int index=(turn+i)%Sites.Count;
                Site s=Sites[index];
                if (!s.Complete || s.Suspended || s.Kind==Kind.Hall ||
                    Math.Abs(s.X)+Math.Abs(s.Z)>14) continue;
                if (Workers.Exists(w => w.Task==Work.Visit && w.SiteIndex==index)) continue;
                guest.Task=Work.Visit;
                guest.SiteIndex=index;
                guest.Revision=-1;
                guest.Status="Visiting the "+s.Kind.ToString().ToLowerInvariant();
                return;
            }
        }

        void Visit(Worker w)
        {
            if (DayTick>=SupperTick)
            {
                w.GoHome();
                return;
            }
            if (w.Timer>0)
            {
                if (--w.Timer==0)
                {
                    w.GoHome();
                    w.Task=Work.StrollHome;
                    w.Status="Strolling home";
                }
                return;
            }
            Site destination=Sites[w.SiteIndex];
            if (Walk(w,destination.X,destination.Z+1))
                w.Timer=120+DayTick%80;
            else if (w.Steps==0 && w.Path.Count==0) w.GoHome();
        }

        void DailyLife()
        {
            if (++DayTick == DaySeconds*20)
            {
                DayTick = 0;
                Day++;
                RenewWildSeeds();
                foreach (Worker w in Workers)
                    if (w.Task == Work.Rest || w.Task == Work.Sleeping) w.GoHome();
            }
            if (DayTick == SupperTick)
            {
                int loaves = Math.Min(Available(Good.Bread), SupperCost);
                Take(Good.Bread, loaves);
                LastSupper = Math.Min(Workers.Count, loaves*2);
                MealsServed += LastSupper;
                // Prioritise anyone who went without last night.
                var diners = new System.Collections.Generic.List<Worker>(Workers);
                diners.Sort((a,b) => b.MissedMeals.CompareTo(a.MissedMeals));
                for (int i=0; i<diners.Count; i++)
                    diners[i].MissedMeals = i < LastSupper ? 0 : diners[i].MissedMeals+1;
            }
            if (DayTick < NightTick) return;
            // Keep two rotating night workers available. Finish existing loads first.
            for (int i=0; i<Workers.Count; i++)
            {
                Worker w = Workers[i];
                if (w.Task != Work.Idle || (i+Day)%Workers.Count < 2) continue;
                Site home = HomeOf(w);
                w.SiteIndex = home == null ? 0 : Sites.IndexOf(home);
                w.Revision = -1;
                w.Task = Work.Rest;
                w.Status = home == null ? "Back to the hall" : "Walking home";
            }
        }
    }
}
