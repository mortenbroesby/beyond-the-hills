using System;

namespace Hills
{
    public enum CareAction { None, Meal, Snack, Home, Rest, Treatment, Rested, Treated, NoFood }

    public partial class Town
    {
        public bool ShareSurplusFish;
        public bool ToggleFishShare()
        {
            if(!FoundedVillage || !HallReady || !GuidingHero) return false;
            ShareSurplusFish=!ShareSurplusFish;
            return true;
        }

        public int Energy=100, Hunger, Health=100, Snacks;
        public int AppetiteTicks, EffortTicks, RiskTicks, CareTicks;
        public CareAction Care;
        const int ShortBreak=5*20, WarningTime=10*20;
        [NonSerialized] bool sleeping;

        public bool CanExert => !OpenMeadow || Mode==Difficulty.Easy || Energy>=15;
        public bool SlowWork => OpenMeadow && (Health<40 || Mode==Difficulty.Easy && (Energy<25 || Hunger>=75));
        public bool CanSnack => OnFoot && KitchenTicks==0 && Snacks>0;
        public bool CanRest => OnFoot && KitchenTicks==0 && Energy<100;
        public bool CanTreat => OnFoot && KitchenTicks==0 && Health<100 && RunaSheltered;
        public bool RunaSheltered
        {
            get
            {
                if(!OpenMeadow) return false;
                var w=Workers[Player];
                bool Near(int x,int z) => (w.X-x)*(w.X-x)+(w.Z-z)*(w.Z-z)<=BuildingReachSquared;
                return Near(InnX,InnZ) || HasStop && Near(StopX,StopZ) || FoundedVillage && Near(HallX,HallZ);
            }
        }

        bool Exposed => !sleeping && MoonUp && !RunaSheltered;
        bool NoFood => Hunger>=70 && GrilledFish==0 && Porridge==0 && Snacks==0;
        public string CareWarning => !OpenMeadow || Cave.Active ? "" :
            Health<40 ? "Weak · Treat at shelter" :
            SlowWork ? "Tired or hungry · Slower work" :
            !CanExert ? "Exhausted · Rest before heavy work" :
            Energy<30 ? "Low energy · Rest soon" :
            Hunger>=75 ? "Hungry · Eat before health falls" :
            Mode==Difficulty.Normal && Exposed ? "Cold night · Seek shelter" :
            Health<70 ? "Recover by a fire, at home or at the inn" : "";

        public string CareNotice => Care switch
        {
            CareAction.Meal => "Runa ate a hot meal",
            CareAction.Snack => "Runa ate an oatcake",
            CareAction.Home => NoFood ? "No personal food · Heading home" : "Seeking shelter at home",
            CareAction.Rest => NoFood ? "No personal food · Resting" : "Resting",
            CareAction.Treatment => "Tending wounds",
            CareAction.Rested => "Runa rested",
            CareAction.Treated => "Runa treated her wounds",
            CareAction.NoFood => "No personal food left",
            _ => ""
        };

        public bool EatSnack()
        {
            if(!CanSnack) return false;
            TakeSnack();
            return true;
        }

        void TakeSnack()
        {
            Snacks--;
            Hunger=Math.Max(0,Hunger-25);
            Energy=Math.Min(100,Energy+4);
            Care=CareAction.Snack;
        }

        void EatInnMeal()
        {
            MealsEaten++;
            Hunger=Math.Max(0,Hunger-60);
            Energy=Math.Min(100,Energy+12);
            Care=CareAction.Meal;
        }

        public bool RestRuna()
        {
            if(!CanRest) return false;
            Tick(ShortBreak/20f);
            FinishBreak(false);
            return true;
        }

        public bool TreatRuna()
        {
            if(!CanTreat) return false;
            Tick(ShortBreak/20f);
            FinishBreak(true);
            return true;
        }

        void FinishBreak(bool treatment)
        {
            if(treatment) Health=Math.Min(100,Health+25);
            else Energy=Math.Min(100,Energy+32);
            Care=treatment ? CareAction.Treated : CareAction.Rested;
        }

