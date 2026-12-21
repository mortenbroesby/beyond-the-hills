using System;

namespace Hills
{
    // One elapsed tick at a workplace, not hours of labour. A carrier can occupy both ends.
    public enum BreadWork
    {
        Flour, Labour, Delivery, Baking, Collection, Full, Paused, Target, Stocked, Route,
        Pickup, Grain, Seeds, Bread, Milling, Fieldwork, Growing, Resting
    }

    [Serializable]
    public sealed class BreadShift
    {
        public const int Slots=(int)BreadWork.Resting+1;
        public int[] Time=new int[Slots];
        public BreadWork Last;
        public int Made;
        public int Observed
        {
            get { int total=0; foreach(int ticks in Time) total+=ticks; return total; }
        }
        public int Working => Ticks(BreadWork.Fieldwork)+Ticks(BreadWork.Milling)+Ticks(BreadWork.Baking);
        public int Missing => Ticks(BreadWork.Seeds)+Ticks(BreadWork.Grain)+Ticks(BreadWork.Flour)+Ticks(BreadWork.Bread);
        public int Ticks(BreadWork state) => Time[(int)state];

        public bool Valid()
        {
            if(Made<0 || Made>Town.DaySeconds*20 || Time?.Length!=Slots || (uint)Last>=Slots) return false;
            int left=Town.DaySeconds*20;
            foreach(int n in Time)
            {
                if(n<0 || n>left) return false;
                left-=n;
            }
            return left==Town.DaySeconds*20 || Ticks(Last)>0;
        }
    }

    public partial class Site
    {
        public BreadShift Shift=new BreadShift(), PreviousShift=new BreadShift(), EarlierShift=new BreadShift();
        [NonSerialized] internal BreadWork? Observation;
    }

    public partial class Town
    {
        static BreadWork AtWork(Site site,Worker w)
        {
            if(w.Task==Work.Processing) return site.Kind==Kind.Bakery ? BreadWork.Baking : BreadWork.Milling;
            if(w.Task is Work.FetchFood or Work.DeliverFood or Work.CarrySheaf || w.Cargo!=Good.None)
                return BreadWork.Delivery;
            if(w.Task is Work.Sow or Work.Harvest or Work.TendField)
            {
                var (x,z)=w.Field<2 ? (site.GateX,site.GateZ) : site.BedAt(w.Field);
                if(w.X==x && w.Z==z && w.Steps==0) return BreadWork.Fieldwork;
            }
            return BreadWork.Collection;
        }

        // Named appointments can run before general dispatch. Commit only the final observation.
        void RecordBreadShifts()
        {
            foreach(var s in Sites)
            {
                if(!s.Complete || !FoodSite(s)) continue;
                if(!s.Observation.HasValue) throw new InvalidOperationException("Missing food dispatch observation");
                var state=s.Observation.Value;
                s.Shift.Last=state;
                s.Shift.Time[(int)state]++;
                if(s.Kind==Kind.Bakery) Today.Time[(int)state]++;
                s.Observation=null;
            }
        }
    }
}
