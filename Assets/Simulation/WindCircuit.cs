using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Site
    {
        public bool Motor;
    }

    public partial class Worker
    {
        // Extra halves of an ordinary work tick while powered. Preserve the half on interruption.
        public int SawBoost,SawRemainder;
    }

    public partial class Town
    {
        public List<Pole> Turbines=new();
        public bool HasTurbine(int x,int z)
        {
            foreach(var p in Turbines) if(p.X==x && p.Z==z) return true;
            return false;
        }

        bool RotorClear(int x,int z)
        {
            foreach(var t in Turbines)
                if(t.Z==z && t.X!=x && Math.Abs(t.X-x)<3) return false;
            return true;
        }

        public bool TurbineGround(int x,int z) => PoleGround(x,z) && RotorClear(x,z);
        public string TurbineIssue(int x,int z,bool remove)
        {
            if(!HallReady) return "Build the village hall first";
            if(remove)
            {
                if(!HasTurbine(x,z)) return "Select a turbine";
                if(SpaceFor(Good.Plank)<3 || Wire>int.MaxValue-2 || Gears==int.MaxValue)
                    return "Make room in public stores";
                return null;
            }
            if(!PoleGround(x,z)) return "Choose clear explored land";
            if(!RotorClear(x,z)) return "Leave 3 tiles between turbine centres";
            if(SparePlanks<3) return "Need 3 spare planks";
            if(Gears<1) return "Carve 1 gear at the hall";
            if(Wire<2) return "Draw wire at the hall";
            return null;
        }

        public bool ChangeTurbine(int x,int z,bool remove)
        {
            if(TurbineIssue(x,z,remove)!=null) return false;
            if(remove)
            {
                Turbines.Remove(new Pole(x,z));
                Supply.Deposit(Good.Plank,3);
                Gears++;
                Wire+=2;
            }
            else
            {
                Supply.Withdraw(Good.Plank,3);
                Gears--;
                Wire-=2;
                Turbines.Add(new Pole(x,z));
            }
            MapRevision++;
            return true;
        }

        Worker SawOperator(int index)
        {
            foreach(var w in Workers)
                if(w.SiteIndex==index && w.Task==Work.Processing && w.Product==Good.Plank && w.Timer>0)
                    return w;
            return null;
        }

        public string MotorIssue(Site s,bool remove)
        {
            if(!HallReady || s==null || s.Kind!=Kind.Sawmill || !s.Complete || !Sites.Contains(s)) return "Select a finished sawmill";
            if(s.Motor!=remove) return remove ? "No motor fitted" : "Motor already fitted";
            if(remove)
            {
                if(SawOperator(Sites.IndexOf(s))!=null) return "Finish the cut before removal";
                if(Wire==int.MaxValue || Gears==int.MaxValue) return "Make room in public stores";
                return null;
            }
            if(Gears<1) return "Carve 1 gear at the hall";
            if(Wire<1) return "Draw wire at the hall";
            return null;
        }

        public bool ChangeMotor(Site s,bool remove)
        {
            if(MotorIssue(s,remove)!=null) return false;
            s.Motor=!remove;
            Gears+=remove ? 1 : -1;
            Wire+=remove ? 1 : -1;
            MapRevision++;
            return true;
        }

        // Two-hour weather windows, shifting one window per day. The clock is the only wind state.
        public int WindPower => ((Day-1L+Hour/2)%6) switch { 0 or 2=>10, 1 or 3=>0, _=>20 };

        [NonSerialized] HashSet<Worker> driven;
        [NonSerialized] Dictionary<int,(int Generation,int Demand,int Used)> balance;

        // Take a single snapshot before stepping workers so a finishing saw cannot release
        // the same generator's output to a second cut in the same tick.
        void AllocatePower()
        {
            driven??=new();
            balance??=new();
            driven.Clear();
            balance.Clear();
            if(Poles.Count==0) return;
            var network=PowerGrid();
            foreach(var turbine in Turbines)
            {
                int group=network.GroupAt(turbine.X,turbine.Z);
                if(group<0) continue;
                balance.TryGetValue(group,out var local);
                local.Generation+=WindPower;
                balance[group]=local;
            }
            for(int i=1;i<Sites.Count;i++)
            {
                var s=Sites[i];
                if(!s.Motor || s.Suspended || s.Logs<ProductionCatalog.Batch(Good.Plank).Amount) continue;
                var w=SawOperator(i);
                if(w==null || w.SawBoost==0) continue;
                int group=network.GroupAt(s.X,s.Z);
                if(group<0) continue;
                balance.TryGetValue(group,out var local);
                local.Demand+=10;
                if(local.Generation-local.Used>=10)
                {
                    driven.Add(w);
                    local.Used+=10;
                }
                balance[group]=local;
            }
        }

        public (int Generation,int Demand,int Used) PowerAt(int x,int z)
        {
            AllocatePower();
            balance.TryGetValue(PowerGrid().GroupAt(x,z),out var local);
            return local;
        }

        public float MotorSpeed(Site s)
        {
            if(!s.Motor || Turbines.Count==0) return 1f;
            AllocatePower();
            var w=SawOperator(Sites.IndexOf(s));
            return w!=null && driven.Contains(w) ? 1+w.SawBoost*.5f : 1f;
        }

        public bool MotorRunning(Site s) => MotorSpeed(s)>1f;

        public bool ValidPower()
        {
            if(Turbines==null || Turbines.Count>Cells || Poles==null) return false;
            var seen=new HashSet<int>();
            foreach(var p in Turbines)
                if(!ClearPoleCell(p.X,p.Z) || HasPole(p.X,p.Z) || !seen.Add(Cell(p.X,p.Z)) || !RotorClear(p.X,p.Z))
                    return false;
            int motors=0;
            foreach(var s in Sites)
                if(s.Motor)
                {
                    if(!s.Complete || s.Kind!=Kind.Sawmill) return false;
                    motors++;
                }
            foreach(var w in Workers)
                if(w.SawBoost!=0 || w.SawRemainder!=0)
                {
                    if((uint)w.SawBoost>2 || (uint)w.SawRemainder>1 || w.SawBoost!=1 && w.SawRemainder!=0 ||
                        w.Task!=Work.Processing || w.Product!=Good.Plank || w.Timer<=0 ||
                        (uint)w.SiteIndex>=Sites.Count || Sites[w.SiteIndex].Kind!=Kind.Sawmill ||
                        !Sites[w.SiteIndex].Complete) return false;
                }
            return Wire<=int.MaxValue-Poles.Count-2*Turbines.Count-motors &&
                Gears<=int.MaxValue-Turbines.Count-motors;
        }
    }
}
