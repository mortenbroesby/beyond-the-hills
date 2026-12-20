using System;
using System.Collections.Generic;

namespace Hills
{
    public enum Good { None, Log, Plank, Stone, Grain, Flour, Bread, Biscuit }
    public enum Kind { Hall, Woodcutter, Sawmill, Quarry, Farm, Windmill, Bakery, Cottage, Fishery, Warehouse, School }
    public enum Work { Idle, Out, Processing, Back, Recover, Manual, Chop, Replant, Rest, Sleeping, Visit, StrollHome, Sow, TendField, Harvest, Offering, Explore, Homeward, Fishing, Bridge, FetchLog, HaulLog, Standby, Studying }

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
        public Furnishing[] Floor=new Furnishing[RoomVisit.Cells];
        public bool Enterable => Complete && (Kind==Kind.Cottage || Kind==Kind.Hall ||
            Kind==Kind.Warehouse || Kind==Kind.Woodcutter || Kind==Kind.Sawmill);
        public List<PrivateChest> Chests=new List<PrivateChest>();
        public bool HasStore => Array.IndexOf(Floor,Furnishing.Store)>=0;
        public bool HasBelongings => Chests.Exists(c=>!c.Empty);
        public bool FixedChest(int cell) => Kind==Kind.Hall && (cell==RoomVisit.StoreCell || cell==RoomVisit.SecondStore);

        internal void Furnish()
        {
            if(!Enterable) return;
            if(Kind==Kind.Hall || Kind==Kind.Warehouse)
            {
                // Three pairs with clear aisles between the rows.
                for(int row=0;row<3;row++)
                {
                    Floor[RoomVisit.StoreCell+row*18]=Furnishing.Store;
                    Floor[RoomVisit.SecondStore+row*18]=Furnishing.Store;
                }
            }
            else if(Kind==Kind.Cottage)
            {
                Floor[18]=Floor[6]=Furnishing.Bed;
                Floor[79]=Furnishing.Store;
            }
            else Floor[15]=Furnishing.Store;
        }

