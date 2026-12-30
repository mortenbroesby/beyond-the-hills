using System;

namespace Hills
{
    [Flags]
    public enum Restoration { None=0, Mill=1, Field=2, Crossing=4, All=Mill|Field|Crossing }

    public partial class Town
    {
        public Restoration OldWorks;

        public (Restoration Pick,string Mill,string Field,string Crossing) RestorationAdvice()
        {
            string mill=RestorationIssue(Restoration.Mill);
            string field=RestorationIssue(Restoration.Field);
            string crossing=RestorationIssue(Restoration.Crossing);
            var pick=mill==null ? Restoration.Mill : field==null ? Restoration.Field :
                crossing==null ? Restoration.Crossing : Restoration.None;
            return (pick,mill,field,crossing);
        }

        // The mill needs a working axle. Keep the west timber site free for a woodcutter.
        static (Kind kind,int x,int z) OldSite(Restoration work) =>
            work==Restoration.Mill ? (Kind.Sawmill,4,-10) : (Kind.Farm,0,7);

        public string RestorationIssue(Restoration work)
        {
            if(!FoundedVillage || !HallReady || !SquareOpen ||
                work is not (Restoration.Field or Restoration.Crossing or Restoration.Mill)) return "No old works here";
            if((OldWorks&work)==0) return "Salvage already used";
            if(work==Restoration.Crossing)
            {
                var issue=BridgeSiteIssue(SuggestBridge());
                if(issue!=null) return issue;
                if(!Workers.Exists(ReadyBuilder)) return "Wait for a free builder at the hall";
            }
            else
            {
                var (kind,x,z)=OldSite(work);
                if(Sites.Exists(s=>s.Kind==kind)) return kind+" already built or underway";
                if(!CanPlace(kind,x,z)) return "Clear the old site first";
                if(work==Restoration.Field && FoodPlot(new Site {Kind=kind,X=x,Z=z})==null)
                    return "Clear a patch for grain near the farm";
                if(work==Restoration.Mill)
                {
                    if(MillBank(x,z)==0) return "Clear the riverbank first";
                    if(!Supply.CanSpendPlank(kind,new BuildingCost(kind).Planks-1)) return "Need two planks for the mill";
                }
            }
            if((work==Restoration.Mill ? Available(Good.Stone) : Supply.SpareStone)<1)
                return "Need one stone outside reserves";
            return null;
        }

        public bool RestoreWorks(Restoration work)
        {
            if(RestorationIssue(work)!=null) return false;
            if(work==Restoration.Crossing)
            {
                // A salvaged board travels with the builder. Stone pays for the abutments.
                DispatchBridge(SuggestBridge(),Workers.Find(ReadyBuilder));
            }
            else
            {
                var (kind,x,z)=OldSite(work);
                if(!Place(kind,x,z)) return false;
                var site=Sites[Sites.Count-1];
                if(work==Restoration.Field) ReserveGrain(site);
                var cost=new BuildingCost(kind);
                Take(Good.Plank,cost.Planks-1);
                site.Planks=cost.Planks;
                site.Stones=cost.Stone;
                site.Progress=.15f;
                site.Status="Restoring foundations";
            }
            Take(Good.Stone,1);
            OldWorks&=~work;
            return true;
        }
    }
}
