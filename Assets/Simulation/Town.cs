using System;
using System.Collections.Generic;

namespace Hills
{
    public enum Good { None, Log, Plank, Stone, Grain, Flour, Bread, Copper, Zinc, Gold }
    public enum Kind { Hall, Woodcutter, Sawmill, Quarry, Farm, Windmill, Bakery, Cottage, Fishery, Warehouse, School, Kiln, Blacksmith, Carpenter, HaulingPost, Tavern, Forester, FamilyCottage, Longhouse, LoftHouse, Forager }
    public enum Work { Idle, Out, Processing, Back, Recover, Manual, Chop, Replant, Rest, Sleeping, Visit, StrollHome, Till, Sow, TendField, Harvest, Explore, Homeward, Fishing, Bridge, FetchLog, HaulLog, Standby, Studying, Fire, Joinery, DeliverFurniture, Gather, FetchHall, Forage, Garden, Dismantle, FetchFood, DeliverFood, CarrySheaf, Square, Bonfire, Bench, ToWorkshop, Engineer, FetchFuel, DeliverFuel, FitRoom, WildBerries, Recreation, KitchenHarvest }

    [Serializable]
    public class Recovery
    {
        public int X, Z;
        public Good Good;
        public PackSlot Freight;
        public bool Furniture, Salvage;
        public int Wait;
        public int Units => Freight.Empty ? 1 : Freight.Count;
    }

    [Serializable]
    public partial class Site
    {
        public int Number;
        public Kind Kind;
        public int X, Z, Planks, Stones;
        public bool Foundation;
        public int Facing;
        public int GateX => Town.GateX(X,Facing,Kind);
        public int GateZ => Town.GateZ(Z,Facing,Kind);
        public long ResidentFaces; // One bit per stable villager face.
        public int HutFace=-1, HarvestFace=-1, NextFarmer, Baskets;
        public List<BerryPatch> Patches=new List<BerryPatch>();
        public bool Complete, Suspended;
        public bool Furnished, SupplyHall;
        public static int CapacityOf(Kind kind) => BuildingLayout.For(kind).Beds;
        public bool IsHome => CapacityOf(Kind)>0;
        public int HomeBeds => Complete && !PersonalHome ? CapacityOf(Kind) : 0;
        public int Occupants
        {
            get
            {
                int count=0;
                for(long mask=ResidentFaces;mask!=0;mask&=mask-1) count++;
                return count;
            }
        }
        public int Gatherings;
        // Shared by storage, pathfinding and the cutaway. Odd widths centre the doorway.
        BuildingLayout Layout => BuildingLayout.For(Kind);
        public int Levels => Layout.Levels;
        public int RoomWidth => Layout.RoomWidth;
        public int RoomRows => Layout.RoomRows;
        public int StoreCell => RoomWidth+1;
        public int SecondStore => 2*RoomWidth-3;
        public Furnishing[] Floor=new Furnishing[RoomVisit.MaxCells];
        public bool Outdoor => Layout.Outdoor;
        public bool Enterable => Complete && !Outdoor;
        public List<RoomChest> Chests=new List<RoomChest>();
        public bool HasStore => Array.IndexOf(Floor,Furnishing.Store)>=0;
        public bool HasBelongings => Chests.Exists(c=>Floor[c.Cell]==Furnishing.Chest && !c.Empty);
        public bool FixedChest(int cell) => Kind==Kind.Hall && (cell==StoreCell || cell==SecondStore);

        internal void Furnish()
        {
            if(!Complete) return;
            if(Kind==Kind.Hall || Kind==Kind.Warehouse)
            {
                // Three pairs with clear aisles between the rows.
                for(int row=0;row<3;row++)
                {
                    Floor[StoreCell+row*2*RoomWidth]=Furnishing.Store;
                    Floor[SecondStore+row*2*RoomWidth]=Furnishing.Store;
                }
            }
            else if(Kind==Kind.Longhouse)
            {
                // Three pairs face the length of the common room.
                for(int pair=0;pair<3;pair++)
                {
                    Floor[1+pair*6]=Floor[4+pair*6]=Furnishing.Bed;
                }
                Floor[4*RoomWidth+RoomWidth/2]=Furnishing.Store;
            }
            else if(Kind==Kind.LoftHouse)
            {
                int cells=RoomWidth*RoomRows;
                Array.Resize(ref Floor,Levels*cells);
                for(int level=0;level<Levels;level++)
                {
                    int start=level*cells;
                    Floor[start+1]=Floor[start+RoomWidth-3]=Furnishing.Bed;
                    Floor[start+5*RoomWidth+level*4]=Furnishing.Store;
                }
            }
            else if(Kind==Kind.FamilyCottage)
            {
                // A central aisle leads to two beds along each side.
                Floor[0]=Floor[RoomWidth-2]=Furnishing.Bed;
                Floor[4*RoomWidth]=Floor[5*RoomWidth-2]=Furnishing.Bed;
                Floor[StoreCell+3]=Furnishing.Store;
            }
            else if(Kind==Kind.Cottage)
            {
                Floor[18]=Floor[6]=Furnishing.Bed;
                Floor[79]=Furnishing.Store;
            }
            else if(Kind==Kind.Woodcutter || Kind==Kind.Sawmill) Floor[SecondStore]=Furnishing.Store;
            for(int i=0;i<Floor.Length;i++)
                if(Floor[i]==Furnishing.Store && !Chests.Exists(c=>c.Cell==i))
                    Chests.Add(new RoomChest { Cell=i });
        }

