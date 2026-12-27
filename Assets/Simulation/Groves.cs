using System;
using System.Collections.Generic;

namespace Hills
{
    public enum WoodLoad { None, Apples, Acorns, Resin }
    public enum WoodOrder { Fir, Birch, Pine, Oak, Apple, Release, Cut, Protect, Unprotect }

    public static class Timber
    {
        public static int GrowthTicks(this WoodOrder species) => species switch
        {
            WoodOrder.Birch=>450, WoodOrder.Fir=>900, WoodOrder.Pine=>1600, WoodOrder.Oak=>2700, WoodOrder.Apple=>1200,
            _=>throw new ArgumentOutOfRangeException(nameof(species))
        };
        public static int Yield(this WoodOrder species) => species switch
        {
            WoodOrder.Birch=>1, WoodOrder.Fir=>2, WoodOrder.Pine=>4, WoodOrder.Oak=>8, WoodOrder.Apple=>1,
            _=>throw new ArgumentOutOfRangeException(nameof(species))
        };
    }

    [Serializable]
    public struct Woodland
    {
        public int X,Z;
        public WoodOrder Order;
        public Woodland(int x,int z,WoodOrder order) { X=x; Z=z; Order=order; }
    }

    public partial class Site
    {
        public List<Woodland> Grove=new List<Woodland>();
        public bool GroveSet => Grove.Count>0;
    }

    public partial class Town
    {
        public List<Woodland> TimberMarks=new List<Woodland>();
        public bool LimitCutting;

        static int AtWood(List<Woodland> cells,int x,int z)
        {
            for(int i=0;i<cells.Count;i++) if(cells[i].X==x && cells[i].Z==z) return i;
            return -1;
        }

        static bool InGrove(Site s,int x,int z) => AtWood(s.Grove,x,z)>=0;
        public bool ProtectedTree(int x,int z)
        {
            int i=AtWood(TimberMarks,x,z);
            return i>=0 && TimberMarks[i].Order==WoodOrder.Protect;
        }

        bool CanCut(int x,int z,Plot tree=null)
        {
            int i=AtWood(TimberMarks,x,z);
            return i>=0 ? TimberMarks[i].Order==WoodOrder.Cut : !LimitCutting && tree?.Species!=WoodOrder.Apple;
        }

        public int GroveCount(Site lodge)
        {
            int count=0;
            foreach(var tree in Trees)
                if(InGrove(lodge,Parent(tree.GX),Parent(tree.GZ))) count++;
            return count;
        }

        bool ActiveWoodSite(int index,Kind kind) => index>0 && index<Sites.Count &&
            Sites[index].Kind==kind && Sites[index].Complete && !Sites[index].Suspended;

        public bool OpenCutting(int index)
        {
            if(!ActiveWoodSite(index,Kind.Woodcutter) || !LimitCutting) return false;
            LimitCutting=false;
            TimberMarks.RemoveAll(c=>c.Order==WoodOrder.Cut);
            return true;
        }

        public string WoodIssue(int index,WoodOrder order,int x,int z)
        {
            if((uint)order>(uint)WoodOrder.Unprotect) return "Choose an order";
            bool planting=order<=WoodOrder.Release;
            if(!ActiveWoodSite(index,planting ? Kind.Forester : Kind.Woodcutter)) return "Choose an active workplace";
            var site=Sites[index];
            if(!Known(x,z)) return "Choose explored land";
            if(order==WoodOrder.Release) return InGrove(site,x,z) ? null : "Choose this lodge’s land";
            if(order==WoodOrder.Unprotect) return ProtectedTree(x,z) ? null : "Choose protected land";
            if(!Inside(x,z) || AcrossRiver(x,z)) return "Choose reachable land";
            if(PendingClear(x,z)) return "Already being cleared";
            if(planting && (!Learned(Study.Nursery) || !WithinFarm(site,x,z))) return "Outside the lodge range";
            if(order==WoodOrder.Cut && ProtectedTree(x,z)) return "Remove protection first";
            if(planting)
                foreach(var other in Sites)
                    if(other!=site && InGrove(other,x,z)) return "Another lodge plants here";
            if(!GardenGround(x,z) || BoulderAt(x,z) || CrowdsSquare(StepArea(x,z)) || HasBush(x,z) || FindAt(x,z)!=null ||
                (TreeAt(x,z)==null && PlotIn(StepArea(x,z),site,ignoreGroves:!planting))) return "Choose clear ground or trees";
            return TravelTime(site.GateX,site.GateZ,x,z)<0 ? "No route from the door" : null;
        }

