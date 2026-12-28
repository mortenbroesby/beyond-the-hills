using System;

namespace Hills
{
    public enum Furnishing { None, Bed, Chest, Store }

    [Serializable]
    public sealed class RoomChest
    {
        public int Cell;
        public bool Built;
        public PackSlot[] Slots=new PackSlot[Town.PackSize];
        public bool Empty => Array.TrueForAll(Slots,s=>s.Empty);
    }

    // Only the furnishing persists. The walker remains at the approach point in world space.
    public sealed class RoomVisit
    {
        public const int MaxCells=15*13, Limit=9;
        public readonly Site House;
        public int Width => Merchant ? 11 : House.RoomWidth;
        public int Rows => Merchant ? 9 : House.RoomRows;
        public int Cells => Width*Rows;
        public int Door => Cells-Width/2-1;
        public const int DoorSpacing=6;
        public bool IsDoor(int cell) => cell==Door ||
            (House.Kind==Kind.Longhouse && Math.Abs(cell-Door)==DoorSpacing);
        public int Feet { get; private set; }
        // Movement and picking use local cells. Persistent chests use the whole building.
        public int Level { get; private set; }
        public int Beds { get; private set; }
        public int BedLimit => House.PersonalHome ? 1 : House.HomeBeds/House.Levels;
        internal int StorageCell(int cell) => Level*Cells+cell;
        public Furnishing ItemAt(int cell) => House.Floor[StorageCell(cell)];

        public bool ChangeLevel(int level)
        {
            if(!House.Enterable || level<0 || level>=House.Levels || (level+1)*Cells>House.Floor.Length) return false;
            Level=level;
            Feet=Door;
            selectedChest=-1;
            return IndexFloor();
        }
        public bool HasStation => House.PersonalHome || !House.IsHome;
        public bool WorkArea(int cell) => HasStation && cell>=Width && cell<3*Width &&
            Math.Abs(cell%Width-Width/2)<=1;
        public readonly Town Ruin;
        public readonly bool Merchant;
        internal RoomVisit(Town town,bool merchant=false)
        {
            Merchant=merchant;
            Ruin=merchant ? null : town;
            House=new Site { Kind=merchant ? Kind.Warehouse : Kind.Cottage, Complete=true };
            House.Floor[12]=Furnishing.Chest;
            if(merchant) House.Floor[2*Width-3]=Furnishing.Chest;
            Feet=Door;
            IndexFloor();
        }

#if VALLEY_PROOF
        public static RoomVisit PreviewRoom(Town town,int index)
        {
            int kinds=Enum.GetValues(typeof(Kind)).Length;
            if(index>=kinds) return new RoomVisit(town,merchant:index==kinds);
            var building=new Site { Kind=(Kind)index,Complete=true };
            building.Furnish();
            return new RoomVisit(building);
        }
#endif
        public int Count { get; private set; }
        // Floor saves only the first square. Each covered cell points back to its piece.
        readonly int[] anchors=new int[MaxCells], queue=new int[MaxCells], parent=new int[MaxCells];
        public RoomVisit(Site house,int entrance=0)
        {
            House=house;
            Feet=Door;
            if(house.Kind==Kind.Longhouse && entrance is -1 or 1) Feet+=entrance*DoorSpacing;
            IndexFloor();
        }
        public static int Height(Furnishing item) => item==Furnishing.Bed ? 3 : 1;
        public int Anchor(int cell) => cell>=0 && cell<Cells ? anchors[cell] : -1;
        public const int SurveyorCell=42;
        public int HostCell => Merchant ? Width+Width/2-2 : SurveyorCell;
        public bool HunterPresent => Ruin?.OpenMeadow==true && !SurveyorPresent;
        public bool SurveyorPresent => Ruin?.Survey==SurveyState.Searching && Ruin.GuidingHero;
        public bool Open(int cell) => House.Enterable && cell>=0 && cell<Cells && anchors[cell]<0 && !WorkArea(cell) &&
            (cell!=HostCell || (!SurveyorPresent && !HunterPresent && !Merchant));

        bool IndexFloor()
        {
            Array.Fill(anchors,-1);
            Count=Beds=0;
            for(int i=0;i<Cells;i++)
            {
                var item=ItemAt(i);
                if(item==Furnishing.None) continue;
                if(!House.Enterable || ++Count>Limit || i%Width==Width-1 || i/Width+Height(item)>Rows) return false;
                if(item==Furnishing.Bed)
                {
                    if(++Beds>BedLimit) return false;
                }
                else if(item!=Furnishing.Chest && item!=Furnishing.Store) return false;
                for(int row=0;row<Height(item);row++)
                for(int col=0;col<2;col++)
                {
                    int cell=i+row*Width+col;
                    if(IsDoor(cell) || WorkArea(cell) || anchors[cell]>=0) return false;
                    anchors[cell]=i;
                }
            }
            return true;
        }

        // Record reachable floor and the furniture it borders in one flood fill.
        int Explore(int start,bool walking=false)
        {
            Array.Fill(parent,-1);
            int count=1;
            queue[0]=parent[start]=start;
            for(int i=0;i<count;i++)
            {
                int cell=queue[i];
                if(cell%Width>0) Visit(cell-1);
                if(cell%Width<Width-1) Visit(cell+1);
                if(cell>=Width) Visit(cell-Width);
                if(cell<Cells-Width) Visit(cell+Width);

                void Visit(int next)
                {
                    int anchor=anchors[next];
                    if(anchor>=0) { parent[anchor]=cell; return; }
                    if(parent[next]>=0 || !Open(next) || walking && Planned(next)) return;
                    parent[next]=cell;
                    queue[count++]=next;
                }
            }
            return count;
        }

