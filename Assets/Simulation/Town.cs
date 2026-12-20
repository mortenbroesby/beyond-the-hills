using System;
using System.Collections.Generic;

namespace Hills
{
    public enum Good { None, Log, Plank, Stone, Grain, Flour, Bread, Biscuit }
    public enum Kind { Hall, Woodcutter, Sawmill, Quarry, Farm, Windmill, Bakery, Cottage }
    public enum Work { Idle, Out, Processing, Back, Recover, Manual, Chop, Replant, Rest, Sleeping, Visit, StrollHome }

    [Serializable]
    public class Recovery
    {
        public int X, Z;
        public Good Good;
    }

    [Serializable]
    public class Site
    {
        public Kind Kind;
        public int X, Z, Planks, Stones;
        public bool Complete, Suspended;
        public bool Forester = true;
        public bool Sown;
        public string Status = "Awaiting supplies";
        public float Progress;
        // Inputs and outputs waiting at the gate. Conversion happens only when work completes.
        public Good Ready;
        public int ReadyCount;
        public int[] Stores = new int[8];
    }

    [Serializable]
    public class Worker
    {
        public string Name, Status = "Available";
        public int MissedMeals;
        public int SiteIndex = -1;
        public float X, Z = 1;
        public float OffsetX, OffsetZ;
        public float FootX => X + OffsetX;
        public float FootZ => Z + OffsetZ;
        internal float DeltaX, DeltaZ;
        internal float PreviousFootX, PreviousFootZ;
        internal bool HasPreviousFoot;
        public Work Task;
        public Good Cargo, Product;
        public bool CarriesSeed, PersonalGrain;
        public Gear Gear;
        // The tool identifies the trade. Practice stays with the person.
        public const int Trained = 3;
        public int[] Practice = new int[4];
        internal void Learn(Gear trade) => Practice[(int)trade] = Math.Min(Trained,Practice[(int)trade]+1);
        public int WorkTicks(Gear trade,int ticks) =>
            Practice[(int)trade] == Trained ? ticks-ticks/10 : ticks;
        internal int Suitability(Gear trade) => trade == Gear.None ? 0 :
            Practice[(int)trade] + (Gear == trade ? (IronTool ? 10 : 5) : 0);
        public bool IronTool;
        public int Ore;
        public int FreshLogs, FreshGrain;
        public int[] Pack = new int[8];
        public int Packed
        {
            get
            {
                int count = Ore;
                foreach (int amount in Pack) count += amount;
                return count;
            }
        }
        public int Timer, PickupX, PickupZ;
        public List<int> Path = new List<int>();
        public int Steps, Cursor, Revision = -1;

        internal void GoHome()
        {
            Task = Work.Back;
            Status = Cargo == Good.None ? "Returning" : "Returning " + Cargo;
            Revision = -1;
            Timer = 0;
            Product = Good.None;
            SiteIndex = -1;
        }
    }

    [Serializable]
    public partial class Town
    {
        public List<Site> Sites = new List<Site>();
        public List<Worker> Workers = new List<Worker>();
        public List<Recovery> Recoveries = new List<Recovery>();
        public int[] Stock = new int[8];
        public int Priority;
        public bool Recipe, BakeBiscuits;
        public double Fraction;

        public Town()
        {
            Sites.Add(new Site { Kind = Kind.Hall, Complete = true, Progress = 1, Status = "Headquarters" });
            Stock[(int)Good.Plank] = 3;
            Stock[(int)Good.Stone] = 2;
            foreach (string name in new[] { "Marta", "Liv", "Erik", "Signe", "Nils", "Ida", "Oskar", "Freja" })
                Workers.Add(new Worker { Name = name });
            Reveal(0,0,13);
            SpaceWorkers(true);
        }

        public int Available(Good g) => Stock[(int)g];
        public bool Take(Good g, int count)
        {
            if (count < 0 || count > Available(g)) return false;
            Stock[(int)g] -= count;
            return true;
        }

        public int Carried(Good g)
        {
            int count = 0;
            foreach (Worker w in Workers) if (w.Cargo == g) count++;
            return count;
        }

