using System;

namespace Hills
{
    internal sealed class PlanningTrace
    {
        internal readonly int[] Ovens=new int[BatchOptions.Limit];
        internal int Count,Reviews,Orders,Attempts,Residents,Gap,Beds;
        internal (int Day,int Tick,int Beds,int Gap,int Review,int Round) Seventh;
        internal (Kind Current,Kind Proposed,int X,int Z,bool Ready,int Review,int Round,string Reason) Last;
        internal int Divergences;
        internal (int Beds,int Gap) ThirdDawn;
        internal bool Checking;
        internal (int Current,int Proposed,string Reason,int First,int Other) Flour;
        internal void Candidate(int index)
        {
            if(Count<Ovens.Length) Ovens[Count]=index;
            Count++;
        }
    }

    public partial class Town
    {
        [NonSerialized] internal PlanningTrace Shadow;

        partial void BeginComparison()
        {
            if(Shadow!=null) Shadow.Count=0;
        }

        partial void CompareDelivery(Site source,Worker carrier,int target)
        {
            if(Shadow==null || source.Ready!=Good.Flour || target<=0 || carrier==null) return;
            Shadow.Flour=CompareFlour(source,carrier,target);
        }

        (int Current,int Proposed,string Reason,int First,int Other) CompareFlour(Site source,Worker carrier,int target)
        {
            if(HaulPriority>0 || Priority>0 || source.HutFace>=0 || PostIndex>=0)
                return (target,target,"Player order or assigned crew",0,0);
            if(Shadow.Count<2) return (target,target,"No second receiver",0,0);
            if(Shadow.Count>BatchOptions.Limit)
                return (target,target,"Outside candidate budget",0,0);
            if(DayTick>=SupperTick || FullSuppers()>0 || carrier.Task!=Work.Idle ||
                !CanStaffHut(Workers.IndexOf(carrier)))
                return (target,target,"No immediate need or free carrier",0,0);

            var candidates=Shadow.Ovens.AsSpan(0,Shadow.Count);
            var roster=DispatchRoster();
            Worker baker=null;
            foreach(var index in candidates)
            {
                var oven=Sites[index];
                if(oven.HutFace>=0 || oven.StockTarget!=0)
                    return (target,target,"Named baker or target",0,0);
                Worker best=null;
                for(int i=0;i<Workers.Count;i++)
                {
                    var w=Workers[i];
                    if(w==carrier || !roster.Available(w) || !CanStaffHut(i)) continue;
                    if(best==null || WorkerScheduler.Score(oven,w)>WorkerScheduler.Score(oven,best)) best=w;
                }
                if(best==null || baker!=null && baker!=best)
                    return (target,target,"Unknown baker",0,0);
                baker=best;
            }
            var options=CompareOvens(Sites.IndexOf(source),candidates,new BatchCrew(carrier,baker,carrier),SupperTick);
            int current=candidates.IndexOf(target);
            if(current<0 || options.Count==0) return (target,target,"Missing current route",0,0);
            int winner=current;
            for(int i=0;i<options.Count;i++)
            {
                var option=options[i];
                if(option.Status!=BatchStatus.Conditional) return (target,target,"Uncertain completion",0,0);
                if(option.Units>0 && option.First<options[winner].First) winner=i;
            }
            return (target,candidates[winner],winner!=current ? "Shorter Hall return" :
                options[current].Units==0 ? "All late" : "Current earliest",options[current].First,options[winner].First);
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
