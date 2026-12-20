using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Town
    {
        public List<int> Bridges=new();
        public const int BridgeTicks=80;
        public Worker BridgeBuilder => Workers.Find(w=>w.Task==Work.Bridge);
        public bool AcrossRiver(int x,int z) => Bridges.Count==0 && (x-RiverX(z))*RiverX(0)>0;
        public bool Narrow(int z)
        {
            if(z<=-Radius || z>=MaxCoord || !Known(RiverX(z),z)) return false;
            for(int j=z-1;j<=z+1;j++)
                if(HalfWidth(j)!=0 || RiverX(j)!=RiverX(z) || SeaDistance(RiverX(j),j)<3) return false;
            return true;
        }

        // The axle and wheel occupy the row at the mill and the row immediately south.
        public int MillBank(int x,int z)
        {
            int dx=RiverX(z)-x;
            if(Math.Abs(dx)!=Parcel/2+2+HalfWidth(z) || z==CrossingZ || z==CrossingZ+1 ||
               RiverX(z)!=RiverX(z-1) || HalfWidth(z)!=HalfWidth(z-1) ||
               Bridges.Contains(z) || Bridges.Contains(z-1) ||
               BridgeBuilder?.PickupZ==z || BridgeBuilder?.PickupZ==z-1) return 0;
            return Math.Sign(dx);
        }

        public string BridgeIssue(int z)
        {
            if(!HallReady) return "Build the village hall first";
            if(!Narrow(z)) return "Choose a narrow, straight stretch";
            if(Bridges.Exists(row=>Math.Abs(row-z)<2)) return "Too close to a bridge";
            if(Sites.Exists(s=>s.Kind==Kind.Sawmill && (s.Z==z || s.Z==z+1) && MillBank(s.X,s.Z)!=0))
                return "Leave the waterwheel clear";
            if(Workers.Exists(w=>w.Task==Work.Fishing && w.PickupZ==z)) return "A fisher is using this bank";
            if(BridgeBuilder!=null) return "Finish the current bridge first";
            if(!CanSpendPlank(Kind.Hall)) return "Need 1 spare plank";
            if(!Workers.Exists(ReadyBuilder)) return "Waiting for a worker at the hall";
            return null;
        }

        bool ReadyBuilder(Worker w) => !w.Adventurer && Eligible(w) && w.X==0 && w.Z==1;

        public bool BuildBridge(int z)
        {
            if(BridgeIssue(z)!=null) return false;
            var w=Workers.Find(ReadyBuilder);
            if(!Take(Good.Plank,1)) return false;
            w.PickupX=RiverX(z)-Math.Sign(RiverX(0));
            w.PickupZ=z;
            w.Task=Work.Bridge;
            w.Cargo=Good.Plank;
            w.Timer=BridgeTicks;
            w.Status="Carrying a plank to the river";
            w.Revision=-1;
            return true;
        }

        void FitBridge(Worker w,ref ConstructionChanges changes)
        {
            if(!Walk(w,w.PickupX,w.PickupZ)) return;
            w.Status="Building the bridge";
            if(--w.Timer>0) return;
            Bridges.Add(w.PickupZ);
            changes.BridgeCompleted=true;
            MapRevision++;
            w.Cargo=Good.None;
            w.GoHome();
        }

        public bool ValidBridges()
        {
            if(Bridges==null || Bridges.Count>Width) return false;
            var rows=new HashSet<int>();
            bool Add(int z) => Narrow(z) && rows.Add(z) && !rows.Contains(z-1) && !rows.Contains(z+1);
            foreach(int z in Bridges) if(!Add(z)) return false;
            int builders=0;
            foreach(var w in Workers)
                if(w.Task==Work.Bridge && (++builders>1 || !Add(w.PickupZ) ||
                    w.PickupX!=RiverX(w.PickupZ)-Math.Sign(RiverX(0)) || w.Timer<1 || w.Timer>BridgeTicks ||
                    w.SiteIndex!=-1 || w.Cargo!=Good.Plank)) return false;
            return true;
        }
    }
}