        public bool HasRack => !Merchant && Ruin==null && House.Kind is
            Kind.Farm or Kind.Windmill or Kind.Bakery;

        bool BesideRack(int cell) => WorkArea(cell-1) || WorkArea(cell+1) ||
            WorkArea(cell-Width) || WorkArea(cell+Width);
        public bool AtRack => HasRack && BesideRack(Feet);

        public int RackApproach()
        {
            if(!HasRack) return -1;
            int count=Explore(Feet,true);
            for(int i=0;i<count;i++)
                if(BesideRack(queue[i])) return queue[i];
            return -1;
        }

        bool Accessible()
        {
            Explore(Door);
            for(int i=0;i<Cells;i++)
                if(!WorkArea(i) && parent[anchors[i]<0 ? i : anchors[i]]<0) return false;
            return true;
        }

        public static bool Valid(Site house)
        {
            int cells=house.RoomWidth*house.RoomRows;
            int levels=house.Complete ? house.Levels : 1;
            int capacity=Math.Max(MaxCells,cells*levels);
            if(house.Floor?.Length!=capacity || house.Chests==null || house.Chests.Count>Limit*levels) return false;
            if(house.Complete && house.Kind==Kind.Hall &&
                (house.Floor[house.StoreCell]!=Furnishing.Store || house.Floor[house.SecondStore]!=Furnishing.Store)) return false;
            for(int i=cells*levels;i<capacity;i++) if(house.Floor[i]!=Furnishing.None) return false;
            int chestCount=0;
            foreach(var item in house.Floor) if(item==Furnishing.Chest || item==Furnishing.Store) chestCount++;
            if(chestCount!=house.Chests.Count) return false;
            foreach(var chest in house.Chests)
            {
                if(chest==null || chest.Cell<0 || chest.Cell>=cells*levels || chest.Slots?.Length!=Town.PackSize ||
                    house.Chests.Find(c=>c.Cell==chest.Cell)!=chest) return false;
                var kind=house.Floor[chest.Cell];
                if(kind!=Furnishing.Chest && kind!=Furnishing.Store) return false;
                foreach(var slot in chest.Slots)
                    if(!slot.Valid() || (kind==Furnishing.Store && slot.Fresh!=0)) return false;
            }
            if(Array.TrueForAll(house.Floor,f=>f==Furnishing.None)) return true;
            // Timber yards keep their public storage without editable furniture.
            if(house.Kind is Kind.Sawmill or Kind.Woodcutter)
                return house.Complete && house.Chests.Count==1 && house.Floor[house.SecondStore]==Furnishing.Store &&
                    Array.FindAll(house.Floor,f=>f!=Furnishing.None).Length==1;
            var room=new RoomVisit(house);
            for(int i=0;i<levels;i++)
                if(!room.ChangeLevel(i) || !room.Accessible()) return false;
            return true;
        }
        public bool Planned(int cell)
        {
            if(House.RoomOrder==Furnishing.None || House.RoomCell/Cells!=Level) return false;
            int delta=cell-House.RoomCell%Cells;
            return delta>=0 && delta%Width<2 && delta/Width<Height(House.RoomOrder);
        }

        public void RefreshFurniture() => IndexFloor();

        public bool CanStep(int cell) => Open(cell) && !Planned(cell) &&
            Math.Abs(cell%Width-Feet%Width)+Math.Abs(cell/Width-Feet/Width)==1;
        public int NextStep(int destination)
        {
            if(!Open(destination) || Planned(destination) || destination==Feet) return -1;
            Explore(destination,true);
            return parent[Feet];
        }
        public bool Step(int cell)
        {
            if(!CanStep(cell)) return false;
            Feet=cell;
            return true;
        }
        public bool Place(int cell,Furnishing item,bool preview=false)
        {
            if(House.PersonalHome || !preview && House.RoomOrder!=Furnishing.None) return false;
            if(Merchant || Ruin!=null || !Open(cell) || (item!=Furnishing.Bed && item!=Furnishing.Chest && item!=Furnishing.Store)) return false;
            House.Floor[StorageCell(cell)]=item;
            bool allowed=IndexFloor() && Open(Feet) && Accessible();
            if(preview || !allowed)
            {
                House.Floor[StorageCell(cell)]=Furnishing.None;
                IndexFloor();
            }
            else if(item!=Furnishing.Bed) House.Chests.Add(new RoomChest {Cell=StorageCell(cell)});
            return allowed;
        }

        int selectedChest=-1;
        public void SelectChest(int cell)
        {
            int anchor=Anchor(cell);
            selectedChest=anchor<0 ? -1 : StorageCell(anchor);
        }
        public bool Shared => selectedChest>=0 && House.Floor[selectedChest]==Furnishing.Store;
        public PackSlot[] ChestSlots => House.Chests.Find(c=>c.Cell==selectedChest)?.Slots;

        public bool CanEdit(int cell)
        {
            int anchor=Anchor(cell);
            return !House.PersonalHome && House.RoomOrder==Furnishing.None && !Merchant && Ruin==null && anchor>=0 && !House.FixedChest(StorageCell(anchor)) &&
                !House.Chests.Exists(c=>c.Cell==StorageCell(anchor) && !c.Empty);
        }

