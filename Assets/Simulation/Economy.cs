using System;

namespace Hills
{
    public enum Oven { Flour, Labour, Delivery, Baking, Collection, Full, Paused }

    [Serializable]
    public sealed class EconomyDay
    {
        public int[] Opening=new int[ProductionCatalog.GoodSlots];
        public int[] Time=new int[7];
        public int Baked, Supper, Biscuits, Fed, Diners;

        public int Ticks(Oven activity) => Time[(int)activity];
        public bool Valid(int capacity) => Opening?.Length==ProductionCatalog.GoodSlots && Time?.Length==7 &&
            Array.TrueForAll(Opening,n=>n>=0) && Array.TrueForAll(Time,n=>n>=0) &&
            Baked>=0 && Supper>=0 && Biscuits>=0 && Fed>=0 && Fed<=Diners && Diners<=capacity;
    }

    public partial class Town
    {
        public EconomyDay Today=new EconomyDay(), Yesterday=new EconomyDay();

        public bool ValidEconomy()
        {
            if(Today?.Valid(Capacity)!=true || Yesterday?.Valid(Capacity)!=true ||
                HaulPriority<0 || HaulPriority>=Sites.Count || HaulPriority!=0 && !Sites[HaulPriority].SharedRoute) return false;
            foreach(var s in Sites)
                if(s.StockTarget<0 || s.StockTarget>s.MaxTarget || s.MadeToday<0 || s.MadeToday>DaySeconds*20 ||
                    (!s.HasOrders && (s.StockTarget!=0 || s.MadeToday!=0))) return false;
            return true;
        }

        public int OrderStock(Site s) => s.Kind==Kind.Woodcutter ? s.Logs :
            Available(ProductionCatalog.Building(s.Kind).Product);

        public bool TargetMet(Site s) => s.StockTarget>0 && OrderStock(s)>=s.StockTarget;

        // A load moving between a rack, a carrier and a workshop stays in the village.
        int Inventory(Good g) => Available(g)+Carried(g)+Reserved(g);

        internal void OpenDay()
        {
            foreach(var s in Sites) s.MadeToday=0;
            for(int i=1;i<Today.Opening.Length;i++) Today.Opening[i]=Inventory((Good)i);
        }

        public int Balance(Good g,bool yesterday=false) => yesterday
            ? Today.Opening[(int)g]-Yesterday.Opening[(int)g]
            : Inventory(g)-Today.Opening[(int)g];

        // Count one state per completed bakery per tick, including night shifts.
        void RecordOven(Site site,Oven state)
        {
            if(site.Kind==Kind.Bakery && site.Complete) Today.Time[(int)state]++;
        }
    }
}
