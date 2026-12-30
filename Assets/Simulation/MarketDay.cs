using System;

namespace Hills
{
    public enum Lot { Boards, Pick, Seeds, Furniture, Coat, Map, Hens }

    public partial class Town
    {
        public int MarketDay, MarketSold;
        public bool FurnitureKit, HenKit;
        public bool MarketOpen => OpenMeadow && Day%3==0 && Hour>=7 && Hour<19;
        public int MarketX => SquareOpen ? SquareX : PostX;
        public int MarketZ => SquareOpen ? SquareZ : PostZ;
        public bool AtMarket => MarketOpen && GuidingHero && !SettlersComing && !BuildingStop &&
            (SquareOpen ? AtSquare : AtPost);

        static Lot OfferOn(int day,int row) => (Lot)(((day/3-1)*3+row)%7);
        public Lot Offer(int row) => OfferOn(Day,row);
        public static int LogsFor(Lot item) => item switch {
            Lot.Pick=>3, Lot.Coat=>2, _=>1
        };
        public bool Sold(int row) => MarketDay==Day && (MarketSold & 1<<row)!=0;

        public string BarterIssue(int row)
        {
            if(!AtMarket || (uint)row>=3) return "Visit the cart";
            if(Sold(row)) return "Sold";
            var item=Offer(row);
            var w=Workers[Controlled];
            switch(item)
            {
                case Lot.Coat when SmithJob==Kit.Coat || CoatTier>0: return "Already fitted or ordered";
                case Lot.Boards when w.Room(Good.Plank)<2: return "Make space";
                case Lot.Pick when !Array.Exists(w.Slots,s=>s.Empty): return "Make space";
                case Lot.Furniture when FurnitureKit || Sites.Exists(s=>s.CabinFurnished): return "Already supplied";
                case Lot.Hens when HenKit || Sites.Exists(s=>s.Homestead): return "Already supplied";
                case Lot.Seeds when FirSeeds>int.MaxValue-4: return "Bag full";
                case Lot.Map when Known(CrossingX,48): return "Already explored";
            }
            return w.Count(Good.Log)<LogsFor(item) ? "Need logs" : "";
        }

        public bool Barter(int day,int row)
        {
            if(day!=Day || BarterIssue(row)!="") return false;
            var w=Workers[Controlled];
            var item=Offer(row);
            switch(item)
            {
                case Lot.Boards: if(!w.Add(Good.Plank,2)) return false; break;
                case Lot.Pick:
                    int slot=Array.FindIndex(w.Slots,s=>s.Empty);
                    w.Slots[slot]=new PackSlot {Tool=Gear.Pickaxe,Fit=Fitting.Gold,Count=1};
                    break;
                case Lot.Hens: HenKit=true; break;
                case Lot.Seeds: FirSeeds+=4; break;
                case Lot.Furniture: FurnitureKit=true; break;
                case Lot.Coat: CoatTier=1; break;
                case Lot.Map: Reveal(CrossingX,48,18); break;
                default: return false;
            }
            w.Spend(Good.Log,LogsFor(item));
            SellLot(row);
            return true;
        }

        void SellLot(int row)
        {
            if(MarketDay!=Day) MarketSold=0;
            MarketDay=Day;
            MarketSold|=1<<row;
        }

        internal bool ValidMarket()
        {
            if(PostSales<0 || PostSales>DailySales || OrderSales<0 ||
                OrderSales>OrderSize || OrderSales>PostSales) return false;
            if(MarketDay==0) return MarketSold==0 && !FurnitureKit && !HenKit;
            return OpenMeadow && MarketDay>=3 && MarketDay<=Day && MarketDay%3==0 &&
                (MarketDay!=Day || ClockMark>=24) && MarketSold is >=1 and <=7 &&
                (!FurnitureKit || MarketDay>=6 && !Sites.Exists(s=>s.CabinFurnished)) &&
                (!HenKit || MarketDay>=9 && !Sites.Exists(s=>s.Homestead));
        }
    }
}