        public bool Toggle(int cell)
        {
            if(!CanEdit(cell)) return false;
            int anchor=StorageCell(Anchor(cell));
            if(House.Floor[anchor]==Furnishing.Store)
            {
                House.Floor[anchor]=Furnishing.Chest;
            }
            else if(House.Floor[anchor]==Furnishing.Chest)
            {
                House.Floor[anchor]=Furnishing.Store;
            }
            else return false;
            return true;
        }

        public void Remove(int cell)
        {
            int anchor=Anchor(cell);
            if(!CanEdit(anchor)) return;
            anchor=StorageCell(anchor);
            House.Chests.RemoveAll(c=>c.Cell==anchor);
            House.Floor[anchor]=Furnishing.None;
            IndexFloor();
        }
    }
    public enum Lesson { Off, Resident, Village, Harvest, Iron }

    public partial class Town
    {
        // Appointments can change mid-batch. Follow the actual job at the gate.
        public Worker InsideAtWork(Site site,Worker except=null,Worker other=null)
        {
            if(!site.Complete || site.Suspended) return null;
            int index=Sites.IndexOf(site);
            if(index<0) return null;
            foreach(var w in Workers)
            {
                if(w==except || w==other || w.Adventurer || w.SiteIndex!=index || w.Steps!=0 ||
                    w.X!=site.GateX || w.Z!=site.GateZ) continue;
                if(w.Task==Work.Studying && site.Kind==Kind.School) return w;
                if(w.Timer<=0) continue;
                if(w.Task switch
                {
                    Work.Processing => site.Kind is Kind.Bakery or Kind.Windmill or Kind.Sawmill,
                    Work.Fire => site.Kind is Kind.Blacksmith or Kind.Kiln,
                    Work.Joinery => site.Kind==Kind.Carpenter,
                    Work.Gather => site.Kind==Kind.Tavern,
                    _ => false
                }) return w;
            }
            return null;
        }

        public bool BuildChest(RoomVisit room,int cell)
        {
            if(room==null || !AtDoor(room.House) || SparePlanks<1 || !room.Place(cell,Furnishing.Store)) return false;
            room.House.Chests.Find(c=>c.Cell==room.StorageCell(cell)).Built=true;
            Take(Good.Plank,1);
            Today.Consume(Good.Plank);
            Supply.Shelve();
            return true;
        }

        const float BuildingReachSquared=2.5f*2.5f;

        float BuildingDistanceSquared(int x,int z)
        {
            var w=Workers[Controlled];
            float dx=w.X-x, dz=w.Z-z;
            return dx*dx+dz*dz;
        }

        // Delivery crews always use the centre. Visitors approach either end of the veranda too.
        public static (int X,int Z) HouseEntrance(Site house,int index)
        {
            int offset=house.Kind==Kind.Longhouse ? 2*index : 0;
            return (house.GateX+offset*(house.GateZ-house.Z),house.GateZ-offset*(house.GateX-house.X));
        }

        public int EntranceIndex(Site house)
        {
            if(house.Kind!=Kind.Longhouse || Controlled<0) return 0;
            var w=Workers[Controlled];
            float along=(w.X-house.X)*(house.GateZ-house.Z)-(w.Z-house.Z)*(house.GateX-house.X);
            return along>1 ? 1 : along< -1 ? -1 : 0;
        }

        public (int X,int Z) VisitorGate(Site house) => HouseEntrance(house,EntranceIndex(house));

        float EntryDistanceSquared(Site house)
        {
            if(house.Kind!=Kind.Longhouse) return BuildingDistanceSquared(house.X,house.Z);
            var door=VisitorGate(house);
            return BuildingDistanceSquared(door.X,door.Z);
        }

        public Site NearbyBuilding()
        {
            if(!CanArrangePack) return null;
            Site closest=null;
            float best=BuildingReachSquared;
            foreach(var s in Sites)
            {
                if(!s.Enterable) continue;
                float distance=EntryDistanceSquared(s);
                if(distance>best || (closest!=null && distance==best)) continue;
                closest=s;
                best=distance;
            }
            return closest;
        }

        public bool AtDoor(Site house) => AtGate(house) && house.Enterable;

        // The village day rolls over at 03:00, before Runa wakes.
        bool WakeToday => Hour>=3 && Hour<Math.Max(7,SunriseHour);
        public int WakeHour => Math.Max(7,WakeToday ? SunriseHour : TomorrowSunriseHour);

        public bool SleepUntilMorning(RoomVisit room,int cell)
        {
            if(room==null || !AtDoor(room.House) || !room.House.IsHome ||
                cell<0 || cell>=room.Cells || room.ItemAt(cell)!=Furnishing.Bed) return false;
            RestUntilMorning();
            return true;
        }

        void RestUntilMorning()
        {
            int wakeDay=WakeToday ? Day : Day+1;
            int wakeTick=(WakeHour-3)*(DaySeconds*20/24);
            while(Day<wakeDay || DayTick<wakeTick) Tick(.05f);
        }

        public bool AtGate(Site house)
        {
            return CanArrangePack && house!=null && house.Complete && Sites.Contains(house) &&
                EntryDistanceSquared(house)<=BuildingReachSquared;
        }

