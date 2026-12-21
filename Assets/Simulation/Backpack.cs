using System;

namespace Hills
{
    [Serializable]
    public struct PackSlot
    {
        public Good Good;
        public Gear Tool;
        public bool Iron, IsOre;
        public int Count, Fresh; // Harvested pieces that still carry a seed.
        public bool Empty => Count == 0;
        public int Limit => Tool != Gear.None ? 1 : IsOre ? 20 : ProductionCatalog.Item(Good).Stack;

        internal bool Valid()
        {
            if (Good < Good.None || Good > Good.Biscuit || Tool < Gear.None || Tool > Gear.Lantern || (Tool==Gear.Lantern && Iron)) return false;
            int kinds = (Good != Good.None ? 1 : 0) + (IsOre ? 1 : 0) + (Tool != Gear.None ? 1 : 0);
            return kinds == (Empty ? 0 : 1) && Count >= 0 && Count <= Limit &&
                (!Iron || Tool != Gear.None) && Fresh >= 0 && Fresh <= Count &&
                (Fresh == 0 || Good == Good.Grain || Good == Good.Log);
        }

        internal bool Matches(PackSlot other) =>
            Good == other.Good && IsOre == other.IsOre && Tool == Gear.None && other.Tool == Gear.None;

        internal PackSlot Remove(int amount)
        {
            PackSlot part = this;
            part.Count = amount;
            part.Fresh = Math.Min(amount,Fresh);
            Count -= amount;
            Fresh -= part.Fresh;
            if (Empty) this = default;
            return part;
        }

        internal void Merge(PackSlot part)
        {
            if (Empty) this = part;
            else { Count += part.Count; Fresh += part.Fresh; }
        }
    }

    public partial class Worker
    {
        public PackSlot[] Slots = new PackSlot[Town.PackSize];
        public PackSlot[] Chest = new PackSlot[Town.PackSize];
        public int Selected, Equipped = -1;
        PackSlot Active => Equipped>=0 && Slots!=null && Equipped<Slots.Length ? Slots[Equipped] : default;
        public Gear Gear => Active.Tool;
        public bool IronTool => Active.Iron;
        public int Packed
        {
            get
            {
                int count=0;
                foreach(var slot in Slots) if(!slot.Empty) count++;
                return count;
            }
        }
        public int FreshGrain
        {
            get
            {
                int count=0;
                foreach(var slot in Slots) if(slot.Good==Good.Grain) count+=slot.Fresh;
                return count;
            }
        }
        public int Count(Good good) => good == Good.None ? 0 : Total(new PackSlot {Good=good});
        public int Ore => Total(new PackSlot {IsOre=true});
        public int Room(Good good) => Total(new PackSlot {Good=good},true);
        public int OreRoom => Total(new PackSlot {IsOre=true},true);
        public bool ValidPack() =>
            Slots?.Length == Town.PackSize && Selected >= 0 && Selected < Slots.Length &&
            (Equipped == -1 || Equipped >= 0 && Equipped < Slots.Length && Slots[Equipped].Tool != Gear.None) &&
            Array.TrueForAll(Slots,s => s.Valid()) && Chest?.Length == Town.PackSize &&
            Array.TrueForAll(Chest,s => s.Valid());

        int Total(PackSlot kind,bool room=false) => Total(Slots,kind,room);

        internal static int Total(PackSlot[] slots,PackSlot kind,bool room)
        {
            int sum=0;
            foreach(var slot in slots)
                if (room && slot.Empty) sum+=kind.Limit;
                else if (slot.Matches(kind)) sum+=room ? slot.Limit-slot.Count : slot.Count;
            return sum;
        }

        public bool Add(Good good,int amount=1,bool fresh=false) =>
            AddStack(new PackSlot {Good=good,Count=amount,Fresh=fresh ? amount : 0});
        public bool AddOre(int amount) => AddStack(new PackSlot {IsOre=true,Count=amount});
        bool AddStack(PackSlot stack) => AddStack(Slots,stack);

        internal static bool AddStack(PackSlot[] slots, PackSlot stack)
        {
            if (stack.Count<=0 || (stack.Fresh>0 && stack.Good!=Good.Log && stack.Good!=Good.Grain) ||
                Total(slots,stack,true)<stack.Count) return false;
            // Fill partial stacks before taking another slot, even after rearranging.
            return Fill(slots,ref stack,false) || Fill(slots,ref stack,true);
        }