        public int Reserved(Good g)
        {
            int count = 0;
            foreach (Site site in Sites)
            {
                count += site.Stores[(int)g];
                if (site.Ready == g) count += site.ReadyCount;
            }
            foreach (Recovery r in Recoveries) if (r.Good == g) count++;
            foreach (Worker w in Workers) if (w.Task == Work.Recover && w.Product == g) count++;
            return count;
        }

        public static int StoneCost(Kind kind) => kind == Kind.Bakery || kind == Kind.Windmill ? 2 : 0;

        public bool CanPlace(Kind kind, int x, int z)
        {
            if (kind <= Kind.Hall || kind > Kind.Cottage || x <= -Radius || x >= Radius || z <= -Radius || z >= Radius) return false;
            var yard = Yard(x, z);
            var body = Body(x, z);
            for(int j=Parent(yard.GZ);j<=Parent(yard.MaxGZ);j++)
                for(int i=Parent(yard.GX);i<=Parent(yard.MaxGX);i++)
                    if(!Known(i,j)) return false;
            if (SiteIn(yard, true) || PlotIn(yard)) return false;
            for (int pz = Parent(body.GZ); pz <= Parent(body.MaxGZ); pz++)
                for (int px = Parent(body.GX); px <= Parent(body.MaxGX); px++)
                    if (Road(px, pz) || RiverStrip(px)) return false;
            foreach (Recovery r in Recoveries)
                if (body.Overlaps(StepArea(r.X, r.Z))) return false;
            foreach (Worker w in Workers)
            {
                if (w.Task == Work.Recover && body.Overlaps(StepArea(w.PickupX, w.PickupZ))) return false;
                if (body.Contains(Fine(w.X), Fine(w.Z))) return false;
                if (w.Steps > 0)
                {
                    int next=w.Path[w.Cursor],nx=CellX(next),nz=CellZ(next);
                    if(body.Overlaps(StepArea(nx,nz))) return false;
                    // A diagonal still needs the two flanking cells until arrival.
                    int dx=Math.Sign(nx-w.X),dz=Math.Sign(nz-w.Z);
                    if(dx!=0 && dz!=0 && (body.Overlaps(StepArea(nx-dx,nz)) ||
                        body.Overlaps(StepArea(nx,nz-dz)))) return false;
                }
            }
            return true;
        }

        public bool Place(Kind kind, int x, int z)
        {
            if (!CanPlace(kind, x, z)) return false;
            Sites.Add(new Site { Kind = kind, X = x, Z = z });
            MapRevision++;
            return true;
        }

        public int Steward = -1;
        public int PlanningTicks;
        public const int PlanningInterval = 5 * 20;
        static readonly Kind[] Plan = { Kind.Woodcutter, Kind.Sawmill, Kind.Quarry, Kind.Farm, Kind.Windmill, Kind.Bakery };

        public bool Appoint(int index)
        {
            if (index < 0 || index >= Workers.Count || index == Controlled) return false;
            Temporary = false;
            Steward = index;
            PlanningTicks = 0;
            return true;
        }

        public void TakeCharge(bool temporary = false)
        {
            ReleaseControl();
            Temporary = temporary && Steward >= 0;
            if (!Temporary) Steward = -1;
            PlanningTicks = 0;
        }

        void PlanWorkshop()
        {
            // Consider one order every five simulation seconds. Leave lanes between yards.
            if (Steward < 0 || Temporary || DayTick >= NightTick || ++PlanningTicks < PlanningInterval) return;
            PlanningTicks = 0;
            var order = NextOrder();
            if (order.Ready) Place(order.Project,order.X,order.Z);
        }