        public const int DaySeconds = 240, SupperTick = 170*20, NightTick = 190*20;
        public int Day = 1, DayTick, MealsServed, LastSupper;
        public bool PackedSupper;
        public bool FoundSeeds, DeliveredGrain;
        public Lesson Tutorial;
        public int LessonPage;
        public const int RolePages=5;
        public void SetLesson(Lesson lesson)
        {
            Tutorial=lesson;
            LessonPage=0;
        }
        public bool FarmNeedsSeed => GrainSeeds == 0 &&
            Sites.Exists(s => s.Kind == Kind.Farm && s.Complete && !s.Suspended && s.NeedsSeed(true)) &&
            !Workers.Exists(w => w.CarriesSeed && w.Cargo == Good.Grain);
        public bool FarmNeedsMixedSeed => MixedSeeds == 0 &&
            Sites.Exists(s => s.Kind == Kind.Farm && s.Complete && !s.Suspended && s.NeedsSeed(false)) &&
            !Workers.Exists(w => w.Produce!=Crop.None);
        // A Nordic summer day starts at 03:00. Midnight does not reset village work.
        public int ClockMark => DayTick*144/(DaySeconds*20);
        public int Hour => (3+ClockMark/6)%24;
        public int Minute => ClockMark%6*10;
        public string Phase => DayTick < 80*20 ? "Morning" : DayTick < 120*20 ? "Midday" :
            DayTick < NightTick ? "Evening" : "Night";
        public bool SquareOpen;
        public int SquareX, SquareZ;
        public bool InSquare(int x,int z) => SquareOpen && InParcel(x,z,SquareX,SquareZ);
        public bool AtSquare => SquareOpen && GuidingHero && CanArrangePack &&
            BuildingDistanceSquared(SquareX,SquareZ)<=BuildingReachSquared;
        public bool WelcomedNeighbour;
        public int WaitingFace=-1;
        public bool VisitorWaiting => WaitingFace>=0;

        // Keep Runa and the two hosts outside the resident pool. Cottage membership
        // and workplace appointments both use these stable face identifiers.
        public const int PopulationLimit=32;
        public string VisitorName => InRoster(WaitingFace) ? ResidentName(WaitingFace) : "";

        int NextNeighbour(int start=0)
        {
            long present=VisitorWaiting ? 1L<<WaitingFace : 0;
            if(VisitingPair) present|=1L<<ApprenticeFace;
            foreach(var c in Children) present|=1L<<c.Face;
            foreach(var w in Workers) present |= 1L<<w.Face;
            for(int offset=0;offset<(Capacity+3);offset++)
            {
                int face=(Worker.AstridFace+start+offset)%(Capacity+3);
                if(InRoster(face) && (present & (1L<<face))==0) return face;
            }
            return -1;
        }

        public bool BonfireOpen;
        public int BonfireX,BonfireZ;

        bool CrowdsSquare(GridFootprint area) => SquareOpen && WithVerge(Yard(SquareX,SquareZ)).Overlaps(area);

        (int x,int z) HallForecourt()
        {
            var hall=Sites[0];
            return (hall.X+Parcel*(hall.GateX-hall.X),hall.Z+Parcel*(hall.GateZ-hall.Z));
        }

        public int SquareFacing(int x,int z) => HallReady && HallForecourt()==(x,z) ? Sites[0].Facing : 0;

        bool PublicGround(int x,int z,bool restoring,bool fire=false)
        {
            if(!HallReady || !YardInBounds(x,z) || AcrossRiver(x,z) || NearBridge(x,z) || !LevelYard(x,z)) return false;
            var yard=Yard(x,z);
            if(Occupied(yard,null,ignoreSquare:restoring && !fire,ignoreBonfire:restoring && fire)) return false;
            if(fire)
            {
                if(CrowdsSquare(yard)) return false;
            }
            else
            {
                var margin=WithVerge(yard);
                if(FieldIn(margin) || margin.Overlaps(Yard(PostX,PostZ)) ||
                    BonfireOpen && margin.Overlaps(Yard(BonfireX,BonfireZ))) return false;
                for(int i=HallForecourt()==(x,z) ? 1 : 0;i<SolidCount;i++)
                    if(margin.Overlaps(SolidArea(i,true))) return false;
            }
            foreach(var place in Places)
                if(yard.Overlaps(StepArea(place.X,place.Z))) return false;
            for(int j=z-1;j<=z+1;j++)
                for(int i=x-1;i<=x+1;i++)
                    if(!Known(i,j) || !restoring && Claimed(i,j)) return false;
            return TravelTime(HomeX,HomeZ,x,z)>=0;
        }

        public bool CanBuildSquare(int x,int z) => !SquareOpen && SparePlanks>0 && PublicGround(x,z,false);
        public bool CanBuildBonfire(int x,int z) => !BonfireOpen && SparePlanks>0 && PublicGround(x,z,false,true);

        public bool BuildBonfire(int x,int z)
        {
            if(!CanBuildBonfire(x,z) || !Take(Good.Plank,1)) return false;
            Today.Consume(Good.Plank);
            BonfireX=x;
            BonfireZ=z;
            BonfireOpen=true;
            MapRevision++;
            return true;
        }

        public bool BuildSquare(int x,int z)
        {
            if(!CanBuildSquare(x,z) || !Take(Good.Plank,1)) return false;
            Today.Consume(Good.Plank);
            SquareX=x;
            SquareZ=z;
            SquareOpen=true;
            MapRevision++;
            return true;
        }

