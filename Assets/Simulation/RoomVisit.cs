using System;

namespace Hills
{
    // Only the furnishing persists. The walker remains at the approach point in world space.
    public sealed class RoomVisit
    {
        public const int InitialCells=15*13, MaxCells=17*16, Limit=9;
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
        bool VillageHall => House.Kind==Kind.Hall && !Merchant && Ruin==null;
        public bool HallRack(int cell) => VillageHall && cell>=Cells-4*Width && cell<Cells &&
            (cell%Width<5 || cell%Width>=Width-5);
        bool Hearth(int cell) => VillageHall && cell%Width==Width-1 &&
            cell/Width>=Rows/2-2 && cell/Width<Rows/2+2;
        bool FixedEquipment(int cell) => HallRack(cell) || Hearth(cell) || WorkArea(cell);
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
        public bool Open(int cell) => House.Enterable && cell>=0 && cell<Cells && anchors[cell]<0 && !FixedEquipment(cell) &&
            (cell!=HostCell || (!SurveyorPresent && !HunterPresent && !Merchant));

        bool IndexFloor()
        {
            Array.Fill(anchors,-1);
            Count=Beds=0;
            if((Level+1)*Cells>House.Floor.Length) return false;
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
                    if(IsDoor(cell) || FixedEquipment(cell) || anchors[cell]>=0) return false;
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
                if(!FixedEquipment(i) && parent[anchors[i]<0 ? i : anchors[i]]<0) return false;
            return true;
        }

        public static bool Valid(Site house)
        {
            if(!house.ValidStorage(out int pieces)) return false;
            if(pieces==0) return true;
            // Outdoor timber yards have one public bin and no walkable interior.
            if(house.Kind is Kind.Sawmill or Kind.Woodcutter)
                return house.Complete && pieces==1 && house.Floor[house.SecondStore]==Furnishing.Store;
            var room=new RoomVisit(house);
            for(int i=0;i<house.Levels;i++)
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
        public PackSlot[] ChestSlots => House.ChestAt(selectedChest)?.Slots;

        public bool CanEdit(int cell)
        {
            int anchor=Anchor(cell);
            return !House.PersonalHome && House.RoomOrder==Furnishing.None && !Merchant && Ruin==null && anchor>=0 && !House.FixedChest(StorageCell(anchor)) &&
                House.ChestAt(StorageCell(anchor))?.Empty!=false;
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
}