        // The council reads the same decision the steward will execute. Looking
        // ahead never reserves supplies or advances the planning clock.
        public (Kind Project, int Site, int X, int Z, bool Ready, string Detail) NextOrder()
        {
            if (Steward < 0) return (Kind.Hall,-1,0,0,false,"Appoint a steward to plan construction.");
            if (Temporary) return (Kind.Hall,-1,0,0,false,"Planning paused until you return to personal play.");
            if (DayTick >= NightTick) return (Kind.Hall,-1,0,0,false,"New orders resume in the morning.");
            foreach (Kind kind in Plan)
            {
                bool built = false;
                for (int i=1; i<Sites.Count; i++)
                {
                    Site site = Sites[i];
                    if (site.Kind != kind) continue;
                    if (site.Suspended || !site.Complete)
                        return (kind,i,site.X,site.Z,false,site.Suspended ? $"{kind} paused" : $"{kind} · {site.Status}");
                    built = true;
                }
                if (!built) return OrderNearHall(kind);
            }
            if (!Recipe)
                return (Kind.Bakery,-1,0,0,false,FarmNeedsSeed ? "Gather grain seeds to restart the farm." :
                    $"First cottage after four loaves · {Available(Good.Bread)}/4");
            if (Beds >= Workers.Count) return (Kind.Hall,-1,0,0,false,"Everyone is housed. All workshops are open.");
            int home = Sites.FindIndex(s => s.Kind == Kind.Cottage && !s.Complete);
            if (home >= 0)
            {
                Site s = Sites[home];
                return (Kind.Cottage,home,s.X,s.Z,false,s.Suspended ? "Cottage paused" : $"Cottage · {s.Status}");
            }
            if (Beds >= 2*Day) return (Kind.Cottage,-1,0,0,false,"Next cottage tomorrow. One new home per day.");
            return OrderNearHall(Kind.Cottage);
        }

        (Kind Project, int Site, int X, int Z, bool Ready, string Detail) OrderNearHall(Kind kind)
        {
            if (!CanSpendPlank(kind)) return (kind,-1,0,0,false,Available(Good.Plank)==0 ?
                $"{kind} needs one hall plank." : $"{kind} waits while planks are saved for timber.");
            int stones = StoneCost(kind);
            if (Available(Good.Stone)<stones)
                return (kind,-1,0,0,false,$"{kind} needs stone · {Available(Good.Stone)}/{stones} at hall");
            for (int ring = 5; ring < Radius; ring += 5)
                for (int z = -ring; z <= ring; z += 5)
                    for (int x = -ring; x <= ring; x += 5)
                    {
                        if (Math.Abs(x) != ring && Math.Abs(z) != ring) continue;
                        if (HasTarget && Yard(x, z).Contains(TargetGX, TargetGZ)) continue;
                        if (CanPlace(kind, x, z)) return (kind,-1,x,z,true,$"Next · {kind} in {(PlanningInterval-PlanningTicks+19)/20}s");
                    }
            return (kind,-1,0,0,false,$"No clear yard for a {kind}. Choose a site manually.");
        }

        public void Prioritize(int site)
        {
            if (site > 0 && site < Sites.Count) Priority = site;
        }

        public void Suspend(int site)
        {
            if (site <= 0 || site >= Sites.Count) return;
            Site s = Sites[site];
            if (s.Complete && s.Kind == Kind.Cottage) return;
            s.Suspended = !s.Suspended;
            if (s.Suspended)
            {
                foreach (Worker w in Workers)
                    if (w.SiteIndex == site) w.GoHome();
                s.Status = "Suspended";
            }
            else s.Status = "Resuming";
        }

        public void Cancel(int site)
        {
            if (site <= 0 || site >= Sites.Count || Sites[site].Complete) return;
            RemoveSite(site);
        }

        public bool Demolish(int index)
        {
            if (index <= 0 || index >= Sites.Count || !Sites[index].Complete) return false;
            RemoveSite(index);
            return true;
        }