        public readonly struct HouseholdOutlook
        {
            public readonly int People, Workers, BedMargin, Covered, Suppers, Loaves;
            internal HouseholdOutlook(Town town,int extra)
            {
                People=town.Villagers+extra;
                Workers=town.WorkingPopulation+extra;
                BedMargin=town.Beds-People;
                Covered=town.NextSupper(People).Served;
                Suppers=town.FullSuppers(People);
                Loaves=town.StoredLoavesNeeded(People);
            }
        }

        public HouseholdOutlook Household(bool withGuest) => new HouseholdOutlook(this,withGuest ? (VisitingPair ? 2 : 1) : 0);

        public int PlannedBeds()
        {
            int beds=0;
            foreach(var s in Sites)
                if(!s.Complete && !s.Suspended) beds+=Site.CapacityOf(s.Kind);
            return beds;
        }

        int StoredLoavesNeeded(int diners) => SupperPlan.Cost(diners,Fish,SmokedFish,Berries,Roots);

        // A guest at the square can join now. A new visitor checks the
        // remaining public stores at dawn, after today's residents eat.
        public int VisitorLoafGap => VisitorWaiting ? MissingLoaves(Villagers+PartySize) :
            SupperGap(Villagers+1,DayTick<SupperTick ? NextSupper() : default,1);

        public readonly struct GuestOrder
        {
            public readonly int Site,Needed,Flour,Loaves;
            public readonly int? Target;
            public bool Low => Target.HasValue && Target.Value<Needed;

            internal GuestOrder(Town town,int site,int? target,int gap)
            {
                Site=site;
                Target=target;
                Needed=town.Available(Good.Bread)+gap;
                var batch=ProductionCatalog.Batch(Good.Bread);
                bool trained=town.Learned(Study.BatchBaking);
                bool bonus=town.Sites[site].NextBreadBonus;
                Flour=Loaves=0;
                while(Loaves<gap)
                {
                    Flour+=batch.Amount;
                    Loaves+=batch.Yield+(bonus ? 1 : 0);
                    bonus=trained && !bonus;
                }
            }
        }

        public GuestOrder? VisitorBakery()
        {
            if(!SquareOpen || VisitorWaiting || Beds<=Villagers || Villagers>=Capacity) return null;
            int gap=VisitorLoafGap;
            if(gap==0) return null;
            int best=0,index=-1;
            for(int i=1;i<Sites.Count;i++)
            {
                var s=Sites[i];
                if(s.Kind!=Kind.Bakery || !s.Complete || s.Suspended) continue;
                if(s.StockTarget==0 && Priority==i) return new GuestOrder(this,i,null,gap);
                int target=s.StockTarget>0 ? s.StockTarget : 2*ProductionCatalog.Item(Good.Bread).Stack;
                if(target>best) { best=target; index=i; }
            }
            return index<0 ? null : new GuestOrder(this,index,best,gap);
        }

        public string WelcomeIssue => VisitingPair ?
            (SharedHome==null ? "Need two beds in one home" : VisitorLoafGap>0 ? $"Store food for {Villagers+2}" : "") :
            Beds<=Villagers ? "Add beds" :
            MissingLoaves(Villagers+1)>0 ?
            $"Store food for {Villagers+1}" : "";

        public bool WelcomeVisitor(bool inPerson)
        {
            if(VisitingPair || !SquareOpen || !InRoster(WaitingFace) || Villagers>=Capacity ||
                Workers.Exists(w=>w.Face==WaitingFace) || WelcomeIssue!="" ||
                (inPerson && !AtSquare)) return false;
            JoinVillage(WaitingFace,atSquare:true);
            WelcomedNeighbour=true;
            WaitingFace=-1;
            return true;
        }

        Worker JoinVillage(int face,MealRecord meals=default,bool atSquare=false,bool settled=false)
        {
            int index=Adults;
            var guest=new Worker { Name=ResidentName(face), Face=face, Meals=meals, X=atSquare ? SquareX : HomeX, Z=atSquare ? SquareZ : HomeZ };
            Workers.Insert(index,guest);
            if(Player>=index) Player++;
            if(Controlled>=index) Controlled++;
            FillHomes();
            int home=Sites.IndexOf(HomeOf(guest));
            if(!settled && home>=0 && DayTick<SupperTick && ChooseVisit(guest,home)) guest.Status="Moving into my cottage";
            else if(atSquare) guest.GoHome();
            return guest;
        }

