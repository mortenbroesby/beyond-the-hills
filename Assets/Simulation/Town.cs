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
        public int Facing;
        public int GateX => Town.GateX(X,Facing,Kind);
        public int GateZ => Town.GateZ(Z,Facing,Kind);
        public long ResidentFaces; // One bit per stable villager face.
        public int HutFace=-1, HarvestFace=-1, NextFarmer, Baskets;
        public List<BerryPatch> Patches=new List<BerryPatch>();
        public bool Complete, Suspended;
        public bool Furnished, SupplyHall;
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
        // A cut is one finished batch, independent of yield and shared seam bonuses.
        public const int QuarrySections=9, QuarryLimit=3*QuarrySections;
        public int QuarryCuts;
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

        public bool CanPlace(Kind kind,int x,int z,int facing,out bool blockedAccess,bool allowClearing=false)
        {
            blockedAccess=false;
            if ((uint)facing>3 || !HallReady || kind <= Kind.Hall || kind > Kind.Forager || !YardInBounds(x,z,kind,facing)) return false;
            if(kind==Kind.HaulingPost && PostIndex>=0) return false;
            if(kind==Kind.Sawmill && TooCloseToHall(x,z,facing)) return false;
            if(!Unlocked(kind) || (kind==Kind.School && SchoolIndex>=0)) return false;
            if(AcrossRiver(x,z) || NearBridge(x,z,kind,facing)) return false;
            if(kind==Kind.Fishery && !Shore(x,z,HutRange,out _,out _)) return false;
            return ClearYard(x,z,facing,Cell(Sites[0].GateX,Sites[0].GateZ),out blockedAccess,kind,allowClearing:allowClearing);
        }

        public bool YardInBounds(int x,int z,Kind kind=Kind.Hall,int facing=0)
        {
            if(x< -MapRadius || x>MapMaxCoord || z< -MapRadius || z>MapMaxCoord) return false;
            var yard=Yard(x,z,kind,facing);
            return Parent(yard.GX)>=-MapRadius && Parent(yard.MaxGX)<=MapMaxCoord &&
                Parent(yard.GZ)>=-MapRadius && Parent(yard.MaxGZ)<=MapMaxCoord;
        }

        bool ClearYard(int x,int z,int facing,int anchor,out bool blockedAccess,Kind kind=Kind.Hall,bool replaceStop=false,bool allowClearing=false)
        {
            blockedAccess=false;
            var yard = Yard(x,z,kind,facing);
            var body = Body(x,z,facing,kind);
            for(int j=Parent(yard.GZ);j<=Parent(yard.MaxGZ);j++)
                for(int i=Parent(yard.GX);i<=Parent(yard.MaxGX);i++)
                    if(!Known(i,j) || RiverStrip(i,j)) return false;
            if (!LevelYard(x,z,kind,facing) || CrowdsSquare(yard) || SiteIn(yard, true,replaceStop) || PoleIn(yard) || MachineIn(yard) || PlotIn(yard,allowClearing:allowClearing) || allowClearing && PatchIn(yard)) return false;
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
            bool Accessible(int cell) => routes.ConnectDoor(this,cell);
            blockedAccess=!Accessible(Cell(GateX(x,facing,kind),GateZ(z,facing,kind)));
            for(int i=SoloCabin ? 0 : 1;i<Sites.Count && !blockedAccess;i++)
                blockedAccess=!Accessible(Cell(Sites[i].GateX,Sites[i].GateZ));
            if(SquareOpen && !blockedAccess) blockedAccess=!Accessible(Cell(SquareX,SquareZ));
            if(BonfireOpen && !blockedAccess) blockedAccess=!Accessible(Cell(BonfireX,BonfireZ));
            foreach(var m in Machines)
                if(!blockedAccess) blockedAccess=!Accessible(Cell(m.X,m.GateZ));
            if(OpenMeadow && !blockedAccess)
                blockedAccess=!Accessible(Cell(InnX,InnZ+1)) ||
                    !Accessible(Cell(MillX,MillZ+1)) ||
                    !PartRecovered && !Accessible(Cell(PartX,PartZ));
            return !blockedAccess;
        }

        public bool Place(Kind kind, int x, int z, int facing=0)
        {
            return OrderBuilding(kind,x,z,facing,null);
        }

        // Only an explicit player order carries a list of scenery to clear.
        public bool OrderBuilding(Kind kind,int x,int z,int facing,List<BrushCell> scenery)
        {
            if(!CanPlace(kind,x,z,facing,out _,allowClearing:scenery!=null)) return false;
            var site=new Site { Kind=kind,X=x,Z=z,Facing=facing,OtherTarget=kind==Kind.Quarry ? 2 : 0 };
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

            // Underground steering must never move Runa at the surface.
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
                StepWorkers(steerX,steerZ,ref changes);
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
    }
}