        void RemoveSite(int site)
        {
            if (!Temporary && Steward >= 0) TakeCharge(); // Preserve a direct veto.
            Site s = Sites[site];
            foreach (Worker w in Workers)
            {
                if (w.SiteIndex == site) w.GoHome();
                else if (w.SiteIndex > site) w.SiteIndex--;
            }
            // Salvage staged timber and stone at the former gate, one carry per item.
            for (int i = 0; i < s.Planks + s.Stones; i++)
                Recoveries.Add(new Recovery { X = s.X, Z = s.Z + 1, Good = i < s.Planks ? Good.Plank : Good.Stone });
            for (int g = 1; g < s.Stores.Length; g++)
                for (int i = 0; i < s.Stores[g]; i++)
                    Recoveries.Add(new Recovery { X = s.X, Z = s.Z + 1, Good = (Good)g });
            for (int i = 0; i < s.ReadyCount; i++)
                Recoveries.Add(new Recovery { X = s.X, Z = s.Z + 1, Good = s.Ready });
            Sites.RemoveAt(site);
            if (Priority == site) Priority = 0;
            else if (Priority > site) Priority--;
            MapRevision++;
        }

        public void Tick(float seconds)
        {
            if (float.IsNaN(seconds) || seconds > 86400 || seconds < 0) throw new ArgumentOutOfRangeException(nameof(seconds));
            Fraction += seconds * 20f;
            while (Fraction >= 1)
            {
                Fraction--;
                DailyLife();
                GrowPlots();
                PlanWorkshop();
                foreach (Worker w in Workers)
                {
                    w.PreviousFootX = w.FootX;
                    w.PreviousFootZ = w.FootZ;
                    w.HasPreviousFoot = w.Task != Work.Sleeping;
                    float x = w.X, z = w.Z;
                    Step(w);
                    w.DeltaX = w.X - x;
                    w.DeltaZ = w.Z - z;
                }
                EndShift();
                SpaceWorkers(false);
                if (Available(Good.Bread) >= 4) Recipe = true;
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
                if (Priority > 0) Assign(Priority);
                for (int i = 1; i < Sites.Count; i++)
                    if (i != Priority) Assign(i);
                StartVisit();
            }
        }

        bool Secured(Kind kind)
        {
            for (int i = 1; i < Sites.Count; i++)
            {
                Site s = Sites[i];
                if (s.Kind != kind) continue;
                if (s.Complete || (!s.Suspended && s.Planks > 0)) return true;
                foreach (Worker w in Workers)
                    if (w.SiteIndex == i && w.Cargo == Good.Plank) return true;
            }
            return false;
        }

        bool CanSpendPlank(Kind kind)
        {
            int floor = 0;
            if (kind != Kind.Woodcutter && !Secured(Kind.Woodcutter)) floor++;
            if (kind != Kind.Sawmill && !Secured(Kind.Sawmill)) floor++;
            return Available(Good.Plank) > floor;
        }

        static Good Output(Kind kind) => kind switch
        {
            Kind.Woodcutter => Good.Log,
            Kind.Quarry => Good.Stone,
            Kind.Sawmill => Good.Plank,
            Kind.Farm => Good.Grain,
            Kind.Windmill => Good.Flour,
            Kind.Bakery => Good.Bread,
            _ => Good.None
        };

        static Good Input(Good product) => product switch
        {
            Good.Plank => Good.Log,
            Good.Flour => Good.Grain,
            Good.Bread => Good.Flour,
            Good.Biscuit => Good.Bread,
            _ => Good.None
        };