        public bool ValidSquare()
        {
            if((uint)PreferredSocialTime>4 || (uint)PreferredFunTime>4 || (uint)SocialDay>Day || (uint)FunDay>Day) return false;
            if(BonfireOpen ? !PublicGround(BonfireX,BonfireZ,true,true) : BonfireX!=0 || BonfireZ!=0) return false;
            if(SquareOpen ? !PublicGround(SquareX,SquareZ,true) : SquareX!=0 || SquareZ!=0) return false;
            if(WaitingFace!=-1 && (!SquareOpen || !InRoster(WaitingFace))) return false;
            long claimed=VisitorWaiting ? 1L<<WaitingFace : 0;
            if(!ValidPair()) return false;
            if(VisitingPair) claimed|=1L<<ApprenticeFace;
            if(!ValidFamilies(ref claimed)) return false;
            int guests=0;
            foreach(var w in Workers)
            {
                if((uint)w.ArrivalTicks>Worker.ArrivalLimit) return false;
                if(!w.Adventurer && (!InRoster(w.Face) || w.Name!=ResidentName(w.Face) ||
                    (w.Face>=Worker.AstridFace && !SquareOpen))) return false;
                if((claimed & (1L<<w.Face))!=0) return false;
                claimed |= 1L<<w.Face;
                if(w.TimedOuting && (w.Task is not (Work.Square or Work.Bonfire or Work.Recreation) ||
                    w.Timer>SupperTick-DayTick || SocialDay!=Day && FunDay!=Day) ||
                    w.Task==Work.Recreation && !w.TimedOuting) return false;
                if(w.Task is Work.WildBerries or Work.KitchenHarvest or Work.Recreation && (!NeighboursOpen || w.Adventurer || w.Cargo!=Good.None ||
                    w.SiteIndex!=-1 || w.Timer<1 || w.Timer>(w.Task==Work.Recreation ? 4*HalfHour : 60) ||
                    (w.Task==Work.KitchenHarvest ? !Known(Parent(w.PickupX),Parent(w.PickupZ)) :
                        !Known(w.PickupX,w.PickupZ)))) return false;
                if(w.Task is Work.Square or Work.Bonfire && ((w.Task==Work.Square ? !SquareOpen : !BonfireOpen) || w.Adventurer || w.Cargo!=Good.None ||
                    w.SiteIndex!=-1 || w.Timer<1 || w.Timer>4*HalfHour || ++guests>2)) return false;
            }
            return true;
        }

        SupperPlan NextSupper() => NextSupper(Villagers);
        SupperPlan NextSupper(int diners,int reserveRoots=0) => SupperPlan.Serve(diners,Fish,SmokedFish,Berries,Roots-reserveRoots,
            PackedSupper ? 0 : Available(Good.Bread),PackedSupper);
        public int CoveredAtNextSupper() => NextSupper().Served;

        public int SupperCost => StoredLoavesNeeded(Villagers);
        public int Beds
        {
            get
            {
                int beds = 0;
                foreach (Site s in Sites) beds += s.HomeBeds;
                return beds;
            }
        }

        public Site HomeOf(Worker w)
        {
            if(w.Adventurer) return null;
            foreach(var s in Sites)
                if((s.ResidentFaces & (1L<<w.Face))!=0) return s;
            return null;
        }

        internal void FillHomes()
        {
            foreach(var child in Children) if(ChildHome(child)==null) House(child.Face);
            foreach(var w in Workers) if(!w.Adventurer && HomeOf(w)==null) House(w.Face);
            void House(int face)
            {
                foreach(var s in Sites)
                {
                    if(s.HomeBeds==0 || s.Occupants>=s.HomeBeds) continue;
                    s.ResidentFaces |= 1L<<face;
                    break;
                }
            }
        }

        public bool ValidHomes()
        {
            long eligible=0;
            foreach(var c in Children) eligible|=1L<<c.Face;
            int housed=0;
            foreach(var w in Workers)
            {
                if(!w.Meals.Valid || (w.Adventurer && w.Meals.Latest!=Plate.None)) return false;
                if(!w.Adventurer) eligible |= 1L<<w.Face;
            }
            foreach(var s in Sites)
            {
                long mask=s.ResidentFaces;
                if(mask==0) continue;
                if(!s.IsHome || !s.Complete || (mask & ~eligible)!=0) return false;
                eligible &= ~mask;
                int count=s.Occupants;
                if(count>s.HomeBeds) return false;
                housed+=count;
            }
            return housed==Math.Min(Beds,Villagers);
        }

        public const int WarningLimit=3;
        public string LastDeparture="";
        public int DepartureDay, LastDiners;
        public int Happiness(Worker w) => w.Adventurer ? 100 : (HomeOf(w)!=null ? 50 : 0) + (w.MissedMeals==0 ? 50 : 0);
        public string Mood(Worker w) => w.Adventurer ? "Post lodging" : Happiness(w)==100 ? "Happy" :
            w.MissedMeals==0 ? "No bed" : HomeOf(w)==null ? "Cold & hungry" : "Hungry";
        public readonly struct WorkBenefits
        {
            public readonly int Basic,Hall,Variety,Smoked,Furniture,Sharing;
            public int Total => Basic+Hall+Variety+Smoked+Furniture+Sharing;

            public WorkBenefits(Town town,Worker w)
            {
                Basic=15;
                Hall=town.HallBonus;
                Variety=w.Meals.Varied ? 5 : 0;
                Smoked=w.Meals.Latest==Plate.Smoked ? 5 : 0;
                Furniture=town.HomeOf(w)?.Furnished==true ? FurniturePoints : 0;
                Sharing=town.SharingBonus(w) ? 5 : 0;
            }
        }

        public const int FurniturePoints=5;
        bool BenefitsActive(Worker w) => !ColdWork && Happiness(w)==100;

        public (int ready,int adults) TableBenefit(Site cottage)
        {
            int ready=0,adults=0;
            foreach(var w in Workers)
            {
                if(HomeOf(w)!=cottage) continue;
                adults++;
                if(BenefitsActive(w)) ready++;
            }
            return (ready,adults);
        }

        public WorkBenefits Savings(Worker w) => BenefitsActive(w) ? new WorkBenefits(this,w) : default;
        public int WorkSaving(Worker w) => Savings(w).Total;
        int VillageWork(Worker w,int ticks) => ticks-ticks*WorkSaving(w)/100;