        public bool MarkWood(int index,WoodOrder order,IList<(int X,int Z)> cells)
        {
            if(cells==null || cells.Count==0) return false;
            foreach(var p in cells) if(WoodIssue(index,order,p.X,p.Z)!=null) return false;
            var site=Sites[index];
            bool planting=site.Kind==Kind.Forester;
            if(planting)
            {
                site.MayorField=false;
                forestryRevision++;
            }
            if(order==WoodOrder.Cut) LimitCutting=true;
            var marks=planting ? site.Grove : TimberMarks;
            foreach(var p in cells)
            {
                int i=AtWood(marks,p.X,p.Z);
                if(i>=0) marks.RemoveAt(i);
                if(order is not (WoodOrder.Release or WoodOrder.Unprotect))
                    marks.Add(new Woodland(p.X,p.Z,order));
            }
            return true;
        }

        public bool ValidGroves()
        {
            if(TimberMarks==null || Resin<0 || Resin>ResinLimit) return false;
            int booked=Resin;
            foreach(var w in Workers)
            {
                if(w.WoodBasket==WoodLoad.None) continue;
                if((uint)w.WoodBasket>(uint)WoodLoad.Resin || w.Task!=Work.Back || w.Cargo!=Good.None ||
                    w.Basket || w.Catch || w.Produce!=Crop.None || w.Metal!=MetalLoad.None) return false;
                if(w.WoodBasket==WoodLoad.Resin && ++booked>ResinLimit) return false;
            }
            var seen=new HashSet<(int,int)>();
            foreach(var p in TimberMarks)
                if((!LimitCutting && p.Order==WoodOrder.Cut) || p.Order is not (WoodOrder.Cut or WoodOrder.Protect) || !Known(p.X,p.Z) || !seen.Add((p.X,p.Z))) return false;
            seen.Clear();
            foreach(var s in Sites)
            {
                if(s.Grove==null || (s.GroveSet && (s.Kind!=Kind.Forester || !s.Complete || !Learned(Study.Nursery)))) return false;
                foreach(var p in s.Grove)
                    if(!Known(p.X,p.Z) || !WithinFarm(s,p.X,p.Z) || !seen.Add((p.X,p.Z)) ||
                        (uint)p.Order>=(uint)WoodOrder.Release) return false;
            }
            foreach(var tree in Trees)
                if(tree==null || tree.PickedDay<0 || tree.PickedDay>Day || (uint)tree.Species>=(uint)WoodOrder.Release ||
                    (!tree.Cultivated && !tree.Wild) || (tree.Cultivated && !Learned(Study.Nursery))) return false;
            return true;
        }

        bool CanReplant(Site s,int x,int z) => s.Kind==Kind.Forester && !s.Suspended && s.Complete &&
            InGrove(s,x,z) && FirSeeds>0 && !AcrossRiver(x,z) && GardenGround(x,z) && !PlotIn(StepArea(x,z),s);

        public (int Hall,int Rack,int Used,int Ready,int Growing,int Next) TimberOutlook()
        {
            int rack=0,ready=0,growing=0,next=0;
            foreach(var s in Sites) if(s.Kind==Kind.Woodcutter) rack+=s.Logs;
            foreach(var t in Trees)
            {
                int x=Parent(t.GX),z=Parent(t.GZ);
                if(!CanCut(x,z,t) || PendingClear(x,z) || AcrossRiver(x,z) || !Known(x,z)) continue;
                if(t.Ripe) ready+=t.Logs;
                else
                {
                    growing+=t.Logs;
                    int seconds=SimulationClock.NormalSeconds(t.Species.GrowthTicks()-t.Age);
                    if(next==0 || seconds<next) next=seconds;
                }
            }
            return (Available(Good.Log),rack,Today.Goods[(int)Good.Log].Used,ready,growing,next);
        }

