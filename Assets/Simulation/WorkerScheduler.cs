using System;

namespace Hills
{
    public partial class Town
    {
        // Earlier assignments consume workers and goods before later sites bid.
        void ScheduleWork()
        {
            foreach (Worker w in Workers)
            {
                if (Recoveries.Count == 0) break;
                if (w.Task != Work.Idle) continue;
                Recovery r = Recoveries[0];
                Recoveries.RemoveAt(0);
                w.Task = Work.Recover;
                w.Status = "Recovering " + r.Good;
                w.Product = r.Good;
                w.PickupX = r.X;
                w.PickupZ = r.Z;
                w.Revision = -1;
            }
            StaffForagers();
            DispatchHall();
            DispatchTimber();

            var scheduler = new WorkerScheduler(this);
            if (!HallReady) Assign(0, scheduler);
            if (Priority > 0) Assign(Priority, scheduler);
            for (int i = 1; i < Sites.Count; i++)
                if (i != Priority) Assign(i, scheduler);
            StartVisit(scheduler);
        }

        // A single dispatch pass shares the hauler reservation with visits.
        // Eligibility reads live tasks since each site may claim a worker.
        readonly struct WorkerScheduler
        {
            readonly Town town;
            readonly bool reserveCrew;

            public WorkerScheduler(Town town)
            {
                this.town = town;
                reserveCrew = town.Haulers > 0 && town.WorkingPopulation > 1 &&
                    town.Sites.Exists(s => s.Kind == Kind.Woodcutter && s.Complete && !s.Suspended) &&
                    (town.HallPriority || town.Sites.Exists(s => s.Kind == Kind.Sawmill && s.Complete && !s.Suspended));
            }

            public bool Available(Worker worker) =>
                worker.Task == Work.Idle && (!reserveCrew || !town.IsHauler(worker));

            // A full crew keeps its current status. An unfilled site with no
            // candidate still needs to report what it is waiting for.
            public bool TryStaff(int index, out Worker best, out int assigned)
            {
                var site = town.Sites[index];
                bool staged = !site.Complete && site.Planks > 0 && site.Stones >= StoneCost(site.Kind);
                bool fishing = site.Complete && site.Kind == Kind.Fishery;
                Gear trade = !site.Complete ? Gear.Hammer : site.Kind == Kind.Woodcutter ? Gear.Axe : Gear.None;
                best = null;
                assigned = 0;
                int bestScore = 0;
                bool farm=site.Complete && site.Kind==Kind.Farm;
                int count=town.Workers.Count;
                for(int n=0;n<count;n++)
                {
                    var worker=town.Workers[farm ? (site.NextFarmer+n)%count : n];
                    if (worker.SiteIndex == index && worker.Task != Work.Visit &&
                        worker.Task != Work.Sleeping && worker.Task != Work.Rest)
                    {
                        if (!staged || ++assigned >= site.CrewLimit)
                        {
                            town.RecordOven(site,worker.Task==Work.Processing ? Oven.Baking :
                                worker.Cargo==Good.Flour ? Oven.Delivery : Oven.Collection);
                            return false;
                        }
                    }
                    if (!Available(worker)) continue;
                    int score = fishing ? worker.FishingSkill : worker.Suitability(trade);
                    if (best != null && score <= bestScore) continue;
                    best = worker;
                    bestScore = score;
                }
                return true;
            }
        }

        int FreeLogs(Site shed)
        {
            int available=shed.Logs;
            foreach(var w in Workers)
                if((w.Task==Work.FetchLog || w.Task==Work.FetchHall) && w.PickupX==shed.X && w.PickupZ==shed.Z) available--;
            return available;
        }

        void DispatchTimber()
        {
            if(Haulers==0 || Available(Good.Log)>0 || Available(Good.Plank)>=BinLimit) return;
            int free=Math.Min(Haulers,HaulerLimit);
            foreach(var w in Workers)
                if(w.Task==Work.FetchLog || w.Task==Work.HaulLog) free--;
            for(int i=1;i<Sites.Count && free>0;i++)
            {
                var mill=Sites[i];
                if(mill.Kind!=Kind.Sawmill || !mill.Complete || mill.Suspended || mill.Logs>=ProductionCatalog.Batch(Good.Plank).Amount || mill.Ready!=Good.None) continue;
                bool busy=false;
                foreach(var w in Workers) if(w.SiteIndex==i && w.Task!=Work.Visit) busy=true;
                if(busy) continue;
                var porter=Workers.Find(w=>w.Task==Work.Idle && IsHauler(w));
                if(porter==null) return;
                Site source=null;
                int distance=int.MaxValue;
                foreach(var shed in Sites)
                {
                    if(shed.Kind!=Kind.Woodcutter || !shed.Complete || shed.Suspended || shed.Logs==0) continue;
                    int available=FreeLogs(shed);
                    int trip=Math.Abs(shed.X-mill.X)+Math.Abs(shed.Z-mill.Z);
                    if(available>0 && trip<distance) { source=shed; distance=trip; }
                }
                if(source==null) return;
                porter.Task=Work.FetchLog;
                porter.SiteIndex=i;
                porter.PickupX=source.X;
                porter.PickupZ=source.Z;
                porter.Revision=-1;
                mill.Status=porter.Status="Collecting a log";
                free--;
            }
        }