        public int CrewLimit=1, BuildPriority;
        [NonSerialized] internal int BlockedAtRevision=-1, ReachableAtRevision=-1;
        public bool BatchOrdered;
        public const int NeedsCare=120, Ripe=240;
        public int[] Beds=Array.Empty<int>();
        public bool SowFirst;
        public bool Sown => Array.Exists(Beds,n=>n>0);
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
        public bool NextBreadBonus;
        public bool RichPairReady;
        public int StockTarget, MadeToday;
        public bool HasOrders => Complete && Kind is Kind.Woodcutter or Kind.Sawmill or Kind.Quarry or Kind.Farm or Kind.Windmill or Kind.Bakery;
        public bool SharedRoute => HasOrders && Kind!=Kind.Quarry;
        public int MaxTarget => Kind==Kind.Woodcutter ? LogCapacity : 128;
        public const int LogCapacity=18;
        public int Logs => Stores[(int)Good.Log];
        public int[] Stores = new int[ProductionCatalog.GoodSlots];
    }

    [Serializable]
    public partial class Worker
    {
        public string Name, Status = "Available";
        public int Face, MissedMeals, Warnings;
        public MealRecord Meals;
        public int SharedDay;
        public bool Toasted, ReliefUsed;
        public int SiteIndex = -1;
        public float X, Z = 1;
        public float OffsetX, OffsetZ;
        public const int ArrivalLimit=12;
        public int ArrivalTicks;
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
        public bool CartLog, PairedStone, SalvagedSet, Salvaging;
        public PackSlot Freight;
        public MetalLoad Metal;
        public int LoadCount => Cargo==Good.None ? 0 : CartLog || PairedStone ? 2 : Freight.Empty ? 1 : Freight.Count;
        public int Field, FishingSkill;
        public bool Catch, BorrowedHammer;
        public const int PickupDuration=9;
        public int BuildTicks, HammerPickup;
        public bool HasHammer => BorrowedHammer || Gear==Gear.Hammer;
        public bool CarriesSeed, PersonalGrain, GardenHarvest;
        // The tool identifies the trade. Practice stays with the person.
        public const int Trained = 3;
        public int[] Practice = new int[4];
        internal void Learn(Gear trade) => Practice[(int)trade] = Math.Min(Trained,Practice[(int)trade]+1);
        public int WorkTicks(Gear trade,int ticks)
        {
            if(Gear==trade && Fitted==Fitting.Brass) ticks=GripTicks(ticks);
            if(Carpenter && trade==Gear.Hammer) return ticks-ticks/5;
            return Practice[(int)trade] == Trained ? ticks-ticks/10 : ticks;
        }
        static int GripTicks(int ticks) => (ticks*4+2)/5;
        public int QuarryTicks(int ticks) => Fitted==Fitting.Brass && Gear==Gear.Pickaxe
            ? GripTicks(PickTicks(ticks)) : PickTicks(ticks);
        internal int Suitability(Gear trade) => trade == Gear.None ? 0 :
            Practice[(int)trade] + (Gear == trade ? (Fitted!=Fitting.None ? 3 : 0) + (IronTool ? 10 : CopperTool ? 8 : 5) : 0);
        public bool Basket;
        public WoodLoad WoodBasket;
        // One-based crew position. The trip stays with its carrier through reassignment.
        public int HaulSlot, HaulTrip;
        public PlotKind GardenJob;
        public int Timer, PickupX, PickupZ;
        public bool TimedOuting;
        public List<int> Path = new List<int>();
        public int Steps, Cursor, RunRemainder, Revision = -1;

