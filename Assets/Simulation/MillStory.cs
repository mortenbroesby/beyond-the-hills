namespace Hills
{
    public enum MillStage { Quiet, Letter, Search, Hub, Repaired, Partner }

    public partial class Town
    {
        public MillStage Mill;
        public bool MillNews, MillGift, MillRounds;
        public const int BatchTicks=8*20;
        // Zero is idle. Stop at one until Runa takes the sack.
        public int GrindingTicks;
        public bool FlourReady => GrindingTicks==1;
        public bool MillRepaired => Mill>=MillStage.Repaired;
        public bool PartRecovered => Mill>=MillStage.Hub;
        bool OnFoot => OpenMeadow && GuidingHero && CanArrangePack && !BuildingStop;
        public bool AtMill => OnFoot && BuildingDistanceSquared(MillX,MillZ)<=BuildingReachSquared;
        public bool AtHub => OnFoot && Parent(Fine(Workers[Controlled].X))-PartX is 0 or -1 &&
            Parent(Fine(Workers[Controlled].Z))==PartZ;

        bool ValidMill()
        {
            if(MillRounds && !CanPlanMillRounds) return false;
            if(Mill==MillStage.Quiet) return !MillNews && !MillGift && GrindingTicks==0;
            return OpenMeadow && SupperShared && Mill>=MillStage.Letter && Mill<=MillStage.Partner &&
                (MillRepaired || (!MillGift && !MillNews)) &&
                (Mill==MillStage.Partner ? FoundedVillage && HallReady && GrindingTicks>=0 &&
                    GrindingTicks<=BatchTicks+1 : GrindingTicks==0);
        }

        public bool TakeMillLetter()
        {
            if(!OnFoot || !AtPost || !SupperShared || Mill!=MillStage.Quiet) return false;
            Mill=MillStage.Letter;
            return true;
        }

        public bool DeliverMillLetter()
        {
            if(!AtMill || Mill!=MillStage.Letter) return false;
            Mill=MillStage.Search;
            return true;
        }

        public bool RecoverHub()
        {
            if(!AtHub || Mill!=MillStage.Search) return false;
            Mill=MillStage.Hub;
            MapRevision++;
            return true;
        }

        public bool RepairMill()
        {
            if(!AtMill || Mill!=MillStage.Hub || Workers[Controlled].Spend(Good.Log,1)!=0) return false;
            Mill=MillStage.Repaired;
            MapRevision++;
            return true;
        }

        public bool TakeMillGift()
        {
            if(!AtMill || !MillRepaired || MillGift || !Workers[Controlled].Add(Good.Flour)) return false;
            MillGift=true;
            return true;
        }

        public bool TellSigne()
        {
            if(!OnFoot || !AtPost || !MillRepaired || MillNews) return false;
            MillNews=true;
            return true;
        }

        public bool AgreeToMill()
        {
            if(!AtMill || !FoundedVillage || !HallReady || Mill!=MillStage.Repaired) return false;
            Mill=MillStage.Partner;
            return true;
        }

        public bool CanPlanMillRounds => Mill==MillStage.Partner && MillGift && FoundedVillage && HallReady;

        public bool SetMillRounds(bool active)
        {
            if(!OnFoot || !CanPlanMillRounds || MillRounds==active) return false;
            MillRounds=active;
            return true;
        }

        public bool CanExchangeMillLoad => MillRounds && CanPlanMillRounds && OnFoot && AtHall &&
            GrindingTicks==0 && Workers[Controlled].Count(Good.Grain)==0 &&
            CanTransfer(Good.Grain,true) && CanTransfer(Good.Flour,false);

        public bool ExchangeMillLoad()
        {
            // Check both directions before the first transfer. Removing flour can
            // only increase pack room and does not change available grain.
            return CanExchangeMillLoad && Transfer(Good.Flour,false) && Transfer(Good.Grain,true);
        }

        public bool StartGrinding()
        {
            if(!AtMill || Mill!=MillStage.Partner || GrindingTicks!=0 ||
                Workers[Controlled].Spend(Good.Grain,1)!=0) return false;
            GrindingTicks=BatchTicks+1;
            return true;
        }

        public bool CollectFlour()
        {
            if(!AtMill || !FlourReady || !Workers[Controlled].Add(Good.Flour)) return false;
            GrindingTicks=0;
            return true;
        }
    }
}