        void Assign(int index)
        {
            Site s = Sites[index];
            if (s.Suspended) return;
            if (s.Kind == Kind.Cottage && s.Complete)
            {
                s.Status = "Two beds";
                return;
            }
            Gear trade = !s.Complete ? Gear.Hammer : s.Kind==Kind.Woodcutter ? Gear.Axe : Gear.None;
            Worker free = null;
            foreach (Worker w in Workers)
            {
                if (w.SiteIndex == index && w.Task != Work.Visit) return;
                if (w.Task == Work.Idle && (free == null || w.Suitability(trade)>free.Suitability(trade))) free = w;
            }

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
                product = Output(s.Kind);
                bool biscuits = s.Kind == Kind.Bakery && Recipe && BakeBiscuits;
                if (s.Ready != Good.None) product = s.Ready;
                else
                {
                    if (biscuits && Available(Good.Biscuit) < 6 && Available(Good.Bread) + s.Stores[(int)Good.Bread] >= 4)
                        product = Good.Biscuit;
                    if (Available(product) >= 12)
                    {
                        s.Status = "Store full";
                        return;
                    }
                    Good input = Input(product);
                    if (s.Stores[(int)input] < (product == Good.Biscuit ? 2 : 1)) load = input;
                }
            }
            if (load != Good.None && Available(load) == 0)
            {
                s.Status = "Needs " + load;
                return;
            }
            if (free == null)
            {
                s.Status = "Waiting for carrier";
                return;
            }
            if (product == Good.Grain && !s.Sown && GrainSeeds <= 0)
            {
                s.Status = "Needs grain seeds";
                return;
            }
            if (product == Good.Log && !ForestJob(s, free))
            {
                s.Status = Trees.Count > 0 ? "Waiting for mature firs" :
                    s.Forester && FirSeeds <= 0 ? "Needs fir seeds" : "Needs firs";
                return;
            }
            if (load != Good.None) Take(load, 1);
            if (product != Good.Log) free.Task = Work.Out;
            free.Cargo = load;
            free.Product = product;
            free.SiteIndex = index;
            free.Revision = -1;
            if (product == Good.Log) return;
            free.Status = load == Good.None ? "Walking to " + s.Kind : "Delivering " + load;
            s.Status = free.Name + " en route";
        }

        // A shed shares the managed grove with the player. Reserve the destination
        // during travel and check it again before changing the ground.
        bool Claimed(int x, int z)
        {
            if (HasTarget && Parent(TargetGX)==x && Parent(TargetGZ)==z) return true;
            foreach (Worker other in Workers)
                if ((other.Task==Work.Chop || other.Task==Work.Replant) && other.PickupX==x && other.PickupZ==z) return true;
            return false;
        }

        bool ForestJob(Site shed, Worker worker)
        {
            void Send(Work task, int x, int z)
            {
                worker.Task = task;
                worker.PickupX = x;
                worker.PickupZ = z;
                worker.Revision = -1;
                worker.Timer = task == Work.Chop ? worker.WorkTicks(Gear.Axe,
                    worker.Gear == Gear.Axe ? (worker.IronTool ? 12 : 24) : 40) : 40;
                worker.Status = task == Work.Chop ? "Felling a fir" : "Planting a fir";
                shed.Status = worker.Name + " · " + worker.Status;
            }

            if (shed.Forester && FirSeeds > 0 && Trees.Count < 3)
                for (int r = 2; r <= 5; r++)
                    for (int x = shed.X-r; x <= shed.X+r; x++)
                        for (int z = shed.Z-r; z <= shed.Z+r; z++)
                        {
                            if (Math.Abs(x-shed.X)!=r && Math.Abs(z-shed.Z)!=r) continue;
                            if (!GardenGround(x,z) || PlotIn(StepArea(x,z)) || Claimed(x,z)) continue;
                            Send(Work.Replant,x,z);
                            return true;
                        }

            Plot closest = null;
            int best = int.MaxValue;
            foreach (Plot tree in Trees)
            {
                int x = Parent(tree.GX), z = Parent(tree.GZ);
                int distance = Math.Abs(x-shed.X) + Math.Abs(z-shed.Z);
                if (!tree.Ripe || distance >= best || Claimed(x,z)) continue;
                best = distance;
                closest = tree;
            }
            if (closest == null) return false;
            Send(Work.Chop,Parent(closest.GX),Parent(closest.GZ));
            return true;
        }

