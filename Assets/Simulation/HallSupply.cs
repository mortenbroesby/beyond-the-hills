using System;
using System.Collections.Generic;

namespace Hills
{
    internal readonly struct GoodsStock
    {
        public readonly int Stored,Carried,Reserved;
        public int Total => Stored+Carried+Reserved;

        public GoodsStock(int stored,int carried,int reserved)
        {
            Stored=stored;
            Carried=carried;
            Reserved=reserved;
        }
    }

    // A fresh cursor per pass keeps public ownership and iteration order identical
    // for stock, tool recovery and refunds without allocating an iterator per tick.
    internal struct PublicChests
    {
        readonly List<Site> sites;
        int siteIndex,chestIndex;

        internal PublicChests(List<Site> sites)
        {
            this.sites=sites;
            siteIndex=chestIndex=0;
            Current=null;
        }

        public RoomChest Current { get; private set; }
        public PublicChests GetEnumerator() => new PublicChests(sites);

        public bool MoveNext()
        {
            while(siteIndex<sites.Count)
            {
                var site=sites[siteIndex];
                while(chestIndex<site.Chests.Count)
                {
                    var chest=site.Chests[chestIndex++];
                    if(site.Floor[chest.Cell]!=Furnishing.Store) continue;
                    Current=chest;
                    return true;
                }
                siteIndex++;
                chestIndex=0;
            }
            return false;
        }
    }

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

        internal PublicChests Chests => new PublicChests(sites);

        // Chest contents are the stock. Only camp supplies and excess deliveries
        // live outside. Iterate in stable building and furnishing order.
        public int Available(Good good)
        {
            int count=stock[(int)good];
            var item=Item(good);
            foreach(var chest in Chests) count+=SlotInventory.Count(chest.Slots,item);
            return count;
        }

        public int PublicSlots
        {
            get
            {
                int count=0;
                foreach(var chest in Chests) count+=chest.Slots.Length;
                return count;
            }
        }

        public bool HasSpace(Good good) => SpaceFor(good,true)>0;

        public int SpaceFor(Good good) => SpaceFor(good,false);

        int SpaceFor(Good good,bool firstMatch)
        {
            if(!sites[0].Complete) return Math.Max(0,4-stock[(int)good]);
            int space=0;
            var item=Item(good);
            foreach(var chest in Chests)
            {
                space+=SlotInventory.Space(chest.Slots,item);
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
                foreach(var chest in Chests)
                    if(SlotInventory.Fill(chest.Slots,ref part,pass==1)) return;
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
            foreach(var chest in Chests)
            {
                amount=SlotInventory.Withdraw(chest.Slots,item,amount);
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

        public GoodsStock Count(Good good,List<YardMachine> machines) =>
            new GoodsStock(Available(good),Carried(good),Reserved(good,machines));

        public int Reserved(Good g,List<YardMachine> machines)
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
            if(g==Good.Log)
                foreach(var machine in machines) count+=machine.Logs;
            return count;
        }

        // A supplier can consume its own reserve, never the other supplier's.
        // Founding can use a plank before the hall opens for personal transfers.
        internal BuildingCost TimberReserve(bool woodAccounted,bool millAccounted) =>
            (woodAccounted ? default(BuildingCost) : Outstanding(Kind.Woodcutter)) +
            (millAccounted ? default(BuildingCost) : Outstanding(Kind.Sawmill));

        public bool CanSpendPlank(Kind project,int count=1) => Available(Good.Plank) >= count+
            TimberReserve(project==Kind.Woodcutter,project==Kind.Sawmill).Planks;
        public int Transferable(Good good,int stored) => good switch
        {
            Good.Plank => !sites[0].Complete ? 0 : Math.Max(0,stored-TimberReserve(false,false).Planks),
            Good.Stone => Math.Max(0,stored-Outstanding(Kind.Sawmill).Stone),
            _ => stored
        };

        public int SparePlanks => Transferable(Good.Plank,Available(Good.Plank));
        public int SpareStone => Transferable(Good.Stone,Available(Good.Stone));

        public bool CanDispatchPlank(int index)
        {
            var site=sites[index];
            if(!CanSpendPlank(site.Kind)) return false;
            if(site.Kind!=Kind.Sawmill || SparePlanks>0) return true;
            // Another mill may already hold part of the only affordable order.
            return Remaining(index).Planks<=Outstanding(site.Kind).Planks;
        }

        internal BuildingCost Remaining(int i)
        {
            var s=sites[i];
            var cost=new BuildingCost(s.Kind);
            int planks=cost.Planks-s.Planks,stone=cost.Stone-s.Stones;
            foreach(var w in workers)
                if(w.SiteIndex==i && w.Task==Work.Out)
                {
                    if(w.Cargo==Good.Plank) planks--;
                    if(w.Cargo==Good.Stone) stone--;
                }
            return new BuildingCost(Math.Max(0,planks),Math.Max(0,stone));
        }

        BuildingCost Outstanding(Kind kind)
        {
            var remaining=new BuildingCost(kind);
            for(int i=1;i<sites.Count;i++)
            {
                var s=sites[i];
                if(s.Kind!=kind) continue;
                if(s.Complete) return default;
                if(s.Suspended) continue;
                var bill=Remaining(i);
                // Fund a single yard. Never combine partial deliveries to different sites.
                if(bill.Planks+bill.Stone<remaining.Planks+remaining.Stone) remaining=bill;
            }
            return remaining;
        }
    }
}