        // All clock advances, including sleep and waiting at the inn, pass here once.
        void StepRunaCare(bool working)
        {
            if(Cave.Active) return;
            var w=Workers[Player];
            bool idle=!GuidingHero && w.Task==Work.Standby;
            if(idle) LookAfterRuna(w);
            else if(CareTicks>0 || Care==CareAction.Home) ResumeControlOfCare(w);

            bool hard=working || BuildingStop || ChopTicks>0;
            int effort=hard ? 4 : w.DeltaX!=0 || w.DeltaZ!=0 || w.Task==Work.Fishing ? 1 : 0;
            AppetiteTicks+=1+effort;
            if(AppetiteTicks>=60)
            {
                AppetiteTicks-=60;
                Hunger=Math.Min(100,Hunger+1);
            }
            EffortTicks+=effort;
            if(EffortTicks>=24)
            {
                EffortTicks-=24;
                Energy=Math.Max(0,Energy-1);
            }
            if(sleeping && DayTick%4==0) Energy=Math.Min(100,Energy+1);
            if(Mode==Difficulty.Normal && (Hunger>=95 || Energy==0 || Exposed))
            {
                if(++RiskTicks==WarningTime)
                {
                    Health=Math.Max(1,Health-2);
                    RiskTicks=0;
                }
            }
            else RiskTicks=0;
        }

        void LookAfterRuna(Worker w)
        {
            if(CareTicks>0)
            {
                if(--CareTicks==0 && Care is CareAction.Rest or CareAction.Treatment)
                    FinishBreak(Care==CareAction.Treatment);
                return;
            }
            // Food is in Runa's own pack. Debit it once at the first bite so
            // reclaiming control or restoring an unfinished meal cannot repeat it.
            if(w.Steps==0 && Hunger>=70 && !NoFood)
            {
                if(Porridge>0) TakeServing(ref Porridge);
                else if(GrilledFish>0) TakeServing(ref GrilledFish);
                else TakeSnack();
                CareTicks=40;
                return;
            }
            bool supper=NoFood && ShareSurplusFish && HallReady && Fish>Villagers;
            if(supper && w.Steps==0 && w.X==HomeX && w.Z==HomeZ)
            {
                Fish--;
                Today.Fresh.Used++;
                EatInnMeal();
                CareTicks=40;
                return;
            }
            if(supper || Care==CareAction.Home && w.Steps>0 ||
                !RunaSheltered && (Energy<35 || Health<70 || NoFood || Exposed || Care==CareAction.Home))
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
            if(Energy<35 || Health<70 && RunaSheltered)
            {
                Care=Energy<35 ? CareAction.Rest : CareAction.Treatment;
                CareTicks=ShortBreak;
            }
            else if(NoFood) Care=CareAction.NoFood;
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
            if(Care is CareAction.Rest or CareAction.Treatment or CareAction.Home)
                Care=NoFood ? CareAction.NoFood : CareAction.None;
        }

        public bool ValidRunaCare()
        {
            if(ShareSurplusFish && (!FoundedVillage || !HallReady)) return false;
            if((uint)Energy>100 || (uint)Hunger>100 || Health<1 || Health>100 || (uint)Snacks>2 ||
                (uint)AppetiteTicks>=60 || (uint)EffortTicks>=24 || (uint)RiskTicks>=WarningTime ||
                (uint)Care>(uint)CareAction.NoFood || (uint)CareTicks>ShortBreak) return false;
            if(!OpenMeadow) return Care==CareAction.None && CareTicks==0 && Snacks==0 &&
                Energy==100 && Health==100 && Hunger==0 && AppetiteTicks==0 && EffortTicks==0 && RiskTicks==0;
            if(Mode==Difficulty.Easy && (Health!=100 || RiskTicks!=0)) return false;
            if(Care==CareAction.Meal && MealsEaten==0 || Care==CareAction.Snack && Snacks==2) return false;
            if(CareTicks==0 && Care is not (CareAction.Home or CareAction.Rest or CareAction.Treatment)) return true;
            if(GuidingHero || Workers[Player].Task!=Work.Standby) return false;
            return Care switch
            {
                CareAction.Home => CareTicks==0,
                CareAction.Rest or CareAction.Treatment => CareTicks>0,
                CareAction.Meal or CareAction.Snack => CareTicks<=40,
                _ => false
            };
        }
    }
}
