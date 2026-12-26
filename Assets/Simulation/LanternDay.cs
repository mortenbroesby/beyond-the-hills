namespace Hills
{
    public enum InnWelcome { Undecided, Supper, Wages }
    public enum BeaconJob { None, Agreed, Lit, Paid }

    public partial class Town
    {
        public InnWelcome Welcome;
        public BeaconJob Beacon;
        public int EddaDays, EddaDay, EddaGiftDay;
        public int KitchenTicks, KitchenDay, Shifts, BonusShifts;
        public int StewDay, Bowls, BoughtBowls, CheapBowls;
        public int Purse => Shifts*3+BonusShifts+(Beacon==BeaconJob.Paid ? 5 : 0)-BoughtBowls*2+CheapBowls;
        public int StewPrice => Welcome==InnWelcome.Supper ? 1 : 2;
        public int KitchenPay => Welcome==InnWelcome.Wages ? 4 : 3;
        public int StewLeft => StewDay==Day ? 2-Bowls : 2;
        public bool EddaFriend => EddaDays>=2 || EddaGiftDay>0;
        public bool CanWorkKitchen => AtInn && CanExert && KitchenDay!=Day && KitchenTicks==0 &&
            DayTick<DaySeconds*20-240;

        public bool StartKitchen()
        {
            if(!CanWorkKitchen) return false;
            KitchenTicks=SlowWork ? 240 : 120;
            return true;
        }

        bool StepKitchen()
        {
            if(KitchenTicks==0) return false;
            if(!AtInn) { KitchenTicks=0; return false; }
            if(--KitchenTicks==0)
            {
                Shifts++;
                if(Welcome==InnWelcome.Wages) BonusShifts++;
                KitchenDay=Day;
            }
            return true;
        }

        public bool BuyStew(bool barter)
        {
            if(!AtInn || KitchenTicks!=0 || StewLeft<=0 || (barter ? GrilledFish<=0 : Purse<StewPrice)) return false;
            if(barter) GrilledFish--;
            else
            {
                BoughtBowls++;
                if(StewPrice==1) CheapBowls++;
            }
            if(StewDay!=Day) { Bowls=0; StewDay=Day; }
            Bowls++;
            EatInnMeal();
            return true;
        }

        public bool AskEdda()
        {
            if(!AtTable || KitchenTicks!=0 || EddaDay==Day) return false;
            EddaDay=Day;
            EddaDays++;
            return true;
        }

        public bool OfferEddaFish()
        {
            if(!AtTable || KitchenTicks!=0 || EddaDay!=Day || EddaGiftDay!=0 || GrilledFish<1) return false;
            GrilledFish--;
            EddaGiftDay=Day;
            return true;
        }

        public bool ChooseWelcome(bool wages)
        {
            if(!AtTable || KitchenTicks!=0 || !EddaFriend || Welcome!=InnWelcome.Undecided) return false;
            Welcome=wages ? InnWelcome.Wages : InnWelcome.Supper;
            return true;
        }

        public bool AcceptBeacon()
        {
            if(!AtTable || KitchenTicks!=0 || Beacon!=BeaconJob.None) return false;
            Beacon=BeaconJob.Agreed;
            return true;
        }

        public bool LightBeacon()
        {
            if(!OnFoot || !AtPost || Beacon!=BeaconJob.Agreed) return false;
            Beacon=BeaconJob.Lit;
            return true;
        }

        public bool ClaimBeacon()
        {
            if(!AtInn || KitchenTicks!=0 || Beacon!=BeaconJob.Lit) return false;
            Beacon=BeaconJob.Paid;
            return true;
        }

        public bool ValidLanternDay()
        {
            if((uint)Beacon>(uint)BeaconJob.Paid || (uint)Welcome>(uint)InnWelcome.Wages ||
                (Beacon!=BeaconJob.None && Visits==0) || (Welcome!=InnWelcome.Undecided && !EddaFriend) ||
                EddaDays<0 || EddaDays>Visits || EddaDays>EddaDay || EddaDay>VisitDay ||
                (EddaDays==0)!=(EddaDay==0) || EddaGiftDay<0 || EddaGiftDay>EddaDay) return false;
            if(KitchenTicks<0 || KitchenTicks>240 || KitchenDay<0 || KitchenDay>Day ||
                Shifts<0 || Shifts>KitchenDay || (Shifts==0)!=(KitchenDay==0) ||
                BonusShifts<0 || BonusShifts>Shifts || BonusShifts>0 && Welcome!=InnWelcome.Wages ||
                KitchenTicks>0 && (KitchenDay==Day || !OpenMeadow)) return false;
            return (OpenMeadow || (StewDay==0 && KitchenDay==0 && Visits==0)) &&
                StewDay>=0 && StewDay<=Day && (StewDay==0)==(Bowls==0) && Bowls>=0 && Bowls<=2 &&
                BoughtBowls>=0 && BoughtBowls<=StewDay*2L && CheapBowls>=0 && CheapBowls<=BoughtBowls &&
                (CheapBowls==0 || Welcome==InnWelcome.Supper) && Purse>=0;
        }
    }
}
