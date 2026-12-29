using System;

namespace Hills
{
    public enum Fitting { None, Brass, Gold }

    [Serializable]
    public struct PackSlot
    {
        public Good Good;
        public Gear Tool;
        public Fitting Fit;
        public bool Iron, Copper, IsOre, IsBar;
        public int Count, Fresh; // Harvested pieces that still carry a seed.
        public bool Empty => Count == 0;
        public int Limit => Tool != Gear.None ? 1 : IsOre || IsBar ? 20 : ProductionCatalog.Item(Good).Stack;

        internal bool Valid()
        {
            if((uint)Fit>(uint)Fitting.Gold || (Fit==Fitting.Gold && Tool!=Gear.Pickaxe) ||
                (Fit==Fitting.Brass && (Tool==Gear.None || Tool==Gear.Lantern))) return false;
            if (Good < Good.None || Good > Good.Gold || (Copper && (Iron || Tool!=Gear.Pickaxe)) || Tool < Gear.None || Tool > Gear.Lantern || (Tool==Gear.Lantern && Iron)) return false;
            int kinds = (Good != Good.None ? 1 : 0) + (IsOre ? 1 : 0) + (IsBar ? 1 : 0) + (Tool != Gear.None ? 1 : 0);
            return kinds == (Empty ? 0 : 1) && Count >= 0 && Count <= Limit &&
                (!Iron || Tool != Gear.None) && Fresh >= 0 && Fresh <= Count &&
                (Fresh == 0 || Good == Good.Grain || Good == Good.Log);
        }

        internal bool Matches(PackSlot other) =>
            Good == other.Good && IsOre == other.IsOre && IsBar == other.IsBar && Tool == Gear.None && other.Tool == Gear.None;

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
        public Fitting Fitted => Active.Fit;
        public bool CopperTool => Active.Copper;
        public int PickTicks(int ticks) => Gear!=Gear.Pickaxe ? ticks :
            IronTool ? ticks/2 : CopperTool ? ticks*3/4 : ticks;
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
        public int Count(Good good) => good == Good.None ? 0 : SlotInventory.Count(Slots,new PackSlot {Good=good});
        public int Ore => SlotInventory.Count(Slots,new PackSlot {IsOre=true});
        public int Room(Good good) => SlotInventory.Space(Slots,new PackSlot {Good=good});
        public int Bars => SlotInventory.Count(Slots,new PackSlot {IsBar=true});
        public bool BarRoom => SlotInventory.Space(Slots,new PackSlot {IsBar=true})>0;
        public int OreRoom => SlotInventory.Space(Slots,new PackSlot {IsOre=true});
        public bool ValidPack() =>
            Slots?.Length == Town.PackSize && Selected >= 0 && Selected < Slots.Length &&
            (Equipped == -1 || Equipped >= 0 && Equipped < Slots.Length && Slots[Equipped].Tool != Gear.None) &&
            Array.TrueForAll(Slots,s => s.Valid()) && Chest?.Length == Town.PackSize &&
            Array.TrueForAll(Chest,s => s.Valid());

        public bool Add(Good good,int amount=1,bool fresh=false) =>
            AddStack(new PackSlot {Good=good,Count=amount,Fresh=fresh ? amount : 0});
        public bool AddOre(int amount) => AddStack(new PackSlot {IsOre=true,Count=amount});
        bool AddStack(PackSlot stack) => SlotInventory.AddStack(Slots,stack);

        internal int Spend(Good good,int amount) =>
            SlotInventory.Withdraw(Slots,new PackSlot {Good=good},amount);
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

        public bool CanOpenChest(RoomVisit room) => room==null ? AtHall || AtTent :
            AtDoor(room.House) && (!room.House.PersonalHome || GuidingHero) && room.ChestSlots!=null;

        // Preview and commit both resolve live access, direction and reservations.
        int PlanChestTransfer(bool store,int index,bool stack,RoomVisit room,
            out PackSlot[] source,out PackSlot[] destination)
        {
            source=destination=null;
            if(!CanOpenChest(room) || index<0 || index>=PackSize) return 0;
            var worker=Workers[Controlled];
            if(store && worker.Equipped==index) return 0;
            var chest=room==null ? worker.Chest : room.ChestSlots;
            source=store ? worker.Slots : chest;
            destination=store ? chest : worker.Slots;
            var item=source[index];
            if(item.Empty || store && item.IsBar && room?.Shared==true) return 0;
            int limit=SlotInventory.Space(destination,item);
            if(!store && room?.Shared==true && item.Good is Good.Plank or Good.Stone)
                limit=Math.Min(limit,Transferable(item.Good));
            return Math.Min(stack ? item.Count : 1,limit);
        }

        public int ChestAmount(bool store,int index,bool stack,RoomVisit roomVisit=null) =>
            PlanChestTransfer(store,index,stack,roomVisit,out _,out _);

        public bool TransferChest(bool store,int index,bool stack,RoomVisit roomVisit=null)
        {
            int amount=PlanChestTransfer(store,index,stack,roomVisit,out var source,out var destination);
            if(amount==0) return false;
            var remainder=source[index];
            var part=remainder.Remove(amount);
            bool shared=roomVisit?.Shared==true;
            var deposit=part;
            if(shared && store) deposit.Fresh=0;
            if(!SlotInventory.AddStack(destination,deposit)) return false;
            source[index]=remainder;
            if(shared && store) ReleaseSeeds(part);
            if(shared) Today.Transfer(part.Good,store ? amount : -amount);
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
