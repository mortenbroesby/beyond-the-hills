using System.Collections.Generic;

namespace Hills
{
    // Read live tasks so a site sees earlier assignments in the same pass.
    // The caller owns all orders, status changes and oven accounting.
    internal readonly struct WorkerScheduler
    {
        readonly List<Worker> workers;
        readonly Worker solePorter;
        readonly int villagers, controlled, haulers, named;

        public WorkerScheduler(List<Worker> workers, int villagers, int controlled, int haulers, bool fixedCrew=false)
        {
            this.workers = workers;
            this.villagers = villagers;
            this.controlled = controlled;
            this.haulers = haulers;
            solePorter=null;
            named=0;
            for(int i=0;i<villagers && haulers>0;i++)
            {
                if(i==controlled) continue;
                var w=workers[i];
                if(w.HaulSlot>0) named |= 1 << w.HaulSlot;
            }
            // Only dispatch fixes eligibility. Interactive queries must see new foragers.
            if(fixedCrew && haulers==1 && named==0)
                for(int i=villagers-1;i>=0;i--)
                {
                    if(i==controlled || !Automatic(workers[i])) continue;
                    solePorter=workers[i];
                    break;
                }
        }

        static bool Automatic(Worker w) => !w.Retired && w.Task is not (Work.Forage or Work.PassWalk or Work.PassHome) && w.BuilderSlot==0;

        public bool IsHauler(Worker worker) => SlotOf(worker)>0;

        public int SlotOf(Worker worker)
        {
            if(haulers==0) return 0;
            if(solePorter!=null) return worker==solePorter ? 1 : 0;
            return FindSlot(worker);
        }

        int FindSlot(Worker worker)
        {
            int slot=1;
            for(int i=villagers-1;i>=0;i--)
            {
                if(i==controlled) continue;
                var w=workers[i];
                if(w.HaulSlot>0)
                {
                    if(w==worker && w.HaulSlot<=haulers) return w.HaulSlot;
                    continue;
                }
                if(!Automatic(w)) continue;
                while(slot<=haulers && (named & (1<<slot))!=0) slot++;
                if(w==worker) return slot<=haulers ? slot : 0;
                slot++;
                // Later named workers keep their reserved slots. No more
                // automatic assignments are possible once the crew is full.
                if(slot>haulers && worker.HaulSlot==0) break;
            }
            return 0;
        }

        public bool Available(Worker worker) => worker.Task == Work.Idle && !IsHauler(worker);

        // During the final site pass workers can take jobs but cannot become idle.
        // If nobody is available, only sites already referenced need a crew check.
        // Shared bits above site 63 can cause extra checks, never missed occupants.
        internal ulong RoutineSearchMask()
        {
            ulong sites=0;
            foreach(var worker in workers)
            {
                if(Available(worker)) return ulong.MaxValue;
                if(worker.SiteIndex>=0) sites |= 1UL << (worker.SiteIndex & 63);
            }
            return sites;
        }

        internal static int Score(Site site,Worker worker)
        {
            Gear trade = !site.Complete ? Gear.Hammer : site.Kind == Kind.Woodcutter ? Gear.Axe : site.Kind==Kind.Quarry ? Gear.Pickaxe : Gear.None;
            int score = site.Complete && site.Kind==Kind.Fishery ? worker.FishingSkill : worker.Suitability(trade);
            if(site.Complete && site.Kind==Kind.Blacksmith && worker.ForgeLesson) score++;
            if(!site.Complete && worker.BuilderSlot>0) score+=20;
            return score;
        }

        // A full crew and an unfilled site with no available candidate have
        // different accounting and status rules.
        public (Worker Candidate, int Assigned, Worker Occupant) Staff(Site site, int index, Town town=null)
        {
            bool staged = ConstructionWork.Staged(site);
            bool fishing = site.Complete && site.Kind == Kind.Fishery;
            Worker best = null;
            int assigned = 0, bestScore = 0;
            bool farm = site.Complete && site.Kind == Kind.Farm;
            for (int n=0; n<workers.Count; n++)
            {
                var worker = workers[farm ? (site.NextFarmer+n)%workers.Count : n];
                if(farm && worker.SiteIndex==index && Town.FieldJob(worker.Task))
                {
                    if(++assigned>=site.FieldCrew) return (null,assigned,worker);
                    continue;
                }
                // A spare log delivery can overlap work on an already stocked saw.
                if(worker.SiteIndex==index && worker.Task is Work.FetchLog or Work.HaulLog &&
                    (site.Ready!=Good.None || site.Logs>=ProductionCatalog.Batch(Good.Plank).Amount)) continue;
                if (worker.SiteIndex == index && worker.Task != Work.Visit &&
                    worker.Task != Work.Sleeping && worker.Task != Work.Rest &&
                    (!staged || ++assigned >= site.CrewLimit))
                    return (null, assigned, worker);
                if (!Available(worker) || (fishing && town!=null && !town.CanStaffHut(n))) continue;
                int score = Score(site,worker);
                if (best != null && score <= bestScore) continue;
                best = worker;
                bestScore = score;
            }
            return (best, assigned, null);
        }
    }
}
