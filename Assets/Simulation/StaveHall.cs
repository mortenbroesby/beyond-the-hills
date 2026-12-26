namespace Hills
{
    public partial class Town
    {
        public int FootingDay, FrameDay, OpeningDay, BellDay;
        public int HallStage => OpeningDay>0 ? 3 : FrameDay>0 ? 2 : FootingDay>0 ? 1 : 0;
        public int HallBonus => OpeningDay==0 ? 0 : BellDay==Day ? 10 : 5;
        public static BuildingCost HallCost(int stage) => stage switch {
            0 => new BuildingCost(6,18),
            1 => new BuildingCost(24,8),
            2 => new BuildingCost(14,6),
            _ => default
        };
        public const int OpeningBiscuits=4;

        int SeasonNumber(int day) => CalendarIndex(day)/SeasonDays;

        public bool ValidHall()
        {
            bool Follows(int day,int previous) => day==0 ||
                (previous>0 && day>previous && day<=Day && SeasonNumber(day)>SeasonNumber(previous));
            return FootingDay>=0 && FootingDay<=Day &&
                (FootingDay==0 || HallReady && RiverCraft!=RegionalCraft.None) &&
                Follows(FrameDay,FootingDay) && Follows(OpeningDay,FrameDay) &&
                (BellDay==0 || OpeningDay>0 && BellDay>=OpeningDay && BellDay<=Day);
        }

        // A stage is never reserved. Apply a hypothetical exchange only when
        // comparing offers, leaving the ordinary budget untouched until pickup.
        public BuildingCost HallBalance(Good export=Good.None)
        {
            var balance=Projects().Left-HallCost(HallStage);
            return export switch {
                Good.Plank=>balance+new BuildingCost(-ExportBatch,1),
                Good.Stone=>balance+new BuildingCost(1,-ExportBatch),
                Good.None=>balance,
                _=>throw new System.ArgumentOutOfRangeException(nameof(export))
            };
        }

        public int? HallTargetSite()
        {
            if(!HallReady || RiverCraft==RegionalCraft.None || HallStage==3) return null;
            var balance=HallBalance();
            int? Limited(Kind kind,Good good)
            {
                int? site=null;
                for(int i=1;i<Sites.Count;i++)
                {
                    var s=Sites[i];
                    if(s.Kind!=kind || !s.Complete) continue;
                    if(s.Ready==good) return null;
                    if(s.Suspended || s.CopperOrder) continue;
                    if(!TargetMet(s)) return null;
                    site??=i;
                }
                if(site==null) return null;
                foreach(var w in Workers)
                    if((w.Task==Work.Back && w.Cargo==good) ||
                        (w.Task is Work.Out or Work.Processing && w.Product==good)) return null;
                return site;
            }
            if(balance.Planks<0 && Limited(Kind.Sawmill,Good.Plank) is int mill) return mill;
            return balance.Stone<0 ? Limited(Kind.Quarry,Good.Stone) : null;
        }

        string HallPrerequisite()
        {
            if(!HallReady) return "Finish the village hall";
            if(RiverCraft==RegionalCraft.None) return "Choose a river craft in Knowledge";
            if(OpeningDay>0) return "Great Stave Hall complete";
            int last=FrameDay>0 ? FrameDay : FootingDay;
            if(last>0 && SeasonNumber(last)==SeasonNumber(Day))
                return $"Next stage in {NextSeason} · {DaysToChange} dawn"+(DaysToChange==1 ? "" : "s");
            if(StoredSuppers<2) return "Store two full suppers first";
            return "";
        }

        public Good HallExchange()
        {
            if(PickupWaiting || HallPrerequisite()!="") return Good.None;
            var balance=HallBalance();
            if(balance.Stone==-1 && balance.Planks>=ExportBatch && PickupIssue(Good.Plank)=="") return Good.Plank;
            if(balance.Planks==-1 && balance.Stone>=ExportBatch && PickupIssue(Good.Stone)=="") return Good.Stone;
            return Good.None;
        }

        public string HallIssue()
        {
            string issue=HallPrerequisite();
            if(issue!="") return issue;
            var balance=HallBalance();
            if(balance.Planks<0) return $"Need {-balance.Planks} more planks";
            if(balance.Stone<0) return $"Need {-balance.Stone} more stone";
            if(HallStage==2 && Available(Good.Biscuit)<OpeningBiscuits) return "Bake biscuits at the bakery";
            return "";
        }

        public bool RaiseHall()
        {
            if(HallIssue()!="") return false;
            void Spend(Good good,int amount)
            {
                Take(good,amount);
                Today.Consume(good,amount);
            }
            var cost=HallCost(HallStage);
            Spend(Good.Plank,cost.Planks);
            Spend(Good.Stone,cost.Stone);
            if(FootingDay==0) FootingDay=Day;
            else if(FrameDay==0) FrameDay=Day;
            else
            {
                Spend(Good.Biscuit,OpeningBiscuits);
                OpeningDay=Day;
            }
            return true;
        }

        public bool RingBell()
        {
            if(OpeningDay==0 || BellDay!=0 || !GuidingHero || !AtDoor(Sites[0])) return false;
            BellDay=Day;
            return true;
        }
    }
}
