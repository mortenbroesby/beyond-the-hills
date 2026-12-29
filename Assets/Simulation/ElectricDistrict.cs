using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Site
    {
        public bool DistrictKit;
    }

    public partial class Town
    {
        public bool District, Blackout, RiverOff, CatchServed;
        public int ChillTicks;
        public const int ChillLimit=2*PowerHour, RiverOutput=20;
        [NonSerialized] HashSet<int> lit;
        [NonSerialized] HashSet<Site> assisted;
        public bool HydroRunning { get; private set; }
        public bool ColdRunning { get; private set; }
        public Site HydroSite => Sites.Find(s=>s.DistrictKit && s.Kind==Kind.Sawmill);
        public Site GrainDrive => Sites.Find(s=>s.DistrictKit && s.Kind==Kind.Windmill);
        public Site OvenDrive => Sites.Find(s=>s.DistrictKit && s.Kind==Kind.Bakery);
        public Site ColdStore => Sites.Find(s=>s.DistrictKit && s.Kind==Kind.Warehouse);
        public bool LampLit(int x,int z) => lit!=null && lit.Contains(Cell(x,z));
        public bool DriveRunning(Site s) => assisted!=null && assisted.Contains(s);

        internal void StartDistrict(Site hydro,Site mill,Site bakery,Site cold)
        {
            District=true;
            hydro.DistrictKit=mill.DistrictKit=bakery.DistrictKit=cold.DistrictKit=true;
            ChillTicks=ChillLimit;
        }

        public int LightsOn => lit?.Count ?? 0;
        public void SetBlackout(bool cut)
        {
            if(!District) return;
            Blackout=cut;
            ReadPowerState();
        }

        bool ValidDistrict()
        {
            if(!District) return !RiverOff && !Blackout && !CatchServed && ChillTicks==0 &&
                !Sites.Exists(s=>s.DistrictKit);
            if(ChillTicks<0 || ChillTicks>ChillLimit || CatchServed && ChillTicks!=0) return false;
            var kinds=new HashSet<Kind>();
            foreach(var s in Sites)
                if(s.DistrictKit && (!s.Complete || !kinds.Add(s.Kind) ||
                    s.Kind is not (Kind.Sawmill or Kind.Windmill or Kind.Bakery or Kind.Warehouse))) return false;
            return true;
        }

        public void SetRiver(bool enabled)
        {
            if(!District) return;
            RiverOff=!enabled;
            ReadPowerState();
        }

        public bool ReleaseCatch()
        {
            if(!District || ColdStore==null || ChillTicks<=0 || Fish>int.MaxValue-4) return false;
            Fish+=4;
            Today.Fresh.Made+=4;
            CatchServed=true;
            ChillTicks=0;
            ReadPowerState();
            return true;
        }

        void RiverSupply(PoleGrid grid)
        {
            lit??=new();
            assisted??=new();
            lit.Clear();
            assisted.Clear();
            ColdRunning=HydroRunning=false;
            var wheel=HydroSite;
            if(Blackout || RiverOff || wheel==null || !wheel.Complete || !wheel.Suspended) return;
            int group=grid.GroupAt(wheel.X,wheel.Z);
            if(group<0) return;
            HydroRunning=true;
            balance.TryGetValue(group,out var local);
            local.Renewable+=RiverOutput;
            local.Potential+=RiverOutput;
            local.Surplus+=RiverOutput;
            balance[group]=local;
        }

        bool SupplyDistrict(PoleGrid grid,int x,int z,int amount)
        {
            int group=grid.GroupAt(x,z);
            if(group<0) return false;
            balance.TryGetValue(group,out var local);
            bool supplied=RequestPower(group,ref local,amount:amount);
            balance[group]=local;
            return supplied;
        }

        void DistrictDemand(PoleGrid grid,bool advance)
        {
            var cold=ColdStore;
            if(ChillTicks>0)
            {
                ColdRunning=cold!=null && cold.Complete && !cold.Suspended && SupplyDistrict(grid,cold.X,cold.Z,6);
                if(advance) ChillTicks=ColdRunning ? Math.Min(ChillLimit,ChillTicks+1) : ChillTicks-1;
            }
            foreach(var w in Workers)
            {
                if(w.Task!=Work.Processing || (uint)w.SiteIndex>=Sites.Count) continue;
                var s=Sites[w.SiteIndex];
                if(!s.DistrictKit || s.Suspended || !s.Complete || assisted.Contains(s)) continue;
                if((s.Kind==Kind.Windmill && w.Product==Good.Flour || s.Kind==Kind.Bakery && w.Product==Good.Bread)
                    && SupplyDistrict(grid,s.X,s.Z,10)) assisted.Add(s);
            }
            if(!MoonUp) return;
            foreach(var s in Sites)
                if(s.Kind==Kind.FamilyCottage && s.Complete && SupplyDistrict(grid,s.X,s.Z,2))
                    lit.Add(Cell(s.X,s.Z));
            foreach(var p in grid.Poles)
                if(SupplyDistrict(grid,p.X,p.Z,1)) lit.Add(Cell(p.X,p.Z));
        }
    }
}
