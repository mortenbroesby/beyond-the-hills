using System;
using System.Collections.Generic;

namespace Hills
{
    // A live view of existing custody records. Never keep a second stock balance.
    internal readonly struct HallSupply
    {
        readonly int[] stock;
        readonly List<Site> sites;
        readonly List<Worker> workers;
        readonly List<Recovery> recoveries;

        public HallSupply(int[] stock, List<Site> sites, List<Worker> workers, List<Recovery> recoveries)
        {
            this.stock = stock;
            this.sites = sites;
            this.workers = workers;
            this.recoveries = recoveries;
        }

        public int Available(Good good) => stock[(int)good];

        public int BinLimit
        {
            get
            {
                int limit=sites[0].Complete ? 0 : 4;
                foreach(var s in sites)
                    if(s.Enterable)
                        foreach(var piece in s.Floor)
                            if(piece==Furnishing.Store) limit+=RoomVisit.Capacity;
                return limit;
            }
        }
        public int Overflow
        {
            get
            {
                int count=0,limit=BinLimit;
                foreach(int n in stock) count+=Math.Max(0,n-limit);
                return count;
            }
        }

        public int Carried(Good g)
        {
            int count = 0;
            foreach (Worker w in workers) if (w.Cargo == g) count+=w.LoadCount;
            return count;
        }

        public int Reserved(Good g)
        {
            int count = 0;
            foreach (Site site in sites)
            {
                // Until completion these can still be recovered by cancelling.
                if (!site.Complete)
                {
                    if (g == Good.Plank) count += site.Planks;
                    if (g == Good.Stone) count += site.Stones;
                }
                count += site.Stores[(int)g];
                if (site.Ready == g) count += site.ReadyCount;
            }
            foreach (Recovery r in recoveries) if (r.Good == g) count++;
            foreach (Worker w in workers) if (w.Task == Work.Recover && w.Product == g) count++;
            return count;
        }

        // A supplier can consume its own reserve, never the other supplier's.
        // Founding can use a plank before the hall opens for personal transfers.
        int ProtectedPlanks(Kind project)
        {
            int floor = 0;
            if (project != Kind.Woodcutter && !Secured(Kind.Woodcutter)) floor++;
            if (project != Kind.Sawmill && !Secured(Kind.Sawmill)) floor++;
            return floor;
        }

        public bool CanSpendPlank(Kind project) => Available(Good.Plank) > ProtectedPlanks(project);
        public int SparePlanks => !sites[0].Complete ? 0 :
            Math.Max(0, Available(Good.Plank) - ProtectedPlanks(Kind.Hall));

        bool Secured(Kind kind)
        {
            for (int i = 1; i < sites.Count; i++)
            {
                Site s = sites[i];
                if (s.Kind != kind) continue;
                if (s.Complete || (!s.Suspended && s.Planks > 0)) return true;
                foreach (Worker w in workers)
                    if (w.SiteIndex == i && w.Cargo == Good.Plank) return true;
            }
            return false;
        }
    }
}