        internal void GoHome()
        {
            if(Cargo==Good.None && !Basket) HaulTrip=0;
            Task = Work.Back;
            ReturningFromInn=false;
            TimedOuting=false;
            BuildTicks=HammerPickup=0;
            SawBoost=SawRemainder=0;
            Status = Basket ? "Carrying berries" : BorrowedHammer ? "Returning hammer" : Catch ? "Bringing fish home" : Cargo == Good.None ? "Returning" : "Returning " + Cargo;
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
        // Outdoor camp and overflow. Index zero is ore, which has no Good code.
        public int[] Loose = new int[ProductionCatalog.GoodSlots];
        public int Priority, HaulPriority;
        public int Haulers=1;
        public double Fraction;

        public int LastSiteNumber;

        public void RegisterSite(Site site)
        {
            site.Number=++LastSiteNumber;
            Sites.Add(site);
        }

        public bool ValidSiteNumbers()
        {
            if(LastSiteNumber==int.MaxValue || LastSiteNumber<0) return false;
            if(Sites.Count==0) return SeekingHome;
            if(Sites[0].Number!=1 && !SoloJourney && !FoundedVillage) return false;
            if(Sites[0].Number<1) return false;
            for(int i=1;i<Sites.Count;i++)
                if(Sites[i].Number<=Sites[i-1].Number) return false;
            return Sites[Sites.Count-1].Number<=LastSiteNumber;
        }

        public Town()
        {
            RegisterSite(new Site { Kind = Kind.Hall, Complete = true, Progress = 1, Status = "Headquarters" });
            Sites[0].Furnish();
            Supply.Deposit(Good.Plank,PartyPlanks);
            Supply.Deposit(Good.Stone,PartyStone);
            for(int i=0;i<Worker.AstridFace;i++)
                Workers.Add(new Worker { Name=Residents[i][0], Face=i });
            OpenDay();
            Reveal(0,0,13);
            SpaceWorkers(true);
        }

        HallSupply Supply => new HallSupply(Loose, Sites, Workers, Recoveries);
        public int Available(Good g) => g==Good.None ? 0 : Supply.Available(g);
        public int Carried(Good g) => Supply.Carried(g);
        public int Reserved(Good g) => Supply.Reserved(g,Machines);
        public int PublicSlots => Supply.PublicSlots;
        public int SpaceFor(Good g) => Supply.SpaceFor(g);
        public void SetStock(Good g,int amount)
        {
            if(amount<0) throw new ArgumentOutOfRangeException(nameof(amount));
            int diff=amount-Supply.Available(g);
            if(diff>0) Supply.Deposit(g,diff);
            if(diff<0) Supply.Withdraw(g,-diff);
        }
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
            Supply.Withdraw(g,count);
            return true;
        }

        public static int StoneCost(Kind kind) => ProductionCatalog.Building(kind).Stone;

        // Keep three complete tiles between the two yards, including their entrance rows.
        // Roads and other buildings can still use the gap.
        public bool TooCloseToHall(int x,int z,int facing)
        {
            if(Sites.Count==0) return false;
            var hall=Yard(HallX,HallZ,Kind.Hall,Sites[0].Facing);
            const int gap=3*Subdivisions;
            var buffer=new GridFootprint(hall.GX-gap,hall.GZ-gap,hall.Width+2*gap,hall.Height+2*gap);
            return buffer.Overlaps(Yard(x,z,Kind.Sawmill,facing));
        }

        public bool CanPlace(Kind kind, int x, int z, int facing=0) => CanPlace(kind,x,z,facing,out _);

        public bool CanPlace(Kind kind,int x,int z,int facing,out bool blockedAccess,bool allowClearing=false) =>
            CheckPlacement(kind,x,z,facing,out blockedAccess,allowClearing,false);

        bool CheckPlacement(Kind kind,int x,int z,int facing,out bool blockedAccess,bool allowClearing,bool grading,int? cutLevel=null)
        {
            blockedAccess=false;
            if ((uint)facing>3 || !HallReady || kind <= Kind.Hall || kind > Kind.Forager || !YardInBounds(x,z,kind,facing)) return false;
            if(kind==Kind.HaulingPost && PostIndex>=0) return false;
            if(kind==Kind.Sawmill && TooCloseToHall(x,z,facing)) return false;
            if(!Unlocked(kind) || (kind==Kind.School && SchoolIndex>=0)) return false;
            if(AcrossRiver(x,z) || NearBridge(x,z,kind,facing)) return false;
            if(kind==Kind.Fishery && !Shore(x,z,HutRange,out _,out _)) return false;
            return ClearYard(x,z,facing,Cell(Sites[0].GateX,Sites[0].GateZ),out blockedAccess,kind,allowClearing:allowClearing,grading:grading,cutLevel:cutLevel);
        }

        public bool YardInBounds(int x,int z,Kind kind=Kind.Hall,int facing=0)
        {
            if(x< -MapRadius || x>MapMaxCoord || z< -MapRadius || z>MapMaxCoord) return false;
            var yard=Yard(x,z,kind,facing);
            return Parent(yard.GX)>=-MapRadius && Parent(yard.MaxGX)<=MapMaxCoord &&
                Parent(yard.GZ)>=-MapRadius && Parent(yard.MaxGZ)<=MapMaxCoord;
        }

        bool ClearYard(int x,int z,int facing,int anchor,out bool blockedAccess,Kind kind=Kind.Hall,bool replaceStop=false,bool allowClearing=false,bool grading=false,int? cutLevel=null)
        {
            blockedAccess=false;
            var yard = Yard(x,z,kind,facing);
            var body = Body(x,z,facing,kind);
            for(int j=Parent(yard.GZ);j<=Parent(yard.MaxGZ);j++)
                for(int i=Parent(yard.GX);i<=Parent(yard.MaxGX);i++)
                    if(!Known(i,j) || RiverStrip(i,j)) return false;
            if (!grading && !LevelYard(x,z,kind,facing) || CrowdsSquare(yard) || SiteIn(yard, true,replaceStop) || PoleIn(yard) || MachineIn(yard) || PlotIn(yard,allowClearing:allowClearing) || allowClearing && PatchIn(yard)) return false;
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
            var routes=navigation ??= new RouteSearch();
            if(!routes.BeginAccess(this,anchor,body,replaceStop)) { blockedAccess=true; return false; }
            bool Accessible(int cell) => routes.ConnectDoor(this,cell,yard,cutLevel);
            blockedAccess=!Accessible(Cell(GateX(x,facing,kind),GateZ(z,facing,kind)));
            for(int i=SoloCabin ? 0 : 1;i<Sites.Count && !blockedAccess;i++)
                blockedAccess=!Accessible(Cell(Sites[i].GateX,Sites[i].GateZ));
            if(SquareOpen && !blockedAccess) blockedAccess=!Accessible(Cell(SquareX,SquareZ));
            if(BonfireOpen && !blockedAccess) blockedAccess=!Accessible(Cell(BonfireX,BonfireZ));
            foreach(var m in Machines)
                if(!blockedAccess) blockedAccess=!Accessible(Cell(m.X,m.GateZ));
            if(OpenMeadow && !blockedAccess)
                blockedAccess=!Accessible(Cell(BakerX,BakerZ+1)) || !Accessible(Cell(InnX,InnZ+1)) ||
                    !Accessible(Cell(MillX,MillZ+1)) ||
                    !PartRecovered && !Accessible(Cell(PartX,PartZ));
            return !blockedAccess;
        }

