namespace Hills
{
    public enum TradeDistrict { None, Fishing, Farming, Forestry, Trading, Industry }

    public partial class Town
    {
        public int[] Exports=new int[6];
        public TradeDistrict Leader, FairHost;
        public int FairDay;
        public bool FairPending, FairAtFire;

        public static (Kind Anchor,Good Cargo,string Activity) Specialty(TradeDistrict district) => district switch
        {
            TradeDistrict.Fishing => (Kind.Fishery,Good.None,"Telling fishing tales"),
            TradeDistrict.Farming => (Kind.Farm,Good.Grain,"Dancing for the harvest"),
            TradeDistrict.Forestry => (Kind.Sawmill,Good.Plank,"Singing the timber song"),
            TradeDistrict.Trading => (Kind.Warehouse,Good.Stone,"Meeting stone merchants"),
            TradeDistrict.Industry => (Kind.Quarry,Good.Copper,"Showing copper samples"),
            _ => throw new System.ArgumentOutOfRangeException(nameof(district))
        };

        public bool HasDistrict(TradeDistrict district)
        {
            var anchor=Specialty(district).Anchor;
            foreach(var s in Sites)
                if(s.Kind==anchor && s.Complete && !s.Suspended) return true;
            return false;
        }

        // Smoked servings share the daily limit, but are outside the ordinary order rotation.
        public string SmokedSaleIssue => !AtPost || !FoundedVillage || !OpenMeadow ? "Visit the post" :
            SalesLeft<=0 ? "More sales tomorrow" : SmokedFish<=0 ? "No smoked fish" :
            Coins==int.MaxValue ? "Purse full" : "";

        public bool SellSmokedFish()
        {
            if(SmokedSaleIssue!="") return false;
            SmokedFish--;
            Today.Fresh.Trade--;
            Coins++;
            PostSales++;
            RecordExport(Good.None);
            return true;
        }

        void RecordExport(Good cargo)
        {
            if(!FoundedVillage || !OpenMeadow) return;
            for(var d=TradeDistrict.Fishing;d<=TradeDistrict.Industry;d++)
            {
                if(Specialty(d).Cargo!=cargo) continue;
                if(!HasDistrict(d)) return;
                int count=++Exports[(int)d];
                if(count>=2 && (Leader==d || count>Exports[(int)Leader]))
                {
                    Leader=d;
                    FairPending=true;
                }
                return;
            }
        }

        public bool AtFair(Worker w) => FairDay==Day && !Gathering && !w.TimedOuting &&
            (FairAtFire ? w.Task==Work.Bonfire : w.Task==Work.Square);

        bool ValidDistricts()
        {
            if(Exports?.Length!=6 || Exports[0]!=0 || (uint)Leader>5 || (uint)FairHost>5) return false;
            long total=0;
            foreach(int count in Exports)
            {
                if(count<0 || count>1 && count>Exports[(int)Leader]) return false;
                total+=count;
            }
            if(total>0 && (!OpenMeadow || !FoundedVillage || total>(Day-1L)*DailySales+PostSales)) return false;
            if(Leader==TradeDistrict.None) return !FairPending && FairHost==TradeDistrict.None && FairDay==0 && !FairAtFire;
            if(Exports[(int)Leader]<2) return false;
            if(FairHost==TradeDistrict.None) return FairPending && FairDay==0 && !FairAtFire;
            // A new leader must have beaten at least two exports. The former host can tie again.
            if(FairHost!=Leader && (!FairPending || Exports[(int)Leader]<3)) return false;
            if(FairDay==Day && DayTick<FirstPublicBreak) return false;
            return FairDay>0 && FairDay<=Day && Exports[(int)FairHost]>=2 &&
                (FairAtFire ? BonfireOpen && FairHost is TradeDistrict.Fishing or TradeDistrict.Forestry : SquareOpen);
        }
    }
}