        // A warning is a whole dawn of notice. Only one person can leave at
        // the next review, and nobody abandons a job or a load in transit.
        void ReviewHomes()
        {
            int leaving=-1;
            uint best=uint.MaxValue;
            for(int i=0;i<Workers.Count;i++)
            {
                Worker w=Workers[i];
                bool relief=w.Toasted && !w.ReliefUsed;
                w.Toasted=false;
                bool settled=Happiness(w)==100;
                if(settled) w.ReliefUsed=false;
                if(settled || i==Controlled || i==Player || Adults<=2)
                {
                    w.Warnings=0;
                    continue;
                }
                if(relief) { w.ReliefUsed=true; continue; }
                if(w.MissedMeals>0 && Remedies>0) { Remedies--; continue; }
                if(HomeOf(w)==null && Blankets>0) { Blankets--; continue; }
                if(w.Warnings<WarningLimit) { w.Warnings++; continue; }
                if((w.Task!=Work.Sleeping && w.Task!=Work.Idle) || w.Cargo!=Good.None) continue;
                uint rank=SettlementOrder.Preference(LayoutSeed,PlanningRound,Day*17+w.Face);
                if(leaving<0 || rank<best) { best=rank; leaving=i; }
            }
            if(leaving<0) return;
            Worker guest=Workers[leaving];
            LastDeparture=guest.Name+" left · "+Mood(guest);
            DepartureDay=Day;
            foreach(var slot in guest.Slots) if(!slot.Empty) Receive(slot);
            foreach(var slot in guest.Chest) if(!slot.Empty) Receive(slot);
            ReleaseHut(guest);
            var home=HomeOf(guest);
            if(home!=null) home.ResidentFaces &= ~(1L<<guest.Face);
            Workers.RemoveAt(leaving);
            Friendships.RemoveAll(pair=>pair.Includes(guest.Face));
            if(home!=null) FillHomes();
            if(Player>leaving) Player--;
            if(Controlled>leaving) Controlled--;
            if(Haulers>HaulerLimit) SetHaulers(HaulerLimit);
            if(Steward==leaving)
            {
                Steward=Workers.FindIndex(w=>!w.Adventurer && !Travelling(w) && (Controlled<0 || Workers[Controlled]!=w));
                if(Steward<0) Temporary=false;
            }
            else if(Steward>leaving) Steward--;
        }

        // Offer a single short outing after deliveries and construction have picked
        // their workers. Leave at least two people at the hall for new orders.
        void StartVisit(WorkerScheduler scheduler)
        {
            StartInnVisit(scheduler);
            const int interval = 12*20, margin = 20*20;
            if(NeighboursOpen && DayTick%(DaySeconds*20/24)==0 && StartNeighbourWalk(scheduler)) return;
            if (DayTick < margin || DayTick >= SupperTick-ShortRest || DayTick%interval != 0 || (!SquareOpen && !BonfireOpen && Sites.Count<2)) return;
            bool AvailableForVisit(Worker w) => NeighboursOpen ? FreeForWalk(w,scheduler) : scheduler.Available(w);
            int turn = DayTick/interval + Day*3;
            int idle = 0, visiting = 0;
            Worker guest = null;
            for (int i=0; i<Workers.Count; i++)
            {
                Worker w = Workers[(i+turn)%Workers.Count];
                if (w.Task==Work.Visit || w.Task==Work.StrollHome || w.Task is Work.Square or Work.Bonfire) visiting++;
                if (!AvailableForVisit(w)) continue;
                idle++;
                if (guest==null) guest=w;
            }
            // Leave enough time for both walks and a complete visit before supper.
            bool TimeForVisit(int x,int z)
            {
                int walk=Route(Cell(HomeX,HomeZ),Cell(x,z),null);
                return walk>=0 && DayTick+FullRest+2*walk<SupperTick;
            }
            // First break at 24 seconds, before the first house visit can occupy the pair.
            bool celebrate=OpenMeadow && FoundedVillage && GatheringDay==0 && Villagers>=10;
            // A cottage visit may overlap dusk. Keep a single pair on public outings.
            bool fireside=!FoundedVillage && BonfireOpen && DayTick==12*interval &&
                !Workers.Exists(w=>w.Task is Work.Square or Work.Bonfire) && TimeForVisit(BonfireX,BonfireZ);
            if(idle>=4 && (fireside || visiting==0 && SquareOpen &&
                (celebrate || !FoundedVillage && DayTick%(4*interval)==2*interval) && TimeForVisit(SquareX,SquareZ)))
            {
                if(celebrate && !fireside) GatheringDay=Day;
                // Rotate the invitation and walk from the hall to the chosen gathering place.
                int seats=2;
                for(int i=0;i<Workers.Count;i++)
                {
                    var w=Workers[(i+turn)%Workers.Count];
                    if(!AvailableForVisit(w)) continue;
                    w.Task=fireside ? Work.Bonfire : Work.Square;
                    w.Revision=-1;
                    w.Timer=FullRest;
                    w.Status=fireside ? "Walking to the bonfire" : "Walking to the square";
                    if(--seats==0) break;
                }
                return;
            }
            if (FoundedVillage || idle<3 || visiting>=2) return;
            if(!ChooseVisit(guest) || visiting!=0 || idle<4) return;
            var home=Sites[guest.SiteIndex];
            if(!home.Furnished || HomeOf(guest)!=home) return;
            foreach(var other in Workers)
                if(scheduler.Available(other) && HomeOf(other)==home)
                {
                    ChooseVisit(other,guest.SiteIndex);
                    break;
                }
        }

