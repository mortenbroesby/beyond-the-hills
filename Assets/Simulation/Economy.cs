using System;
using System.Collections.Generic;

namespace Hills
{
    [Serializable]
    public struct Movement
    {
        public int Made, Used, Trade, Personal;
        public bool Valid() => Made>=0 && Used>=0;
    }

    public readonly struct DailyFlow
    {
        public readonly int Opening, Closing, Made, Used, Trade, Personal;
        public int Net => Closing-Opening;
        public int Other => Net-Made+Used-Trade-Personal;

        internal DailyFlow(int opening,int closing,Movement goods)
        {
            Opening=opening;
            Closing=closing;
            Made=goods.Made;
            Used=goods.Used;
            Trade=goods.Trade;
            Personal=goods.Personal;
        }

        internal DailyFlow Portions(int start,int end,Movement fresh) =>
            new DailyFlow(2*Opening+start,2*Closing+end,new Movement {
                Made=2*Made+fresh.Made, Used=2*Used+fresh.Used, Trade=2*Trade, Personal=2*Personal });
    }

    [Serializable]
    public sealed class EconomyDay
    {
        public int[] Opening=new int[ProductionCatalog.GoodSlots];
        public Movement[] Goods=new Movement[ProductionCatalog.GoodSlots];
        public int FreshOpening;
        public Movement Fresh;

        internal void Produce(Good good,int count=1) => Goods[(int)good].Made+=count;
        internal void Consume(Good good,int count=1) => Goods[(int)good].Used+=count;
        internal void Transfer(Good good,int count)
        {
            if(good!=Good.None) Goods[(int)good].Personal+=count;
        }
        public int[] Time=new int[WorkplaceShift.FoodSlots];
        public int Baked, Supper, Fed, Diners;

        public int Ticks(SiteActivity activity) => Time[(int)activity];
        public bool Valid(int capacity) => Opening?.Length==ProductionCatalog.GoodSlots && Time?.Length==WorkplaceShift.FoodSlots &&
            FreshOpening>=0 && Fresh.Valid() && Goods?.Length==ProductionCatalog.GoodSlots &&
            Array.TrueForAll(Goods,m=>m.Valid()) &&
            Array.TrueForAll(Opening,n=>n>=0) && Array.TrueForAll(Time,n=>n>=0) &&
            Baked>=0 && Supper>=0 && Fed>=0 && Fed<=Diners && Diners<=capacity;
    }

    public partial class Town
    {
        public EconomyDay Today=new EconomyDay();
        public List<EconomyDay> History=new List<EconomyDay>();
        public EconomyDay Yesterday => History.Count>0 ? History[0] : null;
        int FreshStock => Fish+SmokedFish+Berries+Roots;

        // Age zero is still in progress. For completed days the next opening is the close.
        // A null good groups fresh food with bread in edible portions.
        public DailyFlow Flow(int age,Good? good=null)
        {
            if(age<0 || age>History.Count) throw new ArgumentOutOfRangeException(nameof(age));
            Good item=good ?? Good.Bread;
            int slot=(int)item;
            if(slot<1 || slot>=ProductionCatalog.GoodSlots) throw new ArgumentOutOfRangeException(nameof(good));
            var day=age==0 ? Today : History[age-1];
            var next=age==0 ? null : age==1 ? Today : History[age-2];
            var flow=new DailyFlow(day.Opening[slot],next?.Opening[slot] ?? Inventory(item),day.Goods[slot]);
            return good.HasValue ? flow : flow.Portions(day.FreshOpening,next?.FreshOpening ?? FreshStock,day.Fresh);
        }

        public bool ValidEconomy()
        {
            if(Today?.Valid(Capacity)!=true || History==null || History.Count>7 ||
                History.Count>=Day || History.Exists(day=>day?.Valid(Capacity)!=true) ||
                HaulPriority!=0 && (HaulPriority<0 || HaulPriority>=Sites.Count || !Sites[HaulPriority].SharedRoute)) return false;
            foreach(var s in Sites)
                if(s.Shift?.Valid()!=true || s.PreviousShift?.Valid()!=true || s.EarlierShift?.Valid()!=true ||
                    s.StockTarget<0 || s.StockTarget>s.MaxTarget || s.MadeToday<0 || s.MadeToday>DaySeconds*20 ||
                    (!s.HasOrders && (s.StockTarget!=0 || s.MadeToday!=0))) return false;
            return true;
        }

        public int OrderStock(Site s) => s.Kind==Kind.Woodcutter ? s.Logs :
            Available(s.Output);