        void Assign(int index, WorkerScheduler scheduler)
        {
            Site s = Sites[index];
            if (s.Suspended) { RecordOven(s,Oven.Paused); return; }
            if(s.Kind==Kind.Forager && s.Complete) return;
            if(s.Kind==Kind.School && s.Complete)
            {
                s.Status=Scholar<0 ? "Awaiting scholar" : ScholarPresent ? "Studying" : "Scholar en route";
                return;
            }
            if(s.Kind==Kind.Warehouse && s.Complete)
            {
                s.Status="+12 per good";
                return;
            }
            if (s.Kind == Kind.Cottage && s.Complete)
            {
                s.Status = "Two beds";
                return;
            }
            if (!scheduler.TryStaff(index, out var free, out int assigned)) return;
            if(s.Complete && s.Kind==Kind.Forester) { StaffGrove(s,index,free); return; }
            if(s.Complete && s.Kind==Kind.Carpenter) { s.Status=free==null?"Waiting for a worker":"Ready for an order"; return; }
            if(s.Complete && s.Kind==Kind.HaulingPost) { s.Status=s.SupplyHall?"Hall first":"Sawmills first"; return; }
            if(s.Complete && s.Kind==Kind.Tavern) { s.Status=s.Furnished?"Tables ready":"Order furniture at carpenter"; return; }
            if(s.Complete && Furnace(s.Kind)) { StaffFurnace(s,index,free); return; }
            if(s.Complete && s.Kind==Kind.Fishery) { StaffHut(s,index,free); return; }
            if(s.Complete && s.Kind==Kind.Farm) { AssignField(s,index,free); return; }
            Good product = Good.None, load = Good.None;
            if (!s.Complete)
            {
                if (s.Planks == 0) load = Good.Plank;
                else if (s.Stones < StoneCost(s.Kind)) load = Good.Stone;
                if (load == Good.Plank && !CanSpendPlank(s.Kind))
                {
                    s.Status = Available(load) == 0 ? "Needs plank" : "Planks protected for timber";
                    return;
                }
            }
            else
            {
                product = ProductionCatalog.Building(s.Kind).Product;
                bool biscuits = s.Kind == Kind.Bakery && Recipe && BakeBiscuits;
                if (s.Ready != Good.None) product = s.Ready;
                else
                {
                    if (biscuits && Available(Good.Biscuit) < 6 && Available(Good.Bread) + s.Stores[(int)Good.Bread] >= 4)
                        product = Good.Biscuit;
                    if (product!=Good.Log && Available(product) >= BinLimit)
                    {
                        RecordOven(s,Oven.Full);
                        s.Status = "Store full";
                        return;
                    }
                    var batch = ProductionCatalog.Batch(product);
                    if (s.Stores[(int)batch.Input] < batch.Amount) load = batch.Input;
                }
            }
            if (load != Good.None && Available(load) == 0)
            {
                RecordOven(s,Oven.Flour);
                s.Status = "Needs " + load;
                return;
            }
            if (free == null)
            {
                if(assigned>0) return;
                RecordOven(s,Oven.Labour);
                s.Status = !s.Complete && load==Good.None ? "Waiting for builder" : "Waiting for carrier";
                return;
            }
            if(product==Good.Log && s.Logs>=Site.LogCapacity) { s.Status="Rack full"; return; }
            if (product == Good.Log && !ForestJob(s, free))
            {
                s.Status = Trees.Count > 0 ? "Waiting for mature firs" :
                    s.Forester && FirSeeds <= 0 ? "Needs fir seeds" : "Needs firs";
                return;
            }
            // Only the last delivery stays to build. Loans leave the stockyard with workers.
            if(!s.Complete && s.Stones+(load==Good.Stone ? 1 : 0)>=StoneCost(s.Kind))
                free.BorrowedHammer=free.Gear!=Gear.Hammer && FreeHammers>0;
            if(free.BorrowedHammer) free.HammerPickup=Worker.PickupDuration;
            RecordOven(s,load==Good.Flour ? Oven.Delivery : Oven.Collection);
            if (load != Good.None) Take(load, 1);
            if (product != Good.Log) free.Task = Work.Out;
            free.Cargo = load;
            free.Product = product;
            free.SiteIndex = index;
            free.Revision = -1;
            if (product == Good.Log) return;
            free.Status = load == Good.None ? "Walking to " + s.Kind : "Delivering " + load;
            s.Status = !s.Complete && load!=Good.None ? free.Name+" bringing "+load : free.Name+" en route";
        }
    }
}
