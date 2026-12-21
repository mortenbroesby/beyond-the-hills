using System.Collections.Generic;

namespace Hills
{
    // Read live tasks so a site sees earlier assignments in the same pass.
    // The caller owns all orders, status changes and oven accounting.
    internal readonly struct WorkerScheduler
    {
        readonly List<Worker> workers;
        readonly int villagers, controlled, haulers;

        public WorkerScheduler(List<Worker> workers, int villagers, int controlled, int haulers)
        {
            this.workers = workers;
            this.villagers = villagers;
            this.controlled = controlled;
            this.haulers = haulers;
        }

        public bool IsHauler(Worker worker)
        {
            int remaining = haulers;
            for (int i = villagers-1; i >= 0 && remaining > 0; i--)
            {
                if (i == controlled || workers[i].BuilderSlot>0 || workers[i].Task == Work.Forage) continue;
                if (workers[i] == worker) return true;
                remaining--;
            }
            return false;
        }

        public bool Available(Worker worker) => worker.Task == Work.Idle && !IsHauler(worker);

        // A full crew and an unfilled site with no available candidate have
        // different accounting and status rules.
        public (Worker Candidate, int Assigned, Worker Occupant) Staff(Site site, int index, Town town=null)
        {
            bool staged = !site.Complete && site.Planks > 0 && site.Stones >= ConstructionPlanner.StoneCost(site.Kind);
            bool fishing = site.Complete && site.Kind == Kind.Fishery;
            Gear trade = !site.Complete ? Gear.Hammer : site.Kind == Kind.Woodcutter ? Gear.Axe : Gear.None;
            Worker best = null;
            int assigned = 0, bestScore = 0;
            bool farm = site.Complete && site.Kind == Kind.Farm;
            for (int n=0; n<workers.Count; n++)
            {
                var worker = workers[farm ? (site.NextFarmer+n)%workers.Count : n];
                if (worker.SiteIndex == index && worker.Task != Work.Visit &&
                    worker.Task != Work.Sleeping && worker.Task != Work.Rest &&
                    (!staged || ++assigned >= site.CrewLimit))
                    return (null, assigned, worker);
                if (!Available(worker) || (fishing && town!=null && !town.CanStaffHut(n))) continue;
                int score = fishing ? worker.FishingSkill : worker.Suitability(trade);
                if(!site.Complete && worker.BuilderSlot>0) score+=20;
                if (best != null && score <= bestScore) continue;
                best = worker;
                bestScore = score;
            }
            return (best, assigned, null);
        }
    }
}
