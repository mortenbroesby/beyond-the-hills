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

    public partial class Site
    {
        internal RoomChest ChestAt(int cell)
        {
            foreach(var chest in Chests)
                if(chest.Cell==cell) return chest;
            return null;
        }

        internal void Furnish()
        {
            if(!Complete) return;
            int width=RoomWidth;
            Array.Resize(ref Floor,Math.Max(RoomVisit.InitialCells,width*RoomRows*Levels));
            switch(Kind)
            {
                case Kind.Hall:
                case Kind.Warehouse:
                    // Leave a clear aisle between pairs.
                    for(int row=0;row<3;row++)
                        Floor[StoreCell+row*2*width]=Floor[SecondStore+row*2*width]=Furnishing.Store;
                    break;
                case Kind.Longhouse:
                    for(int pair=0;pair<3;pair++)
                        Floor[1+pair*6]=Floor[4+pair*6]=Furnishing.Bed;
                    Floor[4*width+width/2]=Furnishing.Store;
                    break;
                case Kind.LoftHouse:
                    int cells=width*RoomRows;
                    for(int level=0;level<Levels;level++)
                    {
                        int start=level*cells;
                        Floor[start+1]=Floor[start+width-3]=Furnishing.Bed;
                        Floor[start+5*width+level*4]=Furnishing.Store;
                    }
                    break;
                case Kind.FamilyCottage:
                    Floor[0]=Floor[width-2]=Furnishing.Bed;
                    Floor[4*width]=Floor[5*width-2]=Furnishing.Bed;
                    Floor[StoreCell+3]=Furnishing.Store;
                    break;
                case Kind.Cottage:
                    Floor[18]=Floor[6]=Furnishing.Bed;
                    Floor[79]=Furnishing.Store;
                    break;
                case Kind.Woodcutter:
                case Kind.Sawmill:
                    Floor[SecondStore]=Furnishing.Store;
                    break;
            }
            // Inventory order drives public stock selection. Preserve existing bins.
            for(int i=0;i<Floor.Length;i++)
                if(Floor[i]==Furnishing.Store && ChestAt(i)==null)
                    Chests.Add(new RoomChest { Cell=i });
        }

        // Storage uses absolute cell addresses across levels, even while no one is visiting.
        internal bool ValidStorage(out int pieces)
        {
            pieces=0;
            int levels=Complete ? Levels : 1;
            int cells=Complete ? RoomWidth*RoomRows*levels : 0;
            if(Floor?.Length!=Math.Max(RoomVisit.InitialCells,cells) || Chests==null ||
                Chests.Count>RoomVisit.Limit*levels) return false;
            if(Complete && Kind==Kind.Hall &&
                (Floor[StoreCell]!=Furnishing.Store || Floor[SecondStore]!=Furnishing.Store)) return false;

            // Bounded by building dimensions, never by the length of a supplied save.
            Span<bool> claimed=stackalloc bool[cells];
            claimed.Clear();
            foreach(var chest in Chests)
            {
                if(chest==null || (uint)chest.Cell>=(uint)cells || claimed[chest.Cell] ||
                    chest.Slots?.Length!=Town.PackSize) return false;
                var kind=Floor[chest.Cell];
                if(kind!=Furnishing.Chest && kind!=Furnishing.Store) return false;
                claimed[chest.Cell]=true;
                foreach(var slot in chest.Slots)
                    if(!slot.Valid() || (kind==Furnishing.Store && slot.Fresh!=0)) return false;
            }
            for(int i=0;i<Floor.Length;i++)
            {
                if(Floor[i]==Furnishing.None) continue;
                if(i>=cells || (Floor[i] is Furnishing.Chest or Furnishing.Store && !claimed[i])) return false;
                pieces++;
            }
            return true;
        }
    }
}
