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

        public const int PowerHour=DaySeconds*20/24, BankCapacity=120*PowerHour, LogEnergy=20*PowerHour;
        const int DeviceRate=20;

        struct GridFlow
        {
            public int Wind,Potential,Demand,Used,StorageDraw,Surplus,Stored,Rate;
            public bool Request()
            {
                Demand+=10;
                if(Potential-Used<10) return false;
                Used+=10;
                return true;
            }
        }

        [NonSerialized] HashSet<Worker> driven;
        [NonSerialized] HashSet<YardMachine> powered;
        [NonSerialized] Dictionary<int,GridFlow> balance;

        // Meter a single snapshot before workers move. Only simulation ticks settle it.
        internal void AllocatePower(bool advance=false)
        {
            driven??=new();
            powered??=new();
            balance??=new();
            driven.Clear();
            powered.Clear();
            balance.Clear();
            if(Poles.Count==0) return;
            var network=PowerGrid();
            foreach(var turbine in Turbines)
            {
                int group=network.GroupAt(turbine.X,turbine.Z);
                if(group<0) continue;
                balance.TryGetValue(group,out var local);
                local.Wind+=WindPower;
                local.Potential+=WindPower;
                local.Surplus+=WindPower;
                balance[group]=local;
            }
            foreach(var m in Machines)
            {
                if(m.Suspended) continue;
                int group=network.GroupAt(m.X,m.Z);
                if(group<0) continue;
                balance.TryGetValue(group,out var local);
                if(m.Kind==Machine.Battery)
                {
                    local.Stored+=m.Charge;
                    local.Rate+=Math.Min(DeviceRate,m.Charge);
                    local.Potential+=Math.Min(DeviceRate,m.Charge);
                }
                if(m.Kind==Machine.Generator)
                    local.Potential+=Math.Min(DeviceRate,m.Fuel+m.Logs*LogEnergy);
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
                if(local.Request()) driven.Add(w);
                balance[group]=local;
            }
            // Serve complete loads only. Remaining wind can charge, never burn fuel to charge.
            void Serve(Machine kind)
            {
                foreach(var m in Machines)
                {
                    if(m.Kind!=kind || m.Suspended || !NeedsPower(m)) continue;
                    int group=network.GroupAt(m.X,m.Z);
                    if(group<0) continue;
                    var local=balance[group];
                    if(local.Request()) powered.Add(m);
                    balance[group]=local;
                }
            }
            Serve(Machine.Workshop);
            Serve(Machine.Factory);
            foreach(var m in Machines)
            {
                if(m.Suspended || m.Kind!=Machine.Battery) continue;
                int group=network.GroupAt(m.X,m.Z);
                if(group<0) continue;
                var local=balance[group];
                int excess=Math.Max(0,local.Surplus-local.Used);
                int deficit=Math.Max(0,local.Used-local.Wind-local.StorageDraw);
                int input=Math.Min(DeviceRate,Math.Min(excess,BankCapacity-m.Charge));
                int output=Math.Min(DeviceRate,Math.Min(deficit,m.Charge));
                if(input+output>0) powered.Add(m);
                if(advance) m.Charge+=input-output;
                local.Surplus-=input;
                local.StorageDraw+=output;
                balance[group]=local;
            }
            foreach(var m in Machines)
            {
                if(m.Suspended || m.Kind!=Machine.Generator) continue;
                int group=network.GroupAt(m.X,m.Z);
                if(group<0) continue;
                var local=balance[group];
                int deficit=local.Used-local.Wind-local.StorageDraw;
                int draw=Math.Min(DeviceRate,Math.Min(deficit,m.Fuel+m.Logs*LogEnergy));
                if(draw<=0) continue;
                powered.Add(m);
                if(advance)
                {
                    if(m.Fuel<draw)
                    {
                        m.Fuel+=LogEnergy;
                        m.Logs--;
                        Today.Consume(Good.Log);
                    }
                    m.Fuel-=draw;
                }
                local.StorageDraw+=draw;
                balance[group]=local;
            }
        }

        public void ReadPowerState() => AllocatePower();

        public bool MachinePowered(YardMachine m) => powered!=null && powered.Contains(m);

        public bool MachineRunning(YardMachine m)
        {
            AllocatePower();
            return MachinePowered(m);
        }

        GridFlow ReadGrid(int x,int z)
        {
            AllocatePower();
            balance.TryGetValue(PowerGrid().GroupAt(x,z),out var local);
            return local;
        }

        [NonSerialized] List<int> reserve;

        // Skip ahead until a bank's share changes. A full bank cannot replace
        // a depleted neighbour when demand exceeds its own discharge rate.
        float ReserveHours(int group,int gap)
        {
            reserve??=new();
            reserve.Clear();
            var network=PowerGrid();
            foreach(var m in Machines)
                if(!m.Suspended && m.Kind==Machine.Battery && m.Charge>0 && network.GroupAt(m.X,m.Z)==group)
                    reserve.Add(m.Charge);
            int ticks=0;
            while(true)
            {
                int left=gap, span=int.MaxValue;
                foreach(int charge in reserve)
                {
                    if(charge==0) continue;
                    int draw=Math.Min(left,Math.Min(DeviceRate,charge));
                    span=Math.Min(span,charge/draw);
                    left-=draw;
                    if(left==0) break;
                }
                if(left>0) return (float)ticks/PowerHour;
                ticks+=span;
                left=gap;
                for(int i=0;i<reserve.Count && left>0;i++)
                {
                    int draw=Math.Min(left,Math.Min(DeviceRate,reserve[i]));
                    reserve[i]-=span*draw;
                    left-=draw;
                }
            }
        }

        public (int Stored,float Hours,int Spilled) StorageAt(int x,int z)
        {
            var local=ReadGrid(x,z);
            int gap=local.Demand-local.Wind;
            float hours=gap<=0 || gap>local.Rate ? 0 :
                gap<=DeviceRate ? (float)local.Stored/PowerHour/gap : ReserveHours(PowerGrid().GroupAt(x,z),gap);
            return (local.Stored,hours,Math.Max(0,local.Surplus-local.Used));
        }

        public (int Generation,int Demand,int Used) PowerAt(int x,int z)
        {
            var local=ReadGrid(x,z);
            return (local.Wind+local.StorageDraw,local.Demand,local.Used);
        }

        public float MotorSpeed(Site s)
        {
            if(!s.Motor || (Turbines.Count==0 && Machines.Count==0)) return 1f;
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
