using System;

namespace Hills
{
    public enum Kit { None, Axe, Rod, Pack, Coat }

    public partial class Worker
    {
        public bool ForgeLesson;
    }

    public partial class Town
    {
        public int SmithMet;
        public bool SmithFriend;
        public Worker SmithApprentice => Workers.Find(w=>w.ForgeLesson);
        public bool CanTalkToSmith => OpenMeadow && AtSmith && !SmithFriend && SmithMet<Day;

        public bool TalkToSmith()
        {
            if(!CanTalkToSmith) return false;
            if(SmithMet==0) SmithMet=Day;
            else SmithFriend=true;
            return true;
        }

        public Worker ForgePupil
        {
            get
            {
                if(!SmithFriend || !FoundedVillage || !HallReady || !AtHall || !AtSmith || SmithApprentice!=null) return null;
                var crew=DispatchRoster();
                // Offer the newest free local actually waiting at the gate.
                for(int i=Adults-1;i>=0;i--)
                {
                    var w=Workers[i];
                    if(crew.Available(w) && w.Steps==0 && w.X==HomeX && w.Z==HomeZ) return w;
                }
                return null;
            }
        }

        public bool TeachForge(Worker pupil)
        {
            if(pupil==null || pupil!=ForgePupil) return false;
            pupil.ForgeLesson=true;
            return true;
        }

        public int RodTier, PackTier, CoatTier;
        public Kit SmithJob;
        public int SmithDay;
        public PackSlot SubmittedAxe;

        public int SnackLimit => 2+PackTier*2;
        public int CatchMargin => ReelMargin+RodTier+(SilverFly ? 1 : 0);
        public bool AtSmith => GuidingHero && CanArrangePack && !BuildingStop && !SettlersComing &&
            (AtFire || AtPost || HallReady && AtHall || FoundedVillage && Sites.Count>1 && AtCabin(Sites[1]));
        public bool SmithReady => SmithJob!=Kit.None && Day>SmithDay;

        static int AxeFinish(PackSlot axe) => axe.Tool!=Gear.Axe ? -1 : !axe.Iron ? 0 : axe.Fit==Fitting.Brass ? 2 : 1;
        public int KitTier(Kit item) => item switch {
            Kit.Axe => SmithJob==Kit.Axe ? AxeFinish(SubmittedAxe) :
                GuidingHero && Workers[Controlled].Gear==Gear.Axe ?
                AxeFinish(Workers[Controlled].Slots[Workers[Controlled].Equipped]) : -1,
            Kit.Rod => RodTier, Kit.Pack => PackTier, Kit.Coat => CoatTier, _ => -1
        };

        public bool CanCommission(Kit item)
        {
            if(!AtSmith || SmithJob!=Kit.None) return false;
            int price=KitTier(item)+1;
            var w=Workers[Controlled];
            return price is 1 or 2 && w.Count(Good.Log)>=price && w.Count(Good.Stone)>=price;
        }

        public bool Commission(Kit item)
        {
            if(!CanCommission(item)) return false;
            var w=Workers[Controlled];
            int price=KitTier(item)+1;
            w.Spend(Good.Log,price);
            w.Spend(Good.Stone,price);
            if(item==Kit.Axe)
            {
                SubmittedAxe=w.Slots[w.Equipped].Remove(1);
                w.Equipped=-1;
            }
            SmithDay=Day;
            SmithJob=item;
            return true;
        }

        public bool CollectKit()
        {
            if(!AtSmith || !SmithReady) return false;
            switch(SmithJob)
            {
                case Kit.Axe:
                    var w=Workers[Controlled];
                    int slot=Array.FindIndex(w.Slots,s=>s.Empty);
                    if(slot<0) return false;
                    var axe=SubmittedAxe;
                    if(axe.Iron) axe.Fit=Fitting.Brass;
                    axe.Iron=true;
                    w.Slots[slot]=axe;
                    if(w.Equipped<0) w.Equipped=slot;
                    SubmittedAxe=default;
                    break;
                case Kit.Rod: RodTier++; break;
                case Kit.Pack: PackTier++; break;
                case Kit.Coat: CoatTier++; break;
                default: return false;
            }
            SmithDay=0;
            SmithJob=Kit.None;
            return true;
        }

        internal bool ValidSmith()
        {
            if(SmithMet<0 || SmithMet>Day || SmithMet>0 && (!OpenMeadow || Adventurer<0) ||
                SmithFriend && (SmithMet==0 || SmithMet>=Day)) return false;
            bool taught=false;
            foreach(var w in Workers)
            {
                if(!w.ForgeLesson) continue;
                if(taught || w.Adventurer || !SmithFriend || !FoundedVillage || !HallReady) return false;
                taught=true;
            }
            if((uint)RodTier>2 || (uint)PackTier>2 || (uint)CoatTier>2 ||
                !SubmittedAxe.Valid() || !SubmittedAxe.Empty && SmithJob!=Kit.Axe) return false;
            if(Adventurer<0 && RodTier+PackTier+CoatTier!=0) return false;
            if(SmithJob==Kit.None) return SmithDay==0;
            return Adventurer>=0 && SmithDay>=1 && SmithDay<=Day && KitTier(SmithJob) is 0 or 1;
        }
    }
}