        public bool Place(Kind kind, int x, int z, int facing=0)
        {
            return OrderBuilding(kind,x,z,facing,null);
        }

        // Only an explicit player order carries a list of scenery to clear.
        public bool OrderBuilding(Kind kind,int x,int z,int facing,List<BrushCell> scenery,bool foundation=false)
        {
            if(foundation)
            {
                if(!SlopeOptions(x,z,kind,facing,scenery!=null).support) return false;
            }
            else if(!CanPlace(kind,x,z,facing,out _,allowClearing:scenery!=null)) return false;
            var site=new Site { Foundation=foundation,Kind=kind,X=x,Z=z,Facing=facing,OtherTarget=kind==Kind.Quarry ? 2 : 0 };
            if(scenery!=null)
            {
                var yard=Yard(x,z,kind,facing);
                foreach(var cell in scenery)
                {
                    if(!Inside(cell.X,cell.Z) || !yard.Contains(Fine(cell.X),Fine(cell.Z)) || site.Awaiting(cell.X,cell.Z)) return false;
                    site.Brush.Add(cell);
                }
                foreach(var tree in Trees)
                {
                    int tx=Parent(tree.GX),tz=Parent(tree.GZ);
                    if(yard.Contains(tree.GX,tree.GZ) && !site.Awaiting(tx,tz))
                        site.Brush.Add(new BrushCell(tx,tz));
                }
                if(site.Clearing) site.Status="Waiting for clearing";
            }
            RegisterSite(site);
            MapRevision++;
            return true;
        }

        public int Steward = -1;
        public int PlanningTicks;
        public bool Planning => Steward >= 0 && !Temporary;

        public bool PausePlanning()
        {
            if(!Planning) return false;
            Temporary=true;
            return true;
        }

        public bool SetPlanning(bool enabled)
        {
            if (enabled && Steward < 0)
            {
                // Prefer Liv even after a departure changes the roster order.
                if (Appoint(Workers.FindIndex(w => w.Face == MayorSlot))) return true;
                return Appoint(Workers.FindIndex(w => !w.Adventurer && !Travelling(w) && (Controlled < 0 || Workers[Controlled] != w)));
            }
            Temporary = false;
            if (!enabled)
            {
                Steward = -1;
                PlanningTicks = 0;
            }
            return true;
        }

        public bool Appoint(int index)
        {
            if (index < 0 || index >= Adults || index == Controlled || Travelling(Workers[index])) return false;
            Temporary = false;
            if (Steward != index) PlanningTicks = 0;
            Steward = index;
            return true;
        }

        public void TakeCharge(bool temporary = false)
        {
            ReleaseControl();
            if (temporary && Steward >= 0) Temporary = true;
            else SetPlanning(false);
        }

        public void Prioritize(int site)
        {
            if(site<=0 || site>=Sites.Count) return;
            if(Sites[site].Complete) Priority=site;
            else Sites[site].BuildPriority=1;
        }