        void Step(Worker w)
        {
            if (w.Task == Work.Manual)
            {
                StepControl(w);
                return;
            }
            if (w.Task == Work.Idle || w.Task == Work.Sleeping) return;
            if (w.Task == Work.Visit) { Visit(w); return; }
            if (w.Task == Work.Rest)
            {
                Site home = Sites[w.SiteIndex];
                if (Walk(w,home.X,home.Z+1))
                {
                    w.Task = Work.Sleeping;
                    w.Status = w.SiteIndex == 0 ? "Sleeping at the hall" : "Asleep at home";
                }
                return;
            }
            if (w.Task == Work.Recover)
            {
                if (!Walk(w, w.PickupX, w.PickupZ)) return;
                w.Cargo = w.Product;
                w.GoHome();
                return;
            }
            if (w.Task == Work.Back || w.Task == Work.StrollHome)
            {
                if (!Walk(w, 0, 1)) return;
                if (w.Cargo != Good.None) Stock[(int)w.Cargo]++;
                // Only freshly harvested loads include seed. A returned delivery or
                // salvaged log must never replenish seed a second time.
                if (w.CarriesSeed)
                {
                    if (w.Cargo == Good.Grain) GrainSeeds++;
                    if (w.PersonalGrain) { DeliveredGrain = true; w.PersonalGrain = false; }
                    if (w.Cargo == Good.Log) FirSeeds++;
                    w.CarriesSeed = false;
                }
                w.Cargo = Good.None;
                if (Controlled >= 0 && Workers[Controlled] == w) BeginManual(w);
                else
                {
                    w.Task = Work.Idle;
                    w.Status = "Available";
                }
                return;
            }

            Site s = Sites[w.SiteIndex];
            if (w.Task == Work.Chop || w.Task == Work.Replant)
            {
                int x = w.PickupX, z = w.PickupZ;
                bool plant = w.Task == Work.Replant;
                if ((plant && (!s.Forester || FirSeeds <= 0 || Trees.Count >= 3 || !GardenGround(x,z) || PlotIn(StepArea(x,z)))) ||
                    (!plant && TreeAt(x,z)?.Ripe != true) ||
                    (HasTarget && Parent(TargetGX)==x && Parent(TargetGZ)==z))
                {
                    w.GoHome();
                    return;
                }
                if (!Walk(w,x,z) || --w.Timer > 0) return;
                if (plant) PlantFir(x,z);
                else FellFir(w,x,z);
                w.GoHome();
                return;
            }
            if (w.Task == Work.Out)
            {
                if (!Walk(w, s.X, s.Z + 1)) return;
                if (!s.Complete)
                {
                    if (w.Cargo == Good.Plank) s.Planks++;
                    if (w.Cargo == Good.Stone) s.Stones++;
                    w.Cargo = Good.None;
                    s.Progress = (s.Planks + s.Stones) / (float)(2 + StoneCost(s.Kind));
                    if (s.Stones < StoneCost(s.Kind)) { w.GoHome(); return; }
                }
                else
                {
                    if (w.Cargo != Good.None) s.Stores[(int)w.Cargo]++;
                    w.Cargo = Good.None;
                    if (s.Ready != Good.None) { Collect(w, s); return; }
                    if (w.Product == Good.Grain && !s.Sown)
                    {
                        if (GrainSeeds <= 0) { w.GoHome(); return; }
                        GrainSeeds--;
                        s.Sown = true;
                    }
                    if (w.Product == Good.Biscuit && s.Stores[(int)Good.Bread] < 2) { w.GoHome(); return; }
                }
                w.Task = Work.Processing;
                w.Timer = !s.Complete ? w.WorkTicks(Gear.Hammer,w.Gear == Gear.Hammer ? (w.IronTool ? 60 : 80) : 120)
                    : w.Product == Good.Biscuit ? 160 : 80;
                w.Status = !s.Complete ? "Building " + s.Kind : "Making " + w.Product;
                s.Status = w.Status;
                return;
            }
            if (--w.Timer > 0) return;
            if (!s.Complete)
            {
                w.Learn(Gear.Hammer);
                s.Progress = 1;
                s.Complete = true;
                w.GoHome();
                return;
            }
            Good input = Input(w.Product);
            if (input != Good.None) s.Stores[(int)input] -= w.Product == Good.Biscuit ? 2 : 1;
            s.Ready = w.Product;
            s.ReadyCount = w.Product == Good.Plank || w.Product == Good.Bread ? 2 : 1;
            Collect(w, s);
        }

        static void Collect(Worker w, Site s)
        {
            if (s.Sown && w.Product == Good.Grain)
            {
                s.Sown = false;
                w.CarriesSeed = true;
            }
            if (--s.ReadyCount == 0) s.Ready = Good.None;
            w.Cargo = w.Product;
            w.GoHome();
        }
    }
}
