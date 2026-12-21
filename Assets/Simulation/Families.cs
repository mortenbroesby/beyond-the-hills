using System;
using System.Collections.Generic;

namespace Hills
{
    // A child's stable face reserves a roster place without entering the job scheduler.
    [Serializable]
    public sealed class Child
    {
        public int Face, Born, Nights, Missed;
        public bool Fed;
        public MealRecord Meals;
    }

    public partial class Town
    {
        public const int GrowingNights=4;
        public List<Child> Children=new List<Child>();
        public bool FamilyTrial;
        public int SecureDawns;
        public string FamilyNews="";
        public int FamilyDay;

        public Site ChildHome(Child child) => Sites.Find(s=>(s.ResidentFaces & (1L<<child.Face))!=0);
        public string ChildName(Child child) => ResidentName(child.Face);

        public void SetFamilyTrial(bool enabled)
        {
            if(enabled && !SquareOpen) return;
            FamilyTrial=enabled;
            if(!enabled) SecureDawns=0;
        }

        Site FamilyHome()
        {
            foreach(var s in Sites)
            {
                if(s.HomeBeds<3 || s.Suspended || s.Occupants>=s.HomeBeds) continue;
                int adults=0;
                foreach(var w in Workers) if((s.ResidentFaces & (1L<<w.Face))!=0) adults++;
                if(adults>=2) return s;
            }
            return null;
        }

        public int FamilyDiners => Villagers+1+(VisitorWaiting ? 1 : 0);
        public string FamilyIssue()
        {
            if(!SquareOpen) return "Build a square at the hall.";
            if(FamilyDiners>Capacity) return "No spare place in the village.";
            if(Beds<FamilyDiners) return VisitorWaiting ? "Keep a bed for "+VisitorName+" too." : "Prepare a spare bed.";
            if(FamilyHome()==null) return "Add bunks to a home with two adults.";
            if(LastSupper<LastDiners) return "Feed everyone at supper.";
            if(FullSuppers(FamilyDiners,false)<2) return $"Store two suppers for {FamilyDiners}.";
            return "";
        }

        // A missed meal gets first claim within the children's share next time.
        int FeedChildren(SupperPlan meal)
        {
            int meals=meal.Served;
            if(Children.Count==0) return meals;
            Children.Sort((a,b)=>a.Missed!=b.Missed ? b.Missed.CompareTo(a.Missed) : a.Face.CompareTo(b.Face));
            foreach(var c in Children)
            {
                c.Meals.Record(meal.Portion(meal.Served-meals,Day,PackedSupper));
                c.Fed=meals>0;
                if(c.Fed) { meals--; c.Missed=0; }
                else c.Missed++;
            }
            return meals;
        }

        void FamilyDawn()
        {
            for(int i=Children.Count-1;i>=0;i--)
            {
                var c=Children[i];
                if(c.Fed && ChildHome(c)!=null) c.Nights++;
                c.Fed=false;
                if(c.Nights<GrowingNights) continue;
                Children.RemoveAt(i);
                JoinVillage(c.Face,c.Meals);
                FamilyNews=ChildName(c)+" grew up and can work";
                FamilyDay=Day;
            }
            if(!FamilyTrial || FamilyIssue()!="") { SecureDawns=0; return; }
            if(++SecureDawns<2) return;
            SecureDawns=0;
            int face=NextNeighbour();
            if(face<0) return;
            var child=new Child{Face=face,Born=Day};
            FamilyHome().ResidentFaces|=1L<<face;
            Children.Add(child);
            FamilyNews=ChildName(child)+" joined a household";
            FamilyDay=Day;
        }

        public int BedGoal;
        static bool ValidGoal(int beds) => beds is 0 or 12 or 16 or 24 or 32;
        public bool SetBedGoal(int beds)
        {
            if(!SquareOpen || !ValidGoal(beds)) return false;
            BedGoal=beds;
            return true;
        }

        public Study GrowthStudy() => BedGoal switch {
            12=>Study.Milling, 16=>Study.Joinery, 24=>Study.Handcarts, 32=>Study.Hospitality,
            _=>throw new InvalidOperationException("Choose a bed goal first")
        };

        public int GoalDiners => Math.Max(Villagers,BedGoal);
        public int GoalSuppers => FullSuppers(GoalDiners,false);
        public int MissingLoaves(int diners) => Math.Max(0,StoredLoavesNeeded(diners)-Available(Good.Bread));
        public bool CanExpand => BedGoal>0 && SquareOpen && BedGoal>Beds+PlannedBeds() &&
            FullSuppers(Math.Min(Beds+2,BedGoal),false)>0;

        bool ValidFamilies(ref long claimed)
        {
            if(!ValidGoal(BedGoal) || (BedGoal!=0 && !SquareOpen)) return false;
            if(Children==null || Adults<1 || Villagers+(VisitorWaiting ? 1 : 0)>Capacity ||
                (!SquareOpen && (FamilyTrial || Children.Count>0)) || SecureDawns<0 || SecureDawns>1 ||
                (!FamilyTrial && SecureDawns!=0) || FamilyDay<0 || FamilyDay>Day) return false;
            foreach(var c in Children)
            {
                if(c==null || !c.Meals.Valid || !InRoster(c.Face) || (claimed & (1L<<c.Face))!=0 ||
                    c.Born<1 || c.Born>Day || c.Nights<0 || c.Nights>=GrowingNights || c.Nights>Day-c.Born ||
                    c.Missed<0 || c.Missed>Day || c.Fed && (DayTick<SupperTick || c.Missed!=0)) return false;
                claimed|=1L<<c.Face;
            }
            return true;
        }
    }
}