        bool ChooseVisit(Worker w,int sharedHome=0)
        {
            Outing plan = PlanVisit(w,sharedHome:sharedHome);
            if (plan.Gate == 0) return false;
            BeginVisit(w,plan.Gate);
            return true;
        }

        void BeginVisit(Worker w,int gate)
        {
            w.Task = Work.Visit;
            w.SiteIndex = gate;
            w.Timer = 0;
            w.Path.Clear();
            w.Cursor = 0;
            w.Revision = MapRevision;
            w.Status = gate==-1 ? "Walking to the Lantern Inn" : "Visiting the " + Sites[gate].Kind.ToString().ToLowerInvariant();
        }

        void Visit(Worker w)
        {
            if(w.SiteIndex==-1) { VisitInn(w); return; }
            if (DayTick >= SupperTick)
            {
                w.GoHome();
                return;
            }
            Site destination = Sites[w.SiteIndex];
            bool changed = w.Revision != MapRevision;
            if (w.Timer > 0)
            {
                if (changed)
                {
                    int back = ReturnTicks(destination);
                    w.Revision = MapRevision;
                    w.Timer = back < 0 ? 0 : Math.Min(w.Timer,SupperTick-DayTick-back);
                }
                if (--w.Timer <= 0)
                {
                    w.GoHome();
                    w.Task=Work.StrollHome;
                    w.Status="Strolling home";
                }
                return;
            }
            // Finish the current step before reconsidering the route. Work
            // and player takeovers use their existing interruption paths.
            if (changed && w.Steps == 0)
            {
                if (!ChooseVisit(w)) { w.GoHome(); return; }
                destination = Sites[w.SiteIndex];
            }
            if (Walk(w,destination.GateX,destination.GateZ))
            {
                // Reconstruct the remaining actions from the gate facts.
                // No speculative plan is stored in the save.
                w.Timer = PlanVisit(w,w.SiteIndex).Pause;
                if (w.Timer == 0) { w.GoHome(); return; }
                w.Revision = MapRevision;
                w.Status = (w.Timer == FullRest ? "Resting at the " : "Brief visit to the ") +
                    destination.Kind.ToString().ToLowerInvariant();
            }
            else if (w.Steps == 0 && w.Path.Count == 0) w.GoHome();
        }

        void DailyLife()
        {
            if (++DayTick == DaySeconds*20)
            {
                DayTick = 0;
                Day++;
                if(CurrentSeason==Season.Spring) LastHeatNeed=LastHeatUsed=0;
                if(History.Count==7) History.RemoveAt(6);
                History.Insert(0,Today);
                Today=new EconomyDay();
                OpenDay();
                Contract=ContractState.Open;
                ReviewHomes();
                DirectionGift();
                SquareDawn();
                FamilyDawn();
                RenewWildSeeds();
            }
            if (DayTick==0 || NeighboursOpen && DayTick<=WakeWindow)
                for(int i=0;i<Adults;i++)
                {
                    var w=Workers[i];
                    if(w.Task is Work.Rest or Work.Sleeping && DayTick>=ShiftDelay(i)) w.GoHome();
                }
            if (DayTick == SupperTick)
            {
                HeatHomes();
                LastDiners=Villagers;
                var meal=NextSupper();
                Fish-=meal.Fish;
                SmokedFish-=meal.Smoked;
                Berries-=meal.Fruit;
                Roots-=meal.Roots;
                Take(Good.Bread,meal.Loaves);
                Today.Consume(Good.Bread,meal.Loaves);
                Today.Fresh.Used+=meal.Fish+meal.Smoked+meal.Fruit+meal.Roots;
                Today.Supper+=meal.Loaves;
                LastSupper=meal.Served;
                Today.Diners=LastDiners;
                Today.Fed=LastSupper;
                MealsServed += LastSupper;
                // Prioritise anyone who went without last night.
                int adultMeals=FeedChildren(meal);
                var diners = Workers.GetRange(0,Adults);
                diners.Sort((a,b) => b.MissedMeals.CompareTo(a.MissedMeals));
                for (int i=0; i<diners.Count; i++)
                {
                    diners[i].Meals.Record(meal.Portion(Children.Count+i,Day,PackedSupper));
                    diners[i].MissedMeals = i < adultMeals ? 0 : diners[i].MissedMeals+1;
                }
                PackedSupper=false;
            }
        }

        // Spread the off-duty roster over the first hour, rotating the order each day.
        internal const int WakeWindow=DaySeconds*20/24;
        int ShiftDelay(int i) => NeighboursOpen ? (i+Day)%Adults*WakeWindow/Adults : 0;

        // Check after arrivals so someone finishing a late load can go home
        // before another assignment takes them straight out of the hall.
        void EndShift()
        {
            if (DayTick < NightTick) return;
            // Keep two rotating night workers available. Finish existing loads first.
            for (int i=0; i<Workers.Count; i++)
            {
                Worker w = Workers[i];
                if (w.Task != Work.Idle || (i+Day)%Adults < 2 || DayTick-NightTick<ShiftDelay(i)) continue;
                Site home = HomeOf(w);
                w.SiteIndex = home == null ? 0 : Sites.IndexOf(home);
                w.Revision = -1;
                w.Task = Work.Rest;
                w.Status = home == null ? "To the hall floor" : "Walking home";
            }
        }
    }
}
