namespace Hills
{
    public enum Letter { Edda, Signe, Nils, Marta, Village }
    public enum InnOffering { None, Porridge, Pebble, Cake }
    public enum Tale { None, Road, Supper, Mill, Home }

    public partial class Town
    {
        public int MailNoticed, EddaNoticedDay;
        public int LettersRead, EddaReadDay, InvitedDay, VisitDay, Visits;
        public int TaleDay, RoundDay, StoneMoves, Games, Wins;
        public Tale LastTale;

        public bool AtInn => OnFoot && BuildingDistanceSquared(InnX,InnZ)<=BuildingReachSquared;
        const int DoorsOpen=15*DaySeconds*20/24;
        public bool InnEvening => DayTick>=DoorsOpen && DayTick<NightTick;
        public bool AtTable => AtInn && InnEvening && VisitDay==Day;

        // Mail follows the journey, including a packed shelter. Reading is separate from the reply.
        public bool HasLetter(Letter from) => OpenMeadow && (from switch
        {
            Letter.Edda => !VillageStart || Day>1 || DayTick>=DoorsOpen || EddaReadDay==Day,
            Letter.Signe => !VillageStart || Day>1 || SupperPromised,
            Letter.Nils => MillRepaired,
            Letter.Marta => !VillageStart && LastSiteNumber>0,
            Letter.Village => NeighboursOpen && (!VillageStart || Day>1 || DayTick>=SupperTick),
            _ => false
        });

        public bool Unread(Letter from) => HasLetter(from) &&
            (from==Letter.Edda ? EddaReadDay!=Day : (LettersRead & (1<<(int)from))==0);
        // Later dismisses a delivery, not its contents. Edda replaces her invitation daily.
        public bool NewLetter(Letter from) => Unread(from) &&
            (from==Letter.Edda ? EddaNoticedDay!=Day : (MailNoticed & (1<<(int)from))==0);

        public void AcknowledgeMail()
        {
            if(NewLetter(Letter.Edda)) EddaNoticedDay=Day;
            for(var from=Letter.Signe;from<=Letter.Village;from++)
                if(NewLetter(from)) MailNoticed|=1<<(int)from;
        }

        public int UnreadLetters
        {
            get
            {
                int count=0;
                for(var from=Letter.Edda;from<=Letter.Village;from++) if(Unread(from)) count++;
                return count;
            }
        }

        public bool ReadLetter(Letter from)
        {
            // Edda can hand over tonight’s invitation in person before delivery.
            bool atDoor=from==Letter.Edda && VillageStart && AtInn && GuidingHero;
            if((!HasLetter(from) && !atDoor) || (!GuidingHero && !FoundedVillage)) return false;
            if(from==Letter.Edda) EddaReadDay=Day;
            else LettersRead|=1<<(int)from;
            return true;
        }

        public bool AcceptEvening()
        {
            if(!GuidingHero || DayTick>=NightTick || InvitedDay==Day || !ReadLetter(Letter.Edda)) return false;
            InvitedDay=Day;
            return true;
        }

        public bool WaitForInn()
        {
            if(!AtInn || InvitedDay!=Day || DayTick>=DoorsOpen) return false;
            while(DayTick<DoorsOpen) Tick(.05f,busy:true);
            return true;
        }

        public bool SleepAtInn()
        {
            if(!AtInn) return false;
            RestUntilMorning();
            return true;
        }

        public bool JoinEvening()
        {
            if(!AtInn || !InnEvening || InvitedDay!=Day || VisitDay==Day) return false;
            VisitDay=Day;
            Visits++;
            return true;
        }

        public bool KnowsTale(Tale tale) => tale switch
        {
            Tale.Road => true,
            Tale.Supper => SupperShared,
            Tale.Mill => MillRepaired,
            Tale.Home => FoundedVillage && HallReady,
            _ => false
        };

        public bool ShareTale(Tale tale)
        {
            if(!AtTable || TaleDay==Day || !KnowsTale(tale)) return false;
            TaleDay=Day;
            LastTale=tale;
            return true;
        }