        public void Suspend(int site)
        {
            if (site <= 0 || site >= Sites.Count) return;
            Site s = Sites[site];
            if (s.Complete && s.IsHome) return;
            s.Suspended = !s.Suspended;
            if (s.Suspended)
            {
                if(HelpingVillage && Workers[Player].SiteIndex==site) ResumeRuna();
                EndVisitAt(s.Number);
                s.HutFace=s.HarvestFace=-1;
                s.BatchOrdered=false;
                RoomBuilder(s)?.GoHome();
                RecallSiteWork(site,removing:false);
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
            if (index <= 0 || index >= Sites.Count || !Sites[index].Complete || Sites[index].PersonalHome || Sites[index].HasBelongings || Sites[index].Motor) return false;
            RemoveSite(index);
            return true;
        }

        void RecallSiteWork(int index,bool removing)
        {
            var site=Sites[index];
            foreach(var worker in Workers)
            {
                // A pickup can be bound to this site even when its destination is elsewhere.
                if(worker.SiteIndex==index || Fetching(worker,site) || ForHouse(worker,site))
                    worker.GoHome();
                else if(removing && worker.SiteIndex>index)
                    worker.SiteIndex--;
            }
        }

        void RemoveSite(int site)
        {
            Site s = Sites[site];
            EndVisitAt(s.Number);
            if(HelpingVillage && Workers[Player].SiteIndex==site) ResumeRuna();
            CancelPiece(s);
            BeginDismantling(s);
            RecallSiteWork(site,removing:true);
            StageSalvage(s);
            Sites.RemoveAt(site);
            if(s.IsHome && s.Complete) FillHomes();
            if (Priority == site) Priority = 0;
            else if (Priority > site) Priority--;
            if(HaulPriority==site) HaulPriority=0;
            else if(HaulPriority>site) HaulPriority--;
            MapRevision++;
        }

        public TickChanges Tick(float seconds,float steerX=0,float steerZ=0,bool busy=false)
        {
            var batch = new SimulationClock(Fraction, seconds);
            Fraction = batch.Fraction;
            if (batch.Steps == 0) return default;
            var changes = new TickChanges();
            int day = Day, tick = DayTick, route = Destination;
            bool shortage = FarmNeedsSeed;
            bool carrying = Contract == ContractState.Carrying, returning = FindInTransit;

            // Keep the entire batch of input underground, even on a defeat tick.
            float caveX=0,caveZ=0;
            if(Cave.Active)
            {
                caveX=steerX; caveZ=steerZ;
                steerX=steerZ=0;
            }
            for (int step=0; step<batch.Steps; step++)
            {
                if(FoundedVillage && GuidingHero && (steerX!=0 || steerZ!=0)) ResumeRuna();
                if(Cave.Active) StepCave(caveX,caveZ);
                // Record visibility before dawn wakes sleepers. Their first visible
                // foot position must clear walls before they count as stationary.
                foreach(var w in Workers) w.SetPreviousFoot(w.FootX,w.FootZ,w.Task!=Work.Sleeping);
                DailyLife();
                AdvancePickup();
                GrowPlots();
                GrowFields();
                GrowBerries();
                PlanConstruction(ref changes);
                if(HasPowerEquipment)
                {
                    AllocatePower(true);
                    foreach(var mill in Sites)
                        if(mill.Feeder && FeederPowered(mill)) Feed(mill);
                }
                foreach (Worker w in Workers)
                {
                    float x = w.X, z = w.Z;
                    Step(w,steerX,steerZ,ref changes);
                    w.DeltaX = w.X - x;
                    w.DeltaZ = w.Z - z;
                }
                if(OpenMeadow) { StepKitchen(); StepRunaCare(); }
                if(SoloJourney) HandWork();
                if(GrindingTicks>1) GrindingTicks--;
                EndShift();
                SpaceWorkers(false);
                if(!SoloJourney) ScheduleWork();
                if(FoundedVillage)
                {
                    MeetNeighbours();
                    IdleHelp(GuidingHero && (busy || steerX!=0 || steerZ!=0));
                }
                else if(SettlersComing) StepInvitation();
            }
            // Match the endpoints of the whole advance, even at accelerated speeds.
            changes.NewDay = day != Day;
            changes.SupperServed = tick < SupperTick && DayTick >= SupperTick;
            changes.NeedsSeed = !shortage && FarmNeedsSeed;
            changes.ParcelExpired = carrying && changes.NewDay;
            if (route >= 0 && (Destination < 0 || (!returning && FindInTransit)))
            {
                changes.JourneyDestination = route;
                changes.ScoutReturned = Destination < 0;
                changes.BroughtFind = returning;
            }
            return changes;
        }

        public int HaulerLimit => Math.Max(1,WorkingPopulation-1);

        public bool IsHauler(Worker worker) => Roster(true).IsHauler(worker);

        Site LogSource(Worker w) => Sites.Find(s=>s.X==w.PickupX && s.Z==w.PickupZ &&
            s.Kind==Kind.Woodcutter && s.Complete);

        const int MillSlots=5;
        public int MillCapacity => MillSlots;

        public bool CanDeliverLog(Site s)
        {
            if(!AtGate(s) || s.Suspended || Workers[Controlled].Count(Good.Log)==0) return false;
            if(s.Kind==Kind.Warehouse) return HallRoom()>0;
            if(s.Kind!=Kind.Woodcutter && s.Kind!=Kind.Sawmill) return false;
            int index=Sites.IndexOf(s);
            if(s.Kind==Kind.Sawmill) return index>=0 && MillRoom(index)>0;
            int space=Site.LogCapacity-s.Logs;
            foreach(var w in Workers)
            {
                if(w.SiteIndex!=index) continue;
                if(w.Task==Work.Chop) space--;
                if(w.Cargo==Good.Log) space-=w.LoadCount;
            }
            return space>0;
        }

        public bool DeliverLog(Site s)
        {
            if(!CanDeliverLog(s)) return false;
            var slots=Workers[Controlled].Slots;
            int i=Array.FindIndex(slots,p=>p.Good==Good.Log && p.Fresh>0);
            if(i<0) i=Array.FindIndex(slots,p=>p.Good==Good.Log);
            FirSeeds+=slots[i].Remove(1).Fresh;
            if(s.Kind==Kind.Warehouse) Supply.Deposit(Good.Log,1);
            else s.Stores[(int)Good.Log]++;
            Today.Transfer(Good.Log,1);
            return true;
        }

        public string LogPickupBlock(Site s)
        {
            if(!AtGate(s) || s.Kind!=Kind.Woodcutter) return "Approach rack";
            if(s.Logs==0) return "Rack empty";
            if(FreeLogs(s)<=0) return "Reserved";
            return Workers[Controlled].Room(Good.Log)==0 ? "Pack full" : null;
        }

        public bool TakeLog(Site s)
        {
            if(LogPickupBlock(s)!=null || !Workers[Controlled].Add(Good.Log)) return false;
            s.Stores[(int)Good.Log]--;
            Today.Transfer(Good.Log,-1);
            return true;
        }

        // A shed shares the managed grove with the player. Reserve the destination
        // during travel and check it again before changing the ground.
        bool Claimed(int x, int z)
        {
            if (HasTarget && Parent(TargetGX)==x && Parent(TargetGZ)==z) return true;
            foreach (Worker other in Workers)
                if(other.Task==Work.Garden && Parent(other.PickupX)==x && Parent(other.PickupZ)==z) return true;
                else if ((other.Task==Work.Chop || other.Task==Work.Replant) && other.PickupX==x && other.PickupZ==z) return true;
            return false;
        }

        Plot CutTarget(int cx,int cz)
        {
            Plot closest = null;
            int best = int.MaxValue;
            foreach (Plot tree in Trees)
            {
                int x = Parent(tree.GX), z = Parent(tree.GZ);
                int distance = Math.Abs(x-cx) + Math.Abs(z-cz);
                if (!tree.Ripe || distance >= best || !CanCut(x,z,tree) || AcrossRiver(x,z) || Claimed(x,z) || PendingClear(x,z)) continue;
                best = distance;
                closest = tree;
            }
            return closest;
        }

        public int TreeDistance(int x,int z,int facing)
        {
            var tree=CutTarget(x,z);
            if(tree==null || !Known(Parent(tree.GX),Parent(tree.GZ))) return -1;
            return Math.Abs(Parent(tree.GX)-GateX(x,facing))+Math.Abs(Parent(tree.GZ)-GateZ(z,facing));
        }

        public int SawTicks(int x,int z,int facing=0)
        {
            int ticks=ProductionCatalog.Batch(Good.Plank).Ticks;
            return CraftTicks(RegionalCraft.Millwrights,MillBank(x,z,facing)==0 ? ticks : ticks*3/4);
        }

        void SendToCut(Site shed,Worker worker,int x,int z)
        {
            worker.Task = Work.Chop;
            worker.PickupX = x;
            worker.PickupZ = z;
            worker.Revision = -1;
            var tree=TreeAt(x,z);
            int work=worker.Gear == Gear.Axe ? (worker.IronTool ? 12 : 24) : 40;
            worker.Timer=VillageWork(worker,worker.WorkTicks(Gear.Axe,work+tree.ExtraStrikes*StrikeTicks));
            worker.Status="Felling "+tree.Species.ToString().ToLowerInvariant();
            shed.Status = worker.Name + " · " + worker.Status;
        }

        bool ForestJob(Site shed, Worker worker)
        {
            Plot closest=CutTarget(shed.X,shed.Z);
            if (closest == null) return false;
            SendToCut(shed,worker,Parent(closest.GX),Parent(closest.GZ));
            return true;
        }

        void Step(Worker w,float steerX,float steerZ,ref TickChanges changes)
        {
            if (w.Task == Work.Manual)
            {
                if(Cave.Active && w.Adventurer) return;
                if (steerX == 0 && steerZ == 0) FocusWork(w);
                if(w.Task==Work.Manual) StepControl(w,steerX,steerZ);
                return;
            }
            if (w.Task is Work.FetchFood or Work.DeliverFood) { CarryFood(w); return; }
            if (w.Task==Work.FitRoom) { StepRoomOrder(w); return; }
            if (w.Task==Work.Dismantle) { StepDismantling(w); return; }
            if (w.Task==Work.Forage) { Forage(w); return; }
            if (w.Task==Work.Garden) { SharedGarden(w); return; }
            if (w.Task==Work.Joinery || w.Task==Work.DeliverFurniture) { Joinery(w); return; }
            if (w.Task==Work.Gather) { Gather(w); return; }
            if (w.YardJob) { StepYard(w); return; }
            if (w.Task==Work.FetchHall) { FetchHall(w); return; }
            if (w.Task == Work.Bench) { WorkBench(w); return; }
            if (w.Task == Work.Fire) { FireBatch(w); return; }
            if (w.Task == Work.Studying)
            {
                Site school=Sites[w.SiteIndex];
                if (!school.Complete || school.Suspended) { w.GoHome(); return; }
                if (!Walk(w,school.GateX,school.GateZ)) return;
                w.Status="Studying";
                if(KnowledgeTicks<int.MaxValue) KnowledgeTicks++;
                return;
            }
            if(w.Task==Work.KitchenHarvest) { PickRoots(w); return; }
            if(w.Task==Work.WildBerries) { PickWildBerries(w); return; }
            if(w.Task==Work.Recreation) { Recreation(w); return; }
            if (w.Task == Work.Standby || w.Task == Work.Idle || w.Task == Work.Sleeping) return;
            if(w.Task is Work.Square or Work.Bonfire)
            {
                if(DayTick>=SupperTick) { w.GoHome(); return; }
                bool fire=w.Task==Work.Bonfire;
                // Scheduled windows include the walk. Celebration visits count time on site.
                if(Walk(w,fire ? BonfireX : SquareX,fire ? BonfireZ : SquareZ))
                    w.Status=fire ? "Telling stories by the fire" : Gathering ? "Dancing at the first gathering" : VisitorWaiting ? "Meeting "+VisitorName : "Chatting in the square";
                else if(!w.TimedOuting) return;
                if(--w.Timer<=0) w.GoHome();
                return;
            }
            if (w.Task == Work.Visit) { Visit(w); return; }
            if (w.Task == Work.Rest)
            {
                Site home = Sites[w.SiteIndex];
                if (Walk(w,home.GateX,home.GateZ))
                {
                    w.Task = Work.Sleeping;
                    w.Status = w.SiteIndex == 0 ? "Sleeping on the hall floor" : "Asleep at home";
                }
                return;
            }
            if (w.Task == Work.Recover)
            {
                if (!Walk(w, w.PickupX, w.PickupZ)) return;
                w.Basket = w.Product==Good.None && w.Freight.Empty && !w.SalvagedSet;
                w.Cargo = w.Product;
                w.GoHome();
                return;
            }
            if(w.Task==Work.Bridge) { FitBridge(w,ref changes); return; }
            if(w.Task==Work.Fishing) { Cast(w); return; }
            if(w.Task==Work.Explore) { ExploreValley(w); return; }
            if (w.Task == Work.Back || w.Task == Work.StrollHome || w.Task==Work.Homeward)
            {
                if (Sites.Count==0 || !Walk(w,HomeX,HomeZ)) return;
                if(w.HaulTrip>0 && w.Cargo==Good.Plank && !Supply.HasSpace(Good.Plank))
                { w.Status="Make room for planks"; return; }
                w.HaulTrip=0;
                w.ReturningFromInn=false;
                w.BorrowedHammer=false;
                if(w.Task==Work.Homeward) DeliverFind();
                if(w.Produce!=Crop.None) StoreProduce(w);
                if(w.WoodBasket==WoodLoad.Resin) Resin++;
                else if(w.WoodBasket!=WoodLoad.None) { Berries++; Today.Fresh.Made++; }
                w.WoodBasket=WoodLoad.None;
                if(w.Basket) { Berries++; Today.Fresh.Made++; w.Basket=false; }
                if(w.Catch) { Fish++; Today.Fresh.Made++; w.Catch=false; }
                if(w.Metal!=MetalLoad.None) UnloadMetal(w);
                if (w.Cargo != Good.None) Supply.Deposit(w.Cargo,w.LoadCount);
                if(w.Salvaging || w.SalvagedSet) UnloadSalvage(w);
                w.CartLog=w.PairedStone=false;
                // Only freshly harvested loads include seed. A returned delivery or
                // salvaged log must never replenish seed a second time.
                if (w.CarriesSeed)
                {
                    if (w.Cargo == Good.Grain)
                    {
                        GrainSeeds++;
                        if (w.GardenHarvest) { GardenSeeds++; DeliveredGrain=true; w.GardenHarvest = false; }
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
                    // The original two rows have eight standing places.
                    if(Adults>8) w.ArrivalTicks=Worker.ArrivalLimit;
                    w.Status = "Available";
                }
                return;
            }

            Site s = Sites[w.SiteIndex];
            if(w.Task==Work.FetchLog)
            {
                var shed=LogSource(w);
                if(shed==null || shed.Suspended || shed.Logs==0 || NeedsHeatDelivery) { w.GoHome(); return; }
                if(!Walk(w,shed.GateX,shed.GateZ)) return;
                // FreeLogs excludes every booked pickup, including this one.
                w.CartLog=Learned(Study.Handcarts) && FreeLogs(shed)>0 && MillRoom(w.SiteIndex)>0;
                w.Cargo=Good.Log;
                shed.Stores[(int)Good.Log]-=w.LoadCount;
                w.Task=Work.HaulLog;
                w.Revision=-1;
                s.Status=w.Status=w.CartLog ? "Cart · 2 logs to mill" : "Hauling to sawmill";
                return;
            }
            if(w.Task==Work.HaulLog)
            {
                if(!Walk(w,s.GateX,s.GateZ)) return;
                s.Stores[(int)Good.Log]+=w.LoadCount;
                w.CartLog=false;
                w.Cargo=Good.None;
                w.GoHome();
                return;
            }
            if(FieldJob(w.Task)) { WorkField(w,s); return; }
            if (w.Task == Work.Chop || w.Task == Work.Replant)
            {
                int x = w.PickupX, z = w.PickupZ;
                bool plant = w.Task == Work.Replant;
                var tree=TreeAt(x,z);
                var crop=plant ? StandingCrop(s,x,z) : WoodLoad.None;
                if ((plant && crop==WoodLoad.None && !CanReplant(s,x,z)) ||
                    (!plant && (!CanCut(x,z,tree) || tree?.Ripe != true)) ||
                    (HasTarget && Parent(TargetGX)==x && Parent(TargetGZ)==z))
                {
                    w.GoHome();
                    return;
                }
                if (!Walk(w,x,z) || --w.Timer > 0) return;
                if(crop!=WoodLoad.None)
                {
                    tree.PickedDay=Day;
                    w.WoodBasket=crop;
                    w.GoHome();
                    w.Status="Bringing home "+crop.ToString().ToLowerInvariant();
                    return;
                }
                if (plant) { PlantFir(x,z,s); w.GoHome(); return; }
                FellFir(w,x,z);
                w.Task=Work.Out;
                w.Revision=-1;
                s.Status=w.Status="Carrying to rack";
                return;
            }
            if (w.Task == Work.Out)
            {
                if(w.HammerPickup>0) { w.HammerPickup--; return; }
                if (!Walk(w, s.GateX, s.GateZ)) return;
                if(s.Complete && s.Kind==Kind.Woodcutter)
                {
                    s.Stores[(int)Good.Log]++;
                    s.MadeToday++;
                    w.Cargo=Good.None;
                    if(w.CarriesSeed) FirSeeds++;
                    w.CarriesSeed=false;
                    w.GoHome();
                    return;
                }
                if (!s.Complete)
                {
                    if(s.Clearing) { ClearPlant(s,w); return; }
                    if(ConstructionWork.Deliver(s,w))
                        ConstructionWork.Start(s,w,VillageWork(w,ConstructionWork.Duration(s,w)),Learned(Study.TimberFraming));
                    return;
                }
                if(s.Feeder && (s.Ready==Good.None || DeliveryRoom(Good.Plank,w)<=0))
                { w.GoHome(); return; }
                if (w.Cargo != Good.None) s.Stores[(int)w.Cargo]++;
                w.Cargo = Good.None;
                if (s.Ready != Good.None) { Collect(w, s); return; }
                var recipe = ProductionCatalog.Batch(w.Product);
                if (s.Stores[(int)recipe.Input] < recipe.Amount) { w.GoHome(); return; }
                w.Timer = s.Kind==Kind.Quarry ? CraftTicks(RegionalCraft.Stonecutters,w.QuarryTicks(recipe.Ticks)) :
                    w.Product==Good.Plank ? SawTicks(s.X,s.Z,s.Facing) : recipe.Ticks;
                if(s.Kind==Kind.Sawmill)
                {
                    // Freeze drive ratios at the start of this batch, just like the ordinary timer.
                    int hand=ProductionCatalog.Batch(Good.Plank).Ticks;
                    w.SawBoost=Math.Max(0,4*w.Timer/hand-2);
                    w.SawRemainder=0;
                }
                w.Task = Work.Processing;
                w.Timer = VillageWork(w,w.Timer);
                s.Status=w.Status="Making "+w.Product;
                return;
            }
            if (!s.Complete)
            {
                if (w.Task!=Work.Processing || s.Suspended || !ConstructionWork.Staged(s)) return;
                if (!Walk(w,s.GateX,s.GateZ)) return;
                if(!ConstructionWork.Advance(s,w)) return;
                Today.Consume(Good.Plank,s.Planks);
                Today.Consume(Good.Stone,s.Stones);
                if(s.IsHome) FillHomes();
                if(s.HasStore) Supply.Shelve();
                if(s.Kind==Kind.Hall)
                {
                    s.Status="Headquarters";
                    changes.HallCompleted=true;
                }
                ConstructionWork.Release(Workers,w.SiteIndex);
                return;
            }
            if (s.Kind==Kind.Sawmill && HasPowerEquipment && driven.Contains(w))
            {
                w.SawRemainder+=w.SawBoost;
                w.Timer-=w.SawRemainder/2;
                w.SawRemainder%=2;
            }
            if(s.DistrictKit && DriveRunning(s)) w.Timer--;
            if (--w.Timer > 0) return;
            if(w.Product==Good.Copper)
            {
                if(!CopperLeft) { w.GoHome(); return; }
                Veins[0]--;
            }
            s.RichPairReady=w.Product==Good.Stone && CutSeam(s);
            ProductionWork.Finish(s,w.Product,Studies,Today,ref MillGifts,w.Fitted,s.RichPairReady);
            if(FoodSite(s)) SendFood(s,w);
            else Collect(w,s);
        }

        void Collect(Worker w, Site s)
        {
            if(s.Ready==Good.Copper && DeliveryRoom(Good.Copper)<=0) { w.GoHome(); return; }
            if(s.Ready==Good.Stone)
            {
                int room=DeliveryRoom(Good.Stone);
                if(room<=0) { w.GoHome(); return; }
                w.PairedStone=s.RichPairReady && room>=2;
                s.RichPairReady=false;
            }
            s.ReadyCount-=w.PairedStone ? 2 : 1;
            if(s.ReadyCount==0) s.Ready=Good.None;
            w.Cargo = w.Product;
            w.GoHome();
            if(w.PairedStone) w.Status="Carrying 2 stone";
        }
    }
}
