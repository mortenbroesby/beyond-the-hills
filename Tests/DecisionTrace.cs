using System;

namespace Hills
{
    // Test assembly only. Retain the earliest decisions and continue counting
    // when the buffer fills. No worker or site references escape the step.
    internal sealed class DecisionTrace
    {
        internal readonly (int day,int tick,int x,int z,Good good,int site,Town.FoodOption result,float cost)[] Records;
        internal int Count, Dropped, Changed, During, Queries, Mismatches, Steps;
        internal (int day,int tick,int site,bool sampled,bool live) FirstMismatch;
        // An index can be reused on replacement. Only compare the same site.
        (Site site,bool reserved)[] entry=Array.Empty<(Site,bool)>(), dispatch=Array.Empty<(Site,bool)>();
        int worker;

        internal DecisionTrace(int capacity) =>
            Records=new (int,int,int,int,Good,int,Town.FoodOption,float)[capacity];

        internal bool Saw(int site,Town.FoodOption result)
        {
            for(int i=0;i<Count;i++)
                if(Records[i].site==site && Records[i].result==result) return true;
            return false;
        }

        static bool Receiver(Site site) => site.Kind is Kind.Windmill or Kind.Bakery;

        internal void Begin(Town t)
        {
            Steps++;
            worker=0;
            Snapshot(t,ref entry);
        }

        static void Snapshot(Town t,ref (Site site,bool reserved)[] sample)
        {
            if(sample.Length<t.Sites.Count) sample=new (Site,bool)[t.Sites.Count];
            for(int i=1;i<t.Sites.Count;i++)
                if(Receiver(t.Sites[i])) sample[i]=(t.Sites[i],t.Claims.FoodReceiverBusy(i));
        }

        internal void WorkerStep(Town t,Worker w)
        {
            if(t.Workers[worker++]!=w) throw new Exception("Worker order changed");
        }

        internal void Dispatch(Town t,bool finished)
        {
            if(worker!=t.Workers.Count) throw new Exception("Missing worker step");
            if(!finished) { Snapshot(t,ref dispatch); return; }
            bool changed=false, during=false;
            for(int i=1;i<t.Sites.Count;i++)
            {
                if(!Receiver(t.Sites[i])) continue;
                bool now=t.Claims.FoodReceiverBusy(i);
                changed |= i<entry.Length && entry[i].site==t.Sites[i] && entry[i].reserved!=now;
                during |= i<dispatch.Length && dispatch[i].site==t.Sites[i] && dispatch[i].reserved!=now;
            }
            Array.Clear(entry,0,entry.Length);
            Array.Clear(dispatch,0,dispatch.Length);
            if(changed) Changed++;
            if(during) During++;
        }

        internal void Option(Town t,Site source,Good good,int i,Town.FoodOption option,float cost)
        {
            if(option!=Town.FoodOption.Selected && option!=Town.FoodOption.Ineligible && option!=Town.FoodOption.Stocked)
            {
                Queries++;
                bool live=option==Town.FoodOption.Reserved;
                if(i<entry.Length && entry[i].site==t.Sites[i] && entry[i].reserved!=live)
                {
                    if(Mismatches==0) FirstMismatch=(t.Day,t.DayTick,i,entry[i].reserved,live);
                    Mismatches++;
                }
            }
            if(Count<Records.Length) Records[Count++]=(t.Day,t.DayTick,source.X,source.Z,good,i,option,cost);
            else Dropped++;
        }
    }

    public partial class Town
    {
        [NonSerialized] internal DecisionTrace Observation;
        partial void ObserveEntry() => Observation?.Begin(this);
        partial void ObserveWorker(Worker w) => Observation?.WorkerStep(this,w);
        partial void ObserveDispatch(bool finished) => Observation?.Dispatch(this,finished);
        partial void ObserveFood(Site source,Good good,int site,FoodOption result,float cost)
        {
            Observation?.Option(this,source,good,site,result,cost);
            if(Shadow!=null && good==Good.Flour && result==FoodOption.Priority)
                Shadow.Flour=(site,site,"Keep normal route",0,0);
        }
    }
}
