using System;
using System.Collections.Generic;

namespace Hills
{
    // A live view of existing custody records. Never keep a second stock balance.
    internal readonly struct HallSupply
    {
        readonly int[] stock;
        readonly List<Site> sites;
        readonly List<Worker> workers;
        readonly List<Recovery> recoveries;

        public HallSupply(int[] stock, List<Site> sites, List<Worker> workers, List<Recovery> recoveries)
        {
            this.stock = stock;
            this.sites = sites;
            this.workers = workers;
            this.recoveries = recoveries;
        }

        static PackSlot Item(Good good) => new PackSlot {Good=good,IsOre=good==Good.None};

        // Chest contents are the stock. Only camp supplies and excess deliveries
        // live outside. Iterate in stable building and furnishing order.
        public int Available(Good good)
        {
            int count=stock[(int)good];
            foreach(var site in sites)
                foreach(var chest in site.Chests)
                    if(site.Floor[chest.Cell]==Furnishing.Store)
                        count+=SlotInventory.Total(chest.Slots,Item(good),false);
            return count;
        }

        public int PublicSlots
        {
            get
            {
                int count=0;
                foreach(var site in sites)
                    foreach(var chest in site.Chests)
                        if(site.Floor[chest.Cell]==Furnishing.Store) count+=chest.Slots.Length;
                return count;
            }
        }

        public bool HasSpace(Good good) => SpaceFor(good,true)>0;

        public int SpaceFor(Good good) => SpaceFor(good,false);

        int SpaceFor(Good good,bool firstMatch)
        {
            if(!sites[0].Complete) return Math.Max(0,4-stock[(int)good]);
            int space=0;
            foreach(var site in sites)
                foreach(var chest in site.Chests)
                    if(site.Floor[chest.Cell]==Furnishing.Store)
                    {
                        space+=SlotInventory.Total(chest.Slots,Item(good),true);
                        if(firstMatch && space>0) return space;
                    }
            return space;
        }

        public void Deposit(Good good,int amount)
        {
            if(amount<=0) return;
            var part=Item(good);
            part.Count=amount;
            for(int pass=0;pass<2;pass++)
                foreach(var site in sites)
                    foreach(var chest in site.Chests)
                        if(site.Floor[chest.Cell]==Furnishing.Store && SlotInventory.Fill(chest.Slots,ref part,pass==1)) return;
            stock[(int)good]+=part.Count;
        }

        public void Shelve()
        {
            for(int i=0;i<stock.Length;i++)
            {
                int amount=stock[i];
                stock[i]=0;
                Deposit((Good)i,amount);
            }
        }

        public void Withdraw(Good good,int amount)
        {
            int outside=Math.Min(amount,stock[(int)good]);
            stock[(int)good]-=outside;
            amount-=outside;
            if(amount==0) return;
            var item=Item(good);
            foreach(var site in sites)
                foreach(var chest in site.Chests)
                    if(site.Floor[chest.Cell]==Furnishing.Store)
                        for(int i=0;i<chest.Slots.Length;i++)
                        {
                            ref var slot=ref chest.Slots[i];
                            if(!slot.Matches(item)) continue;
                            amount-=slot.Remove(Math.Min(amount,slot.Count)).Count;
                            if(amount==0) return;
                        }
            throw new InvalidOperationException("Missing village stock");
        }

        public int Overflow
        {
            get
            {
                int count=0,limit=sites[0].Complete ? 0 : 4;
                foreach(int n in stock) count+=Math.Max(0,n-limit);
                return count;
            }
        }

        public int Carried(Good g)
        {
            int count = 0;
            foreach (Worker w in workers) if (w.Cargo == g) count+=w.LoadCount;
            return count;
        }

        public int Reserved(Good g)
        {
            int count = 0;
            foreach (Site site in sites)
            {
                // Until completion these can still be recovered by cancelling.
                if (!site.Complete)
                {
                    if (g == Good.Plank) count += site.Planks;
                    if (g == Good.Stone) count += site.Stones;
                }
                count += site.Stores[(int)g];
                if (site.Ready == g) count += site.ReadyCount;
            }
            foreach (Recovery r in recoveries) if (r.Good == g) count+=r.Units;
            foreach (Worker w in workers) if (w.Task == Work.Recover && w.Product == g) count+=w.Freight.Empty ? 1 : w.Freight.Count;
            return count;
        }

        // A supplier can consume its own reserve, never the other supplier's.
        // Founding can use a plank before the hall opens for personal transfers.
        int ProtectedPlanks(Kind project) => ProtectedPlanks(project==Kind.Woodcutter,project==Kind.Sawmill);

        internal int ProtectedPlanks(bool woodAccounted,bool millAccounted)
        {
            int floor = 0;
            if (!woodAccounted && !Secured(Kind.Woodcutter)) floor++;
            if (!millAccounted && !Secured(Kind.Sawmill)) floor++;
            return floor;
        }

        public bool CanSpendPlank(Kind project,int count=1) => Available(Good.Plank) >= count+ProtectedPlanks(project);
        public int SparePlanks => !sites[0].Complete ? 0 :
            Math.Max(0, Available(Good.Plank) - ProtectedPlanks(Kind.Hall));

        bool Secured(Kind kind)
        {
            for (int i = 1; i < sites.Count; i++)
            {
                Site s = sites[i];
                if (s.Kind != kind) continue;
                if (s.Complete || (!s.Suspended && s.Planks > 0)) return true;
                foreach (Worker w in workers)
                    if (w.SiteIndex == i && w.Cargo == Good.Plank) return true;
            }
            return false;
        }
    }
}