        public int CrewLimit=1;
        public bool Forester = true;
        public const int NeedsCare=120, Ripe=240;
        public int[] Beds=new int[2];
        public bool SowFirst;
        public bool Sown => Beds[0]>0 || Beds[1]>0;
        public string Status = "Awaiting supplies";
        // Delivered stock is separate from the fraction of labour already fitted.
        public float Progress;
        public int Stage => Complete ? 4 : Progress<=0 ? 0 : Progress<1f/3 ? 1 : Progress<2f/3 ? 2 : 3;
        public string Phase => Stage switch {
            1 => "Foundation", 2 => "Timber frame", 3 => "Enclosure", _ => ""
        };
        // Inputs and outputs waiting at the gate. Conversion happens only when work completes.
        public Good Ready;
        public int ReadyCount;
        public const int LogCapacity=18;
        public int Logs => Stores[(int)Good.Log];
        public int[] Stores = new int[8];
    }

    [Serializable]
    public partial class Worker
    {
        public string Name, Status = "Available";
        public int Face, MissedMeals, Warnings;
        public int SiteIndex = -1;
        public float X, Z = 1;
        public float OffsetX, OffsetZ;
        public float FootX => X + OffsetX;
        public float FootZ => Z + OffsetZ;
        internal float DeltaX, DeltaZ;
        // Interpolation samples are transient, outside the serialized worker fields.
        public float PreviousFootX { get; private set; }
        public float PreviousFootZ { get; private set; }
        public bool HasPreviousFoot { get; private set; }

        public void SetPreviousFoot(float x, float z, bool visible = true)
        {
            PreviousFootX = x;
            PreviousFootZ = z;
            HasPreviousFoot = visible;
        }

        public void ClearPreviousFoot() => HasPreviousFoot = false;

        public Work Task;
        public Good Cargo, Product;
        public int Field, FishingSkill;
        public bool Catch, BorrowedHammer;
        public const int PickupDuration=9;
        public int BuildTicks, HammerPickup;
        public bool HasHammer => BorrowedHammer || Gear==Gear.Hammer;
        public bool Sunlight;
        public bool CarriesSeed, PersonalGrain, GardenHarvest;
        // The tool identifies the trade. Practice stays with the person.
        public const int Trained = 3;
        public int[] Practice = new int[4];
        internal void Learn(Gear trade) => Practice[(int)trade] = Math.Min(Trained,Practice[(int)trade]+1);
        public int WorkTicks(Gear trade,int ticks) =>
            Practice[(int)trade] == Trained ? ticks-ticks/10 : ticks;
        internal int Suitability(Gear trade) => trade == Gear.None ? 0 :
            Practice[(int)trade] + (Gear == trade ? (IronTool ? 10 : 5) : 0);
        public int Timer, PickupX, PickupZ;
        public List<int> Path = new List<int>();
        public int Steps, Cursor, Revision = -1;

        internal void GoHome()
        {
            Task = Work.Back;
            BuildTicks=HammerPickup=0;
            Status = BorrowedHammer ? "Returning hammer" : Catch ? "Bringing fish home" : Cargo == Good.None ? "Returning" : "Returning " + Cargo;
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
        public int Haulers=1;
        public bool Recipe, BakeBiscuits;
        public double Fraction;

        public Town()
        {
            Sites.Add(new Site { Kind = Kind.Hall, Complete = true, Progress = 1, Status = "Headquarters" });
            Sites[0].Furnish();
            Stock[(int)Good.Plank] = 3;
            Stock[(int)Good.Stone] = 2;
            foreach (string name in new[] { "Marta", "Liv", "Erik", "Signe", "Nils", "Ida", "Oskar", "Freja" })
                Workers.Add(new Worker { Name = name, Face = Workers.Count });
            OpenDay();
            Reveal(0,0,13);
            SpaceWorkers(true);
        }

        HallSupply Supply => new HallSupply(Stock, Sites, Workers, Recoveries);
        public int Available(Good g) => Stock[(int)g];
        public int Carried(Good g) => Supply.Carried(g);
        public int Reserved(Good g) => Supply.Reserved(g);
        public int BinLimit => Supply.BinLimit;
        public int Overflow => Supply.Overflow;
        public int SparePlanks => Supply.SparePlanks;
        bool CanSpendPlank(Kind kind) => Supply.CanSpendPlank(kind);

        public int FreeHammers
        {
            get
            {
                int count=2;
                foreach(var w in Workers) if(w.BorrowedHammer) count--;
                return count;
            }
        }

        public int Crew(int index)
        {
            int count=0;
            foreach(var w in Workers)
                if(w.SiteIndex==index && (w.Task==Work.Processing || w.Task==Work.Out)) count++;
            return count;
        }

        public bool SetCrew(int index,int count)
        {
            if(index<0 || index>=Sites.Count || Sites[index].Complete || count<1 || count>3) return false;
            Sites[index].CrewLimit=count;
            // Keep workers already at the wall ahead of helpers still on the road.
            foreach(var w in Workers)
                if(w.SiteIndex==index && w.Task==Work.Processing && --count<0) w.GoHome();
            foreach(var w in Workers)
                if(w.SiteIndex==index && w.Task==Work.Out && --count<0) w.GoHome();
            return true;
        }

        public bool Take(Good g, int count)
        {
            if (count < 0 || count > Available(g)) return false;
            Stock[(int)g] -= count;
            return true;
        }

        public static int StoneCost(Kind kind) => ConstructionPlanner.StoneCost(kind);

        public bool CanPlace(Kind kind, int x, int z)
        {
            if (!HallReady || kind <= Kind.Hall || kind > Kind.School || x <= -Radius || x >= MaxCoord || z <= -Radius || z >= MaxCoord) return false;
            if(!Unlocked(kind) || (kind==Kind.School && SchoolIndex>=0)) return false;
            if(AcrossRiver(x,z)) return false;
            if(kind==Kind.Fishery && !Shore(x,z,6,out _,out _)) return false;
            var yard = Yard(x, z);
            var body = Body(x, z);
            for(int j=Parent(yard.GZ);j<=Parent(yard.MaxGZ);j++)
                for(int i=Parent(yard.GX);i<=Parent(yard.MaxGX);i++)
                    if(!Known(i,j) || RiverStrip(i,j) || (i==KeeperX && j==KeeperZ)) return false;
            if (!LevelYard(x,z) || SiteIn(yard, true) || PlotIn(yard)) return false;
            for (int pz = Parent(body.GZ); pz <= Parent(body.MaxGZ); pz++)
                for (int px = Parent(body.GX); px <= Parent(body.MaxGX); px++)
                    if (Road(px, pz)) return false;
            foreach(var place in Places)
                if(body.Overlaps(StepArea(place.X,place.Z))) return false;
            foreach (Recovery r in Recoveries)
                if (body.Overlaps(StepArea(r.X, r.Z))) return false;
            foreach (Worker w in Workers)
            {
                if (w.Task == Work.Recover && body.Overlaps(StepArea(w.PickupX, w.PickupZ))) return false;
                if (body.CrowdsWall(w.X,w.Z) || body.CrowdsWall(w.FootX,w.FootZ)) return false;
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
        public bool Planning => Steward >= 0 && !Temporary;

        public bool SetPlanning(bool enabled)
        {
            if (enabled && Steward < 0)
                return Appoint(Workers.FindIndex(w => !w.Adventurer && !Travelling(w) && (Controlled < 0 || Workers[Controlled] != w)));
            Temporary = !enabled && Steward >= 0;
            return true;
        }

        public bool Appoint(int index)
        {
            if (index < 0 || index >= Villagers || index == Controlled || Travelling(Workers[index])) return false;
            Temporary = false;
            if (Steward != index) PlanningTicks = 0;
            Steward = index;
            return true;
        }

        public void TakeCharge(bool temporary = false)
        {
            ReleaseControl();
            Temporary = temporary && Steward >= 0;
            if (!Temporary)
            {
                Steward = -1;
                PlanningTicks = 0;
            }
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
            if (index <= 0 || index >= Sites.Count || !Sites[index].Complete || Sites[index].HasBelongings) return false;
            RemoveSite(index);
            return true;
        }

        void RemoveSite(int site)
        {
            if (Planning) { Steward = -1; PlanningTicks = 0; } // Veto new orders without recalling the resident.
            Site s = Sites[site];
            foreach (Worker w in Workers)
            {
                if (w.SiteIndex == site) w.GoHome();
                else if (w.SiteIndex > site) w.SiteIndex--;
            }
            if(s.Kind==Kind.Farm) foreach(int bed in s.Beds) if(bed>0) GrainSeeds++;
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

        // A 1× wall second advances five sixths of a valley second. Keep all
        // production, travel and hunger on the same deterministic 20 Hz clock.
        public const float ClockRate = 5f/6f;
        public static int NormalSeconds(int ticks) => (ticks*6+99)/100;

        public ConstructionChanges Tick(float seconds,float steerX=0,float steerZ=0)
        {
            if (float.IsNaN(seconds) || seconds > 86400 || seconds < 0) throw new ArgumentOutOfRangeException(nameof(seconds));
            var changes = new ConstructionChanges();
            Fraction += seconds * 20f;
            while (Fraction >= 1)
            {
                Fraction--;
                DailyLife();
                GrowPlots();
                GrowFields();
                PlanConstruction(ref changes);
                foreach (Worker w in Workers)
                {
                    w.SetPreviousFoot(w.FootX, w.FootZ, w.Task != Work.Sleeping);
                    float x = w.X, z = w.Z;
                    Step(w,steerX,steerZ,ref changes);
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
                DispatchTimber();
                reserveCrew=Haulers>0 && WorkingPopulation>1 &&
                    Sites.Exists(s=>s.Kind==Kind.Woodcutter && s.Complete && !s.Suspended) &&
                    Sites.Exists(s=>s.Kind==Kind.Sawmill && s.Complete && !s.Suspended);
                if (!HallReady) Assign(0);
                if (Priority > 0) Assign(Priority);
                for (int i = 1; i < Sites.Count; i++)
                    if (i != Priority) Assign(i);
                StartVisit();
            }
            return changes;
        }

        static Good Output(Kind kind) => kind switch
        {
            Kind.Woodcutter => Good.Log,
            Kind.Quarry => Good.Stone,
            Kind.Sawmill => Good.Plank,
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

        public int HaulerLimit => Math.Max(1,WorkingPopulation-1);

        public bool IsHauler(Worker worker)
        {
            int remaining=Math.Min(Haulers,HaulerLimit);
            for(int i=Villagers-1;i>=0 && remaining>0;i--)
            {
                if(i==Controlled) continue;
                if(Workers[i]==worker) return true;
                remaining--;
            }
            return false;
        }

        Site LogSource(Worker w) => Sites.Find(s=>s.X==w.PickupX && s.Z==w.PickupZ &&
            s.Kind==Kind.Woodcutter && s.Complete);

        void DispatchTimber()
        {
            if(Haulers==0 || Available(Good.Log)>0 || Available(Good.Plank)>=BinLimit) return;
            int free=Math.Min(Haulers,HaulerLimit);
            foreach(var w in Workers)
                if(w.Task==Work.FetchLog || w.Task==Work.HaulLog) free--;
            for(int i=1;i<Sites.Count && free>0;i++)
            {
                var mill=Sites[i];
                if(mill.Kind!=Kind.Sawmill || !mill.Complete || mill.Suspended || mill.Logs>0 || mill.Ready!=Good.None) continue;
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
                    int available=shed.Logs;
                    foreach(var w in Workers)
                        if(w.Task==Work.FetchLog && w.PickupX==shed.X && w.PickupZ==shed.Z) available--;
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

        public bool CanDeliverLog(Site s)
        {
            if(!AtGate(s) || s.Suspended || Workers[Controlled].Count(Good.Log)==0) return false;
            if(s.Kind==Kind.Warehouse)
            {
                int spaceLeft=BinLimit-Available(Good.Log);
                foreach(var carrier in Workers)
                    if(carrier.Task==Work.Back && carrier.Cargo==Good.Log) spaceLeft--;
                return spaceLeft>0;
            }
            if(s.Kind!=Kind.Woodcutter && s.Kind!=Kind.Sawmill) return false;
            int space=(s.Kind==Kind.Woodcutter ? Site.LogCapacity : 1)-s.Logs;
            int index=Sites.IndexOf(s);
            foreach(var w in Workers)
                if(w.SiteIndex==index && (w.Task==Work.Chop || w.Task==Work.FetchLog || w.Cargo==Good.Log)) space--;
            return space>0;
        }

        public bool DeliverLog(Site s)
        {
            if(!CanDeliverLog(s)) return false;
            var slots=Workers[Controlled].Slots;
            int i=Array.FindIndex(slots,p=>p.Good==Good.Log && p.Fresh>0);
            if(i<0) i=Array.FindIndex(slots,p=>p.Good==Good.Log);
            FirSeeds+=slots[i].Remove(1).Fresh;
            if(s.Kind==Kind.Warehouse) Stock[(int)Good.Log]++;
            else s.Stores[(int)Good.Log]++;
            return true;
        }

        public bool TakeLog(Site s)
        {
            if(!AtGate(s) || s.Kind!=Kind.Woodcutter || s.Logs<=0 || !Workers[Controlled].Add(Good.Log)) return false;
            s.Stores[(int)Good.Log]--;
            return true;
        }

        bool reserveCrew;
        void Assign(int index)
        {
            Site s = Sites[index];
            if (s.Suspended) { RecordOven(s,Oven.Paused); return; }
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
            Gear trade = !s.Complete ? Gear.Hammer : s.Kind==Kind.Woodcutter ? Gear.Axe : Gear.None;
            bool fishing=s.Complete && s.Kind==Kind.Fishery;
            Worker free = null;
            int assigned=0;
            bool staged=!s.Complete && s.Planks>0 && s.Stones>=StoneCost(s.Kind);
            foreach (Worker w in Workers)
            {
                if(w.SiteIndex==index && w.Task!=Work.Visit && w.Task!=Work.Sleeping && w.Task!=Work.Rest &&
                    (!staged || ++assigned>=s.CrewLimit))
                {
                    RecordOven(s,w.Task==Work.Processing ? Oven.Baking :
                        w.Cargo==Good.Flour ? Oven.Delivery : Oven.Collection);
                    return;
                }
                if (w.Task == Work.Idle && (!reserveCrew || !IsHauler(w)) && (free == null || (fishing ? w.FishingSkill>free.FishingSkill : w.Suitability(trade)>free.Suitability(trade)))) free = w;
            }

            if(fishing) { StaffHut(s,index,free); return; }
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
                product = Output(s.Kind);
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
                    Good input = Input(product);
                    if (s.Stores[(int)input] < (product == Good.Biscuit ? 2 : 1)) load = input;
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
                worker.Timer = VillageWork(worker,worker.Timer);
                worker.Status = task == Work.Chop ? "Felling a fir" : "Planting a fir";
                shed.Status = worker.Name + " · " + worker.Status;
            }

            if (shed.Forester && FirSeeds > 0 && Trees.Count < 3)
                for (int r = 2; r <= 5; r++)
                    for (int x = shed.X-r; x <= shed.X+r; x++)
                        for (int z = shed.Z-r; z <= shed.Z+r; z++)
                        {
                            if (Math.Abs(x-shed.X)!=r && Math.Abs(z-shed.Z)!=r) continue;
                            if (AcrossRiver(x,z) || !GardenGround(x,z) || PlotIn(StepArea(x,z)) || Claimed(x,z)) continue;
                            Send(Work.Replant,x,z);
                            return true;
                        }

            Plot closest = null;
            int best = int.MaxValue;
            foreach (Plot tree in Trees)
            {
                int x = Parent(tree.GX), z = Parent(tree.GZ);
                int distance = Math.Abs(x-shed.X) + Math.Abs(z-shed.Z);
                if (!tree.Ripe || distance >= best || AcrossRiver(x,z) || Claimed(x,z)) continue;
                best = distance;
                closest = tree;
            }
            if (closest == null) return false;
            Send(Work.Chop,Parent(closest.GX),Parent(closest.GZ));
            return true;
        }

        void Step(Worker w,float steerX,float steerZ,ref ConstructionChanges changes)
        {
            if (w.Task == Work.Manual)
            {
                if (steerX == 0 && steerZ == 0) TendGarden(w);
                StepControl(w,steerX,steerZ);
                return;
            }
            if (w.Task == Work.Studying)
            {
                Site school=Sites[w.SiteIndex];
                if (!school.Complete || school.Suspended) { w.GoHome(); return; }
                if (!Walk(w,school.X,school.Z+1)) return;
                w.Status="Studying";
                if (++StudyProgress[(int)Topic]==StudyCost(Topic))
                {
                    if(QueuedStudy<0) w.GoHome();
                    else { Topic=(Study)QueuedStudy; QueuedStudy=-1; }
                }
                return;
            }
            if (w.Task == Work.Standby || w.Task == Work.Idle || w.Task == Work.Sleeping) return;
            if (w.Task == Work.Visit) { Visit(w); return; }
            if (w.Task == Work.Rest)
            {
                Site home = Sites[w.SiteIndex];
                if (Walk(w,home.X,home.Z+1))
                {
                    w.Task = Work.Sleeping;
                    w.Status = w.SiteIndex == 0 ? "Sleeping on the hall floor" : "Asleep at home";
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
            if(w.Task==Work.Bridge) { FitBridge(w,ref changes); return; }
            if(w.Task==Work.Fishing) { Cast(w); return; }
            if(w.Task==Work.Explore) { ExploreValley(w); return; }
            if (w.Task == Work.Back || w.Task == Work.StrollHome || w.Task==Work.Homeward)
            {
                if (!Walk(w, 0, 1)) return;
                w.BorrowedHammer=false;
                if(w.Task==Work.Homeward) DeliverFind();
                if(w.Catch) { Fish++; w.Catch=false; }
                if (w.Cargo != Good.None) Stock[(int)w.Cargo]++;
                // Only freshly harvested loads include seed. A returned delivery or
                // salvaged log must never replenish seed a second time.
                if (w.CarriesSeed)
                {
                    if (w.Cargo == Good.Grain)
                    {
                        GrainSeeds++;
                        if (w.GardenHarvest) { GardenSeeds++; w.GardenHarvest = false; }
                        if (!w.PersonalGrain) KeeperAwake=true;
                    }
                    if (w.PersonalGrain) { DeliveredGrain = true; w.PersonalGrain = false; }
                    if (w.Cargo == Good.Log) FirSeeds++;
                    w.CarriesSeed = false;
                }
                w.Cargo = Good.None;
                if (Controlled >= 0 && Workers[Controlled] == w) BeginManual(w);
                else if(w.Adventurer) w.StandBy();
                else
                {
                    w.Task = Work.Idle;
                    w.Status = "Available";
                }
                return;
            }

            if(w.Task==Work.Offering) { VisitKeeper(w); return; }
            Site s = Sites[w.SiteIndex];
            if(w.Task==Work.FetchLog)
            {
                var shed=LogSource(w);
                if(shed==null || shed.Suspended || shed.Logs==0) { w.GoHome(); return; }
                if(!Walk(w,shed.X,shed.Z+1)) return;
                shed.Stores[(int)Good.Log]--;
                w.Cargo=Good.Log;
                w.Task=Work.HaulLog;
                w.Revision=-1;
                s.Status=w.Status="Hauling to sawmill";
                return;
            }
            if(w.Task==Work.HaulLog)
            {
                if(!Walk(w,s.X,s.Z+1)) return;
                s.Stores[(int)Good.Log]++;
                w.Cargo=Good.None;
                w.GoHome();
                return;
            }
            if(w.Task==Work.Sow || w.Task==Work.TendField || w.Task==Work.Harvest) { WorkField(w,s); return; }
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
                if (plant) { PlantFir(x,z); w.GoHome(); return; }
                FellFir(w,x,z);
                w.Task=Work.Out;
                w.Revision=-1;
                s.Status=w.Status="Carrying to rack";
                return;
            }
            if (w.Task == Work.Out)
            {
                if(w.HammerPickup>0) { w.HammerPickup--; return; }
                if (!Walk(w, s.X, s.Z + 1)) return;
                if(s.Complete && s.Kind==Kind.Woodcutter)
                {
                    s.Stores[(int)Good.Log]++;
                    w.Cargo=Good.None;
                    if(w.CarriesSeed) FirSeeds++;
                    w.CarriesSeed=false;
                    w.GoHome();
                    return;
                }
                if (!s.Complete)
                {
                    if (w.Cargo == Good.Plank) s.Planks++;
                    if (w.Cargo == Good.Stone) s.Stones++;
                    w.Cargo = Good.None;
                    if (s.Stones < StoneCost(s.Kind)) { w.GoHome(); return; }
                }
                else
                {
                    if (w.Cargo != Good.None) s.Stores[(int)w.Cargo]++;
                    w.Cargo = Good.None;
                    if (s.Ready != Good.None) { Collect(w, s); return; }
                    if (w.Product == Good.Biscuit && s.Stores[(int)Good.Bread] < 2) { w.GoHome(); return; }
                }
                w.Task = Work.Processing;
                w.Timer = !s.Complete ? w.WorkTicks(Gear.Hammer,w.Gear == Gear.Hammer ? (w.IronTool ? 60 : 80) : w.BorrowedHammer ? 120 : 360)
                    : w.Product == Good.Biscuit ? 160 : 80;
                w.Timer = VillageWork(w,w.Timer);
                if (s.Complete) w.Status="Making "+w.Product;
                else
                {
                    w.BuildTicks=w.Timer;
                    w.Timer=Math.Max(1,(int)Math.Round(w.Timer*(1-s.Progress)));
                    w.Status=w.HasHammer ? "Hammering · "+s.Kind : "By hand · slow";
                }
                s.Status = s.Complete ? w.Status : w.Name+" building";
                return;
            }
            if (!s.Complete)
            {
                if (w.Task!=Work.Processing || s.Suspended || s.Planks<1 || s.Stones<StoneCost(s.Kind)) return;
                if (!Walk(w,s.X,s.Z+1)) return;
                s.Progress+=1f/w.BuildTicks;
                w.Timer--;
                if(s.Progress<.99999f) return;
                s.Progress=1;
                s.Complete=true;
                s.Furnish();
                if(s.Kind==Kind.Hall)
                {
                    s.Status="Headquarters";
                    changes.HallCompleted=true;
                }
                int finished=w.SiteIndex;
                foreach(var builder in Workers)
                {
                    if(builder.SiteIndex!=finished) continue;
                    if(builder.Task==Work.Processing) builder.Learn(Gear.Hammer);
                    if(builder.Task==Work.Processing || builder.Task==Work.Out) builder.GoHome();
                }
                return;
            }
            if (--w.Timer > 0) return;
            Good input = Input(w.Product);
            if (input != Good.None) s.Stores[(int)input] -= w.Product == Good.Biscuit ? 2 : 1;
            s.Ready = w.Product;
            s.ReadyCount = w.Product == Good.Plank || w.Product == Good.Bread ? 2 : 1;
            if((w.Product==Good.Plank && Learned(Study.Sawing)) ||
                (w.Product==Good.Flour && Learned(Study.Milling))) s.ReadyCount++;
            if(w.Product==Good.Bread) Today.Baked+=s.ReadyCount;
            if(w.Product==Good.Biscuit) Today.Biscuits+=2;
            if(w.Product==Good.Plank && MillGifts>0) { s.ReadyCount++; MillGifts--; }
            Collect(w, s);
        }

        static void Collect(Worker w, Site s)
        {
            if (--s.ReadyCount == 0) s.Ready = Good.None;
            w.Cargo = w.Product;
            w.GoHome();
        }
    }
}