        public bool TargetMet(Site s)
        {
            if(s.StockTarget<=0) return false;
            int units=OrderStock(s);
            // Do not start another finite cut while the target is already on its way.
            if(s.CopperOrder)
            {
                units+=Carried(Good.Copper);
                foreach(var worker in Workers)
                    if(worker.Product==Good.Copper && worker.Task is Work.Out or Work.Processing) units++;
            }
            return units>=s.StockTarget;
        }

        // A load moving between a rack, a carrier and a workshop stays in the village.
        public int Inventory(Good g) => g==Good.None ? Ore+Loads().Ore : Supply.Count(g,Machines).Total;

        public (int Total,int Free,int Carried,int Held,int Change) GoodsReport(Good good,bool yesterday)
        {
            if(good<=Good.None || good>Good.Gold) throw new ArgumentOutOfRangeException(nameof(good));
            var supply=Supply;
            var stock=supply.Count(good,Machines);
            int free=supply.Transferable(good,stock.Stored);
            return (stock.Total,free,stock.Carried,stock.Total-free-stock.Carried,
                yesterday ? PreviousBalance(good) : stock.Total-Today.Opening[(int)good]);
        }

        // Non-catalogue supplies can travel as a basket, a tool or a furnace batch.
        // Count only public property, including recoveries awaiting collection.
        public struct VillageLoads
        {
            public int Ore, Charcoal, Iron, Berries, Fish, Roots, Blankets, Remedies, Furniture;
            public int Axes, Hammers, Picks, Lanterns, GrainSeeds, MixedSeeds, FirSeeds;

            public void Add(PackSlot item)
            {
                if(item.IsOre) Ore+=item.Count;
                if(item.IsBar) Iron+=item.Count;
                switch(item.Tool)
                {
                    case Gear.Axe: Axes++; break;
                    case Gear.Hammer: Hammers++; break;
                    case Gear.Pickaxe: Picks++; break;
                    case Gear.Lantern: Lanterns++; break;
                }
            }
        }

        public VillageLoads Loads()
        {
            var loads=new VillageLoads();
            foreach(var s in Sites)
            {
                loads.Berries+=s.Baskets;
                loads.Ore+=s.ForgeOre;
                if(s.ForgeOutput) loads.Iron++;
            }
            foreach(var r in Recoveries)
            {
                loads.Add(r.Freight);
                if(r.Furniture) loads.Furniture++;
                else if(r.Good==Good.None && r.Freight.Empty) loads.Berries++;
            }
            foreach(var w in Workers)
            {
                loads.Add(w.Freight);
                if(w.CarriesSeed && w.Cargo==Good.Grain) loads.GrainSeeds++;
                if(w.CarriesSeed && w.Cargo==Good.Log) loads.FirSeeds++;
                if(w.Produce!=Crop.None) loads.MixedSeeds++;
                if(w.Catch) loads.Fish++;
                if(w.SalvagedSet) loads.Furniture++;
                else if(w.WoodBasket is WoodLoad.Apples or WoodLoad.Acorns || w.Basket || w.Task==Work.Recover && w.Product==Good.None && w.Freight.Empty) loads.Berries++;
                if(w.Produce.FieldRoot() || w.Produce==Crop.Turnip) loads.Roots+=w.Produce.Yield();
                if(w.Produce==Crop.Flax) loads.Blankets++;
                if(w.Produce==Crop.Herbs) loads.Remedies++;
                switch(w.Metal)
                {
                    case MetalLoad.Ore: loads.Ore+=2; break;
                    case MetalLoad.Fuel: loads.Charcoal++; break;
                    case MetalLoad.Charge: loads.Ore+=2; loads.Charcoal++; break;
                    case MetalLoad.Iron: loads.Iron++; break;
                    case MetalLoad.Charcoal: loads.Charcoal+=2; break;
                }
            }
            return loads;
        }

        public VillageLoads StoredTools()
        {
            var tools=new VillageLoads();
            foreach(var chest in Supply.Chests)
                foreach(var item in chest.Slots)
                    if(item.Tool!=Gear.None) tools.Add(item);
            return tools;
        }

        internal void OpenDay()
        {
            foreach(var s in Sites)
            {
                if(Tracked(s))
                {
                    if(!Furnace(s.Kind)) s.Shift.Made=s.MadeToday;
                    s.EarlierShift=s.PreviousShift;
                    s.PreviousShift=s.Shift;
                    s.Shift=new WorkplaceShift();
                }
                s.MadeToday=0;
            }
            Today.FreshOpening=FreshStock;
            for(int i=1;i<Today.Opening.Length;i++) Today.Opening[i]=Inventory((Good)i);
        }

        int PreviousBalance(Good g) => Yesterday==null ? 0 : Today.Opening[(int)g]-Yesterday.Opening[(int)g];

        public int Balance(Good g,bool yesterday=false) =>
            yesterday ? PreviousBalance(g) : Inventory(g)-Today.Opening[(int)g];
    }
}
