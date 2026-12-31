using System;

namespace Hills
{
    public enum CareAction { None, Meal, Snack, Home, Treatment, Treated }

    public partial class Town
    {
        public int Health=100, Snacks, CareTicks;
        public CareAction Care;
        public const int ShortBreak=5*20;

        public bool SlowWork => OpenMeadow && Health<40;
        public bool CanSnack => OnFoot && KitchenTicks==0 && Snacks>0;
        public bool CanTreat => OnFoot && KitchenTicks==0 && Health<100 && RunaSheltered;
        public bool RunaSheltered
        {
            get
            {
                if(!OpenMeadow) return false;
                var w=Workers[Player];
                bool Near(int x,int z) => (w.X-x)*(w.X-x)+(w.Z-z)*(w.Z-z)<=BuildingReachSquared;
                return Near(InnX,InnZ) || HasStop && Near(StopX,StopZ) || FoundedVillage &&
                    (Near(HallX,HallZ) || Sites.Count>1 && Sites[1].PersonalHome && Near(Sites[1].X,Sites[1].Z));
            }
        }

        public string CareWarning => !OpenMeadow || Cave.Active ? "" :
            Health<40 ? "Weak · Treat at shelter" :
            Health<70 ? "Recover by a fire, at home or at the inn" : "";

        public string CareNotice => Care switch
        {
            CareAction.Meal => "Runa ate a hot meal",
            CareAction.Snack => "Runa ate an oatcake",
            CareAction.Home => "Seeking shelter at home",
            CareAction.Treatment => "Tending wounds",
            CareAction.Treated => "Runa treated her wounds",
            _ => ""
        };

        public bool EatSnack()
        {
            if(!CanSnack) return false;
            Snacks--;
            Care=CareAction.Snack;
            return true;
        }

        void EatInnMeal()
        {
            MealsEaten++;
            Care=CareAction.Meal;
        }

        public bool TreatRuna()
        {
            if(!CanTreat) return false;
            Tick(ShortBreak/20f);
            FinishTreatment();
            return true;
        }

        void FinishTreatment()
        {
            Health=Math.Min(100,Health+25);
            Care=CareAction.Treated;
        }

        void StepRunaCare()
        {
            if(Cave.Active) return;
            var w=Workers[Player];
            bool idle=!GuidingHero && w.Task==Work.Standby;
            if(idle) LookAfterRuna(w);
            else if(CareTicks>0 || Care==CareAction.Home) ResumeControlOfCare(w);
        }

        void LookAfterRuna(Worker w)
        {
            if(CareTicks>0)
            {
                if(--CareTicks==0) FinishTreatment();
                return;
            }
            if(Care==CareAction.Home && w.Steps>0 ||
                !RunaSheltered && (Health<70 || Care==CareAction.Home))
            {
                float x=w.X,z=w.Z;
                Walk(w,HomeX,HomeZ);
                w.DeltaX=w.X-x;
                w.DeltaZ=w.Z-z;
                if(w.DeltaX!=0 || w.DeltaZ!=0)
                {
                    Care=CareAction.Home;
                    return;
                }
            }
            if(Health<70 && RunaSheltered)
            {
                Care=CareAction.Treatment;
                CareTicks=ShortBreak;
            }
            else if(Care==CareAction.Home) Care=CareAction.None;
        }

        void ResumeControlOfCare(Worker w)
        {
            if(Care==CareAction.Home && w.Task==Work.Standby)
            {
                w.Steps=w.Cursor=0;
                w.Path.Clear();
                w.Revision=-1;
            }
            CareTicks=0;
            if(Care is CareAction.Treatment or CareAction.Home) Care=CareAction.None;
        }

        public bool ValidRunaCare()
        {
            if(Health<1 || Health>100 || (uint)Snacks>SnackLimit ||
                (uint)Care>(uint)CareAction.Treated || (uint)CareTicks>ShortBreak) return false;
            if(!OpenMeadow) return Care==CareAction.None && CareTicks==0 && Snacks==0 && Health==100;
            if(Mode==Difficulty.Easy && Health!=100) return false;
            if(Care==CareAction.Meal && MealsEaten==0 || Care==CareAction.Snack && Snacks==SnackLimit) return false;
            if(Care is not (CareAction.Home or CareAction.Treatment)) return CareTicks==0;
            return !GuidingHero && Workers[Player].Task==Work.Standby && (Care==CareAction.Treatment)==(CareTicks>0);
        }
    }
}