        internal static bool Fill(PackSlot[] slots,ref PackSlot stack,bool empty)
        {
            for(int i=0; i<slots.Length; i++)
            {
                if (empty ? !slots[i].Empty : !slots[i].Matches(stack)) continue;
                int amount=Math.Min(stack.Count,stack.Limit-slots[i].Count);
                if (amount==0) continue;
                slots[i].Merge(stack.Remove(amount));
                if (stack.Empty) return true;
            }
            return false;
        }

        internal int Spend(Good good,int amount)
        {
            for(int i=0;i<Slots.Length && amount>0;i++)
                if(Slots[i].Good==good) amount-=Slots[i].Remove(Math.Min(amount,Slots[i].Count)).Count;
            return amount;
        }
    }

    public partial class Town
    {
        public const int PackSize=24;
        public bool CanArrangePack => Controlled>=0 && Depth==0 && !HasTarget &&
            Workers[Controlled].Task==Work.Manual && Workers[Controlled].Steps==0;

        public bool Unequip(RoomVisit room=null)
        {
            if (!CanOpenChest(room) || Workers[Controlled].Equipped<0) return false;
            Workers[Controlled].Equipped=-1;
            return true;
        }

        public bool CanOpenChest(RoomVisit room) => room==null ? AtHall :
            AtDoor(room.House) && room.ChestSlots!=null;

        public int ChestAmount(bool store,int index,bool stack,RoomVisit roomVisit=null)
        {
            if (!CanOpenChest(roomVisit) || index<0 || index>=PackSize) return 0;
            Worker w=Workers[Controlled];
            if (store && w.Equipped==index) return 0;
            PackSlot item=(store ? w.Slots : roomVisit==null ? w.Chest : roomVisit.ChestSlots)[index];
            if (item.Empty) return 0;
            int room=Worker.Total(store ? (roomVisit==null ? w.Chest : roomVisit.ChestSlots) : w.Slots,item,true);
            if(!store && roomVisit?.Shared==true && item.Good==Good.Plank) room=Math.Min(room,SparePlanks);
            return Math.Min(stack ? item.Count : 1,room);
        }

        public bool TransferChest(bool store,int index,bool stack,RoomVisit roomVisit=null)
        {
            int amount=ChestAmount(store,index,stack,roomVisit);
            if (amount==0) return false;
            Worker w=Workers[Controlled];
            var source=store ? w.Slots : roomVisit==null ? w.Chest : roomVisit.ChestSlots;
            var remainder=source[index];
            var part=remainder.Remove(amount);
            bool shared=store && roomVisit?.Shared==true;
            var deposit=part;
            if(shared) deposit.Fresh=0;
            if (!Worker.AddStack(store ? (roomVisit==null ? w.Chest : roomVisit.ChestSlots) : w.Slots,deposit)) return false;
            if(shared) ReleaseSeeds(part);
            source[index]=remainder;
            return true;
        }

        public bool SelectSlot(int index)
        {
            if (!CanArrangePack || index<0 || index>=PackSize) return false;
            Worker w=Workers[Controlled];
            w.Selected=index;
            if(w.Slots[index].Tool!=Gear.None) w.Equipped=index;
            return true;
        }

        public bool MoveSlot(int from,int to,bool split=false)
        {
            if (!CanArrangePack || from<0 || from>=PackSize || to<0 || to>=PackSize || from==to) return false;
            Worker w=Workers[Controlled];
            var slots=w.Slots;
            if (slots[from].Empty) return false;
            if (slots[to].Empty || slots[to].Matches(slots[from]))
            {
                int count=slots[from].Count;
                int amount=Math.Min(split ? count/2 : count,slots[from].Limit-slots[to].Count);
                if (amount==0) return false;
                slots[to].Merge(slots[from].Remove(amount));
            }
            else
            {
                if(split) return false;
                (slots[from],slots[to])=(slots[to],slots[from]);
            }
            if(w.Equipped==from) w.Equipped=to;
            else if(w.Equipped==to) w.Equipped=from;
            w.Selected=to;
            return true;
        }
    }
}