        // Each pair of bits records Runa's move, oldest first. Replaying a short
        // round also checks the receipt and reconstructs Edda's last move.
        public int OpeningStones => 9+Day%3;
        static bool ReplayStones(int day,int moves,out int left,out int reply)
        {
            left=9+day%3;
            reply=0;
            if(moves<=0 || moves>=1<<12) return false;
            int shift=10;
            while((moves>>shift)==0) shift-=2;
            for(;shift>=0;shift-=2)
            {
                int take=(moves>>shift)&3;
                if(take==0 || take>left) return false;
                left-=take;
                // Edda takes a winning pile, otherwise alternates her opening.
                reply=left<=3 ? left : 1+((day%3+left+take)%3);
                left-=reply;
            }
            return true;
        }

        public int StonesLeft
        {
            get
            {
                if(RoundDay!=Day) return OpeningStones;
                ReplayStones(Day,StoneMoves,out int left,out _);
                return left;
            }
        }

        public int EddaTook
        {
            get
            {
                if(RoundDay!=Day) return 0;
                ReplayStones(Day,StoneMoves,out _,out int reply);
                return reply;
            }
        }

        public bool PlayStones(int count)
        {
            if(!AtTable || count<1 || count>3 || count>StonesLeft) return false;
            int moves=((RoundDay==Day ? StoneMoves : 0)<<2)|count;
            if(!ReplayStones(Day,moves,out int left,out int reply)) return false;
            RoundDay=Day;
            StoneMoves=moves;
            if(left==0)
            {
                Games++;
                if(reply==0) Wins++;
            }
            return true;
        }

        public InnOffering Offering;
        public int StairsGiftDay, LoftKeyDay;
        public bool MusicBoxOpen;

        public bool LeaveOffering(InnOffering gift)
        {
            if(!AtInn || KitchenTicks!=0 || StairsGiftDay!=0 ||
                gift is < InnOffering.Porridge or > InnOffering.Cake) return false;
            Offering=gift;
            StairsGiftDay=Day;
            return true;
        }

        public bool CheckStairs()
        {
            if(!AtInn || KitchenTicks!=0 || StairsGiftDay==0 || Day<=StairsGiftDay || MusicBoxOpen) return false;
            if(LoftKeyDay==0) LoftKeyDay=Day;
            else if(Day>LoftKeyDay) MusicBoxOpen=true;
            else return false;
            return true;
        }

        public int LanternNightDay;
        public bool CourtyardLit=>LanternNightDay==Day && InnEvening;

        public bool FinishLanternNight()
        {
            if(!SoloJourney || !AtTable || CourtyardLit) return false;
            LanternNightDay=Day;
            return true;
        }

        bool ValidInn()
        {
            if(Offering is < InnOffering.None or > InnOffering.Cake ||
                (Offering==InnOffering.None)!=(StairsGiftDay==0) || StairsGiftDay<0 || StairsGiftDay>Day ||
                StairsGiftDay!=0 && !OpenMeadow ||
                LoftKeyDay!=0 && (StairsGiftDay==0 || LoftKeyDay<=StairsGiftDay || LoftKeyDay>Day) ||
                MusicBoxOpen && (LoftKeyDay==0 || LoftKeyDay>=Day)) return false;
            if(LanternNightDay<0 || LanternNightDay>VisitDay || VillageStart && LanternNightDay>0) return false;
            if(((LettersRead|MailNoticed) & ~30)!=0 || EddaNoticedDay<0 || EddaNoticedDay>Day ||
                EddaReadDay<0 || EddaReadDay>Day ||
                InvitedDay<0 || InvitedDay>EddaReadDay || VisitDay<0 || VisitDay>InvitedDay ||
                Visits<0 || Visits>VisitDay || (Visits==0)!=(VisitDay==0) ||
                TaleDay<0 || TaleDay>VisitDay || (TaleDay==0 ? LastTale!=Tale.None : !KnowsTale(LastTale)) ||
                RoundDay<0 || RoundDay>VisitDay || Wins<0 || Wins>Games || Games>Visits ||
                VisitDay==Day && DayTick<DoorsOpen) return false;
            if(!OpenMeadow && (EddaReadDay!=0 || EddaNoticedDay!=0 || LettersRead!=0 || MailNoticed!=0)) return false;
            for(var from=Letter.Signe;from<=Letter.Village;from++)
                if(((LettersRead|MailNoticed) & (1<<(int)from))!=0 && !HasLetter(from)) return false;
            if(RoundDay==0) return StoneMoves==0 && Games==0;
            if(!ReplayStones(RoundDay,StoneMoves,out int left,out int reply)) return false;
            if(left>0) return Games<Visits;
            return reply==0 ? Wins>0 : Games>Wins;
        }
    }
}