        void PlanGrove()
        {
            int index=Sites.FindIndex(s=>s.Kind==Kind.Forester && s.Complete && !s.Suspended && s.MayorField);
            if(index<0) return;
            var lodge=Sites[index];
            var supply=TimberOutlook();
            int demand=Math.Max(supply.Used,Yesterday?.Goods[(int)Good.Log].Used ?? 0);
            int reserve=HeatTarget+Math.Max(2,Math.Min(8,demand/2));
            bool scarce=supply.Hall+supply.Rack<reserve && supply.Ready<2;
            int capacity=FirSeeds+Trees.Count;
            int target=!FoundedVillage ? 9 : !lodge.GroveSet ? 4 :
                Math.Min(9,Math.Min(capacity,Math.Max(4,Math.Max(Adults,demand))));
            int active=0;
            for(int i=0;i<lodge.Grove.Count;i++)
            {
                var cell=lodge.Grove[i];
                if(!CanCut(cell.X,cell.Z)) continue;
                active++;
                if(!FoundedVillage || TreeAt(cell.X,cell.Z)!=null) continue;
                cell.Order=scarce ? WoodOrder.Birch : active%5==0 ? WoodOrder.Oak :
                    active%3==0 ? WoodOrder.Pine : WoodOrder.Fir;
                lodge.Grove[i]=cell;
            }
            if(active>=target || lodge.Grove.Count>=9) return;
            int needed=Math.Min(9-lodge.Grove.Count,target-active);
            // Keep the first nine plots together, leaving other frontages free for building.
            int best=0,bx=0,bz=0;
            var order=Trees.Count==0 || (FoundedVillage && scarce) ? WoodOrder.Birch : WoodOrder.Fir;
            bool Free(int x,int z) => Known(x,z) && GardenGround(x,z) && !CrowdsSquare(StepArea(x,z)) &&
                !BoulderAt(x,z) && !HasBush(x,z) && !PlotIn(StepArea(x,z)) && CanCut(x,z) && !AcrossRiver(x,z);
            for(int x=lodge.X-7;x<=lodge.X+7;x++)
            for(int z=lodge.Z-7;z<=lodge.Z+7;z++)
            {
                if(Math.Max(Math.Abs(lodge.X-x),Math.Abs(lodge.Z-z))<3 || FieldIn(Yard(x,z))) continue;
                int score=-Math.Abs(lodge.X-x)-Math.Abs(lodge.Z-z);
                for(int i=x-1;i<=x+1;i++)
                for(int j=z-1;j<=z+1;j++)
                    if(Free(i,j)) score+=20;
                if(score>best) { best=score; bx=x; bz=z; }
            }
            if(best==0) return;
            var plan=new List<(int,int)>();
            for(int x=bx-1;x<=bx+1;x++)
            for(int z=bz-1;z<=bz+1;z++)
                if(plan.Count<needed && Free(x,z) && WoodIssue(index,order,x,z)==null) plan.Add((x,z));
            if(MarkWood(index,order,plan)) lodge.MayorField=true;
        }

        public int Resin;
        const int ResinLimit=6;

        WoodLoad StandingCrop(Site lodge,int x,int z)
        {
            var tree=TreeAt(x,z);
            if(tree==null || !tree.Ripe || tree.PickedDay==Day || !InGrove(lodge,x,z) ||
                lodge.Suspended || PendingClear(x,z) || AcrossRiver(x,z) || CanCut(x,z,tree)) return WoodLoad.None;
            if(tree.Species==WoodOrder.Apple && CurrentSeason!=Season.Winter) return WoodLoad.Apples;
            if(!ProtectedTree(x,z)) return WoodLoad.None;
            if(tree.Species==WoodOrder.Oak && CurrentSeason!=Season.Winter) return WoodLoad.Acorns;
            if(tree.Species==WoodOrder.Pine)
            {
                int booked=Resin;
                foreach(var w in Workers) if(w.WoodBasket==WoodLoad.Resin) booked++;
                if(booked<ResinLimit) return WoodLoad.Resin;
            }
            return WoodLoad.None;
        }

        void StaffGrove(Site s,int index,Worker free)
        {
            if(!s.GroveSet) { s.Status="Paint a grove"; return; }
            foreach(var p in s.Grove)
            {
                if(Claimed(p.X,p.Z)) continue;
                var crop=StandingCrop(s,p.X,p.Z);
                if(crop==WoodLoad.None && !CanReplant(s,p.X,p.Z)) continue;
                if(free==null) { s.Status="Waiting for a forester"; return; }
                free.SiteIndex=index;
                free.Task=Work.Replant;
                free.PickupX=p.X;
                free.PickupZ=p.Z;
                free.Revision=-1;
                free.Timer=VillageWork(free,40);
                free.Status=s.Status=crop switch
                {
                    WoodLoad.Apples=>"Picking apples", WoodLoad.Resin=>"Tapping pine resin",
                    WoodLoad.Acorns=>"Gathering acorns", _=>"Planting "+p.Order.ToString().ToLowerInvariant()
                };
                return;
            }
            s.Status=FirSeeds==0 && GroveCount(s)<s.Grove.Count ? "Needs tree seeds" : "Grove planted";
        }
    }
}
