using System;

namespace Hills
{
    public enum Journey { Home, Scouting, Bank, ToBridge, Fight, Crossing, ToMill, Mill, ToLookout, Peak, Returning }

    public partial class Town
    {
        public Journey Journey;
        public float HeroX = 0, HeroZ = 1;
        public bool Scouted, Passage, Lookout, CarryingRecipe, Offering, GoingFar;
        public int Hearts = 3, GuardianStrength = 5, DodgeSide;
        public int BlowTicks, StrikeTicks;
        public float BlowIn => BlowTicks / 20f;

        public bool Scout()
        {
            if (Journey != Journey.Home) return false;
            Journey = Journey.Scouting;
            return true;
        }

        public bool Depart(bool offer)
        {
            if (Journey != Journey.Home || Recipe) return false;
            Offering = !Passage && offer;
            if (!Take(Good.Bread, Offering ? 4 : 2)) { Offering = false; return false; }
            Journey = Journey.ToBridge;
            return true;
        }

        public bool DepartFar()
        {
            if (Journey != Journey.Home || !Recipe || !Take(Good.Biscuit,1)) return false;
            GoingFar = true;
            Journey = Journey.ToBridge;
            return true;
        }

        public bool ReturnHome()
        {
            if (Journey == Journey.Home || Journey == Journey.Returning) return false;
            Journey = Journey.Returning;
            return true;
        }

        public bool Strike()
        {
            if (Journey != Journey.Fight || StrikeTicks > 0) return false;
            StrikeTicks = 32;
            if (--GuardianStrength == 0) { Passage = true; Journey = Journey.Crossing; }
            return true;
        }

        public bool Dodge()
        {
            if (Journey != Journey.Fight || BlowTicks > 18 || DodgeSide != 0) return false;
            DodgeSide = GuardianStrength % 2 == 0 ? 1 : -1;
            return true;
        }

        bool WalkTo(float x, float z)
        {
            float dx=x-HeroX, dz=z-HeroZ;
            float distance = (float)Math.Sqrt(dx*dx+dz*dz);
            const float stride = .085f;
            if (distance <= stride) { HeroX=x; HeroZ=z; return true; }
            HeroX += stride*dx/distance;
            HeroZ += stride*dz/distance;
            return false;
        }

        void AdvanceHero()
        {
            switch (Journey)
            {
                case Journey.Scouting:
                    if (WalkTo(6,0)) { Scouted = true; Journey = Journey.Bank; }
                    break;
                case Journey.ToBridge:
                    if (!WalkTo(6,0)) break;
                    Scouted = true;
                    if (Offering) { Offering=false; Passage=true; }
                    if (Passage) Journey = Journey.Crossing;
                    else { BlowTicks=55; StrikeTicks=0; Journey=Journey.Fight; }
                    break;
                case Journey.Fight:
                    WalkTo(6.6f,DodgeSide*.9f);
                    if (StrikeTicks > 0) StrikeTicks--;
                    if (--BlowTicks <= 0)
                    {
                        if (DodgeSide == 0 && --Hearts == 0) ReturnHome();
                        DodgeSide=0;
                        BlowTicks=55;
                    }
                    break;
                case Journey.Crossing:
                    if (WalkTo(10,0)) Journey = GoingFar ? Journey.ToLookout : Journey.ToMill;
                    break;
                case Journey.ToMill:
                    if (WalkTo(13,-3)) { Journey=Journey.Mill; CarryingRecipe=true; }
                    break;
                case Journey.ToLookout:
                    if (WalkTo(16,5)) { Journey=Journey.Peak; Lookout=true; }
                    break;
                case Journey.Returning:
                    if (HeroX > 10) { WalkTo(10,0); break; }
                    if (HeroX > 6) { WalkTo(6,0); break; }
                    if (!WalkTo(0,1)) break;
                    if (CarryingRecipe) Recipe=true;
                    if (Offering) Stock[(int)Good.Bread]+=2;
                    CarryingRecipe=Offering=GoingFar=false;
                    Hearts=3; GuardianStrength=5; DodgeSide=0;
                    Journey=Journey.Home;
                    break;
            }
        }
    }
}
