using System;

namespace Hills
{
    internal sealed class PlanningTrace
    {
        internal int Reviews,Orders,Attempts,Residents,Gap,Beds;
        internal (int Day,int Tick,int Beds,int Gap,int Review,int Round) Seventh;
        internal (Kind Current,Kind Proposed,int X,int Z,bool Ready,int Review,int Round,string Reason) Last;
        internal int Divergences;
        internal (int Beds,int Gap) ThirdDawn;
        internal bool Checking;
        internal (int Current,int Proposed,string Reason,int First,int Other) Flour;
    }

    public partial class Town
    {
        [NonSerialized] internal PlanningTrace Shadow;

        partial void ObserveReceipt(int nearest,int selected,int first,int other)
        {
            if(Shadow!=null) Shadow.Flour=(nearest,selected,first==0 ? "Keep normal route" : nearest==selected ? "All late" : "Shorter Hall return",first,other);
        }

        partial void ObserveSquare()
        {
            if(Shadow!=null && Day==3) Shadow.ThirdDawn=(Beds,MissingLoaves(Villagers+1));
        }

        partial void ObserveCommunity()
        {
            if(Shadow==null) return;
            Shadow.Reviews++;
            Shadow.Checking=false;
        }

        partial void ObserveWelcome()
        {
            if(Shadow==null) return;
            Shadow.Attempts++;
            Shadow.Checking=true;
            Shadow.Residents=Villagers;
            Shadow.Beds=Beds;
            Shadow.Gap=VisitorLoafGap;
        }

        partial void ObserveOrder(Kind project,int site,int x,int z,bool ready)
        {
            if(Shadow==null) return;
            Shadow.Orders++;
            if(Shadow.Checking && Shadow.Residents==6 && Villagers==7 && Shadow.Seventh.Day==0)
                Shadow.Seventh=(Day,DayTick,Shadow.Beds,Shadow.Gap,PlanningReview,PlanningRound);
            var (proposal,reason)=CompareGoals(project,site,ready);
            Shadow.Last=(project,proposal,x,z,ready,PlanningReview,PlanningRound,reason);
            if(proposal!=project) Shadow.Divergences++;
        }

        // A goal selects a prerequisite to price, never a building site or an order.
        (Kind,string) CompareGoals(Kind current,int site,bool ready)
        {
            if(!FoundedVillage || !SquareOpen || !Planning || !HallReady) return (current,"No delegation");
            if(site>=0 || Sites.Exists(s=>!s.Complete || s.Suspended)) return (current,"Existing project");
            int facts=0,delayed=0;
            foreach(var s in Sites)
                if(s.Kind>=Kind.Woodcutter && s.Kind<Kind.Cottage) facts|=1<<(int)s.Kind;
            for(var k=Kind.Woodcutter;k<=Kind.Cottage;k++)
                if(RebuildAfter[(int)k]>VillageTime) delayed|=1<<(int)k;

            int suppliers=(1<<(int)Kind.Woodcutter)|(1<<(int)Kind.Sawmill);
            int food=(facts & (1<<(int)Kind.Bakery))==0 ? FullSuppers() switch {0=>3,1=>2,_=>0} : 0;
            int shelter=Beds<Villagers ? 3 : Beds==Villagers && CanExpand ? 1 : 0;
            int timber=(facts & suppliers)!=suppliers ? 3 :
                Sites.Exists(s=>s.Kind==Kind.Forester) ? 0 : 1;
            int highest=Math.Max(food,Math.Max(shelter,timber));
            if(highest==0 || (food==highest ? 1 : 0)+(shelter==highest ? 1 : 0)+(timber==highest ? 1 : 0)>1)
                return (current,"Keep tie");
            if(!ready) return (current,"Current blocked");
            bool renewal=timber==highest && (facts & suppliers)==suppliers;
            Kind first;
            if(renewal)
            {
                if(ManualLearning) return (current,"Manual learning");
                first=Learned(Study.Nursery) ? Kind.Forester : Kind.School;
                if(Sites.Exists(s=>s.Kind==first) || RebuildAfter[(int)first]>VillageTime) return (current,"Renewal pending");
            }
            else
            {
                int goal=food==highest ? 1<<(int)Kind.Bakery : shelter==highest ? 1<<(int)Kind.Cottage : suppliers;
                first=new ProjectSearch(LayoutSeed,PlanningRound,SparePlanks>0,Available(Good.Stone),Supply.SpareStone)
                    .FirstOrder(facts,goal,delayed);
            }
            if(first==Kind.Hall || !Unlocked(first) ||
                !new ConstructionPlanner(LayoutSeed,PlanningRound,Supply).Propose(first,"").Ready)
                return (current,"Missing prerequisite or protected stock");
            return (first,food==highest ? "Food" : shelter==highest ? "Shelter" : "Renewable timber");
        }

        internal void ReviewNow()
        {
            PlanningTicks=PlanningInterval-1;
            var changes=new TickChanges();
            PlanConstruction(ref changes);
        }

        internal bool TryTrialSite(Kind kind,bool finished)
        {
            var yard=new ConstructionPlanner(LayoutSeed,PlanningRound,Supply)
                .FindYard(kind,Definition.Spacing+1,Sites,ClearForSteward,null,NeighbourhoodCost);
            if(!yard.HasValue) return false;
            var (x,z)=yard.Value;
            if(!Place(kind,x,z,StewardFacing(kind,x,z))) return false;
            if(finished) { Sites[^1].Complete=true; Sites[^1].Furnish(); }
            return true;
        }
    }
}
