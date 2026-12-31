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

        Worker DriveOperator(int index) => Sites[index].Kind==Kind.Blacksmith
            ? FurnaceOperator(Sites[index]) : SawOperator(index);

        public Worker SawOperator(Site mill)
        {
            int index=Sites.IndexOf(mill);
            return index>=0 && mill.Kind==Kind.Sawmill ? SawOperator(index) : null;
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
            if(!HallReady || s==null || s.Kind is not (Kind.Sawmill or Kind.Blacksmith) || !s.Complete || !Sites.Contains(s)) return "Select a finished sawmill or forge";
            if(s.Adapter) return "Recover the adapter first";
            if(s.Motor!=remove) return remove ? "No motor fitted" : "Motor already fitted";
            if(remove)
            {
                if(s.Feeder) return "Recover the feeder first";
                if(s.Kind==Kind.Blacksmith && Firing(s)) return "Finish smelting first";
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
        public const int BankReserve=BankCapacity/4;
        const int DeviceRate=20;

        // Only the part of the discharge rate below the floor is restricted.
        static int FreeRate(int charge,YardMachine bank) =>
            Math.Min(bank.Rate,Math.Max(0,charge-bank.Floor));

        static int Draw(int charge,YardMachine bank,int deficit,ref int essential)
        {
            int free=FreeRate(charge,bank);
            int draw=Math.Min(deficit,Math.Min(Math.Min(bank.Rate,charge),free+essential));
            essential-=Math.Max(0,draw-free);
            return draw;
        }

        struct GridFlow
        {
            public int Renewable,Potential,Demand,Used,StorageDraw,Surplus,Stored,Limited,Essential,ReservedUsed;
            public int ProtectedDraw => Math.Max(0,Essential-Renewable);
        }

        [NonSerialized] HashSet<Worker> driven;
        [NonSerialized] HashSet<Site> feeders;
        [NonSerialized] Dictionary<YardMachine,int> batteryFlow;
        [NonSerialized] HashSet<YardMachine> powered;
        [NonSerialized] Dictionary<int,GridFlow> balance;

        bool HasPowerEquipment => District || Turbines.Count!=0 || Machines.Count!=0;
        // Meter a single snapshot before workers move. Only simulation ticks settle it.
        internal void AllocatePower(bool advance=false)
        {
            feeders??=new();
            batteryFlow??=new();
            feeders.Clear();
            batteryFlow.Clear();
            driven??=new();
            powered??=new();
            balance??=new();
            driven.Clear();
            powered.Clear();
            balance.Clear();
            StartSteam();
            if(!District && Poles.Count==0)
            {
                if(advance) foreach(var flow in steamDraw) BurnFuel(flow.Key,flow.Value);
                return;
            }
            var network=PowerGrid();
            if(District) RiverSupply(network);
            bool cut=District && Blackout;
            foreach(var turbine in Turbines)
            {
                if(cut) break;
                int group=network.GroupAt(turbine.X,turbine.Z);
                if(group<0) continue;
                balance.TryGetValue(group,out var local);
                local.Renewable+=WindPower;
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
                    if(cut) { balance[group]=local; continue; }
                    local.Limited+=Math.Min(m.Rate,m.Charge)-FreeRate(m.Charge,m);
                    local.Potential+=Math.Min(m.Rate,m.Charge);
                }
                if(!cut && m.Kind==Machine.Dynamo) LinkDynamo(m,group);
                if(!cut && m.Kind==Machine.Generator)
                    local.Potential+=Math.Min(DeviceRate,m.Fuel+m.Logs*LogEnergy);
                balance[group]=local;
            }
            // A feeder cannot cut by hand. Allocate these loads before assisted work.
            foreach(var s in Sites)
            {
                if(!s.Feeder || !NeedsFeederPower(s)) continue;
                int group=network.GroupAt(s.X,s.Z);
                if(group<0) continue;
                balance.TryGetValue(group,out var local);
                if(RequestPower(group,ref local,true)) feeders.Add(s);
                balance[group]=local;
            }
            for(int i=1;i<Sites.Count;i++)
            {
                var s=Sites[i];
                if(!s.Motor || s.Feeder || s.Suspended) continue;
                bool saw=s.Kind==Kind.Sawmill;
                if(saw && s.Logs<ProductionCatalog.Batch(Good.Plank).Amount) continue;
                var w=DriveOperator(i);
                if(w==null || saw && w.SawBoost==0) continue;
                int group=network.GroupAt(s.X,s.Z);
                if(group<0) continue;
                balance.TryGetValue(group,out var local);
                if(RequestPower(group,ref local)) driven.Add(w);
                balance[group]=local;
            }
            // Serve complete loads only. Remaining wind can charge, never burn fuel to charge.
            foreach(var m in Machines)
            {
                if(!NeedsPower(m)) continue;
                int group=network.GroupAt(m.X,m.Z);
                if(group<0) continue;
                var local=balance[group];
                if(RequestPower(group,ref local)) powered.Add(m);
                balance[group]=local;
            }
            if(District) DistrictDemand(network,advance);
            foreach(var m in Machines)
            {
                if(m.Suspended || m.Kind!=Machine.Battery) continue;
                int group=network.GroupAt(m.X,m.Z);
                if(group<0) continue;
                var local=balance[group];
                int excess=Math.Max(0,local.Surplus-local.Used);
                int deficit=Math.Max(0,local.Used-local.Renewable-local.StorageDraw);
                int input=Math.Min(m.Rate,Math.Min(excess,m.Capacity-m.Charge));
                int eligible=local.ProtectedDraw-local.ReservedUsed;
                int output=Draw(m.Charge,m,deficit,ref eligible);
                local.ReservedUsed=local.ProtectedDraw-eligible;
                batteryFlow[m]=input-output;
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
                int deficit=local.Used-local.Renewable-local.StorageDraw;
                int draw=Math.Min(DeviceRate,Math.Min(deficit,m.Fuel+m.Logs*LogEnergy));
                if(draw<=0) continue;
                powered.Add(m);
                if(advance) BurnFuel(m,draw);
                local.StorageDraw+=draw;
                balance[group]=local;
            }
            if(advance) foreach(var flow in steamDraw) BurnFuel(flow.Key,flow.Value);
        }

        internal bool FeederPowered(Site mill) => feeders!=null && feeders.Contains(mill);

        public int BatteryFlow(YardMachine bank)
        {
            AllocatePower();
            return batteryFlow.TryGetValue(bank,out int flow) ? flow : 0;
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

        [NonSerialized] List<(int charge,YardMachine bank,int draw)> reserve;

        // Replay the same draw order in spans ending at depletion or a reserve boundary.
        // Assume constant wind and demand and exclude fuel from the battery estimate.
        float ReserveHours(int group,int gap,int essential)
        {
            reserve??=new();
            reserve.Clear();
            var network=PowerGrid();
            foreach(var m in Machines)
                if(!m.Suspended && m.Kind==Machine.Battery && m.Charge>0 && network.GroupAt(m.X,m.Z)==group)
                    reserve.Add((m.Charge,m,0));
            int ticks=0;
            while(true)
            {
                int left=gap, span=int.MaxValue, eligible=essential;
                for(int i=0;i<reserve.Count && left>0;i++)
                {
                    var (charge,bank,_)=reserve[i];
                    int draw=Draw(charge,bank,left,ref eligible);
                    reserve[i]=(charge,bank,draw);
                    if(draw==0) continue;
                    int until=charge>bank.Floor ? charge-bank.Floor : charge;
                    span=Math.Min(span,Math.Max(1,until/draw));
                    left-=draw;
                }
                if(left>0) return (float)ticks/PowerHour;
                ticks+=span;
                left=gap;
                for(int i=0;i<reserve.Count && left>0;i++)
                {
                    var (charge,bank,draw)=reserve[i];
                    reserve[i]=(charge-span*draw,bank,0);
                    left-=draw;
                }
            }
        }

        public (int Stored,float Hours,int Spilled) StorageAt(int x,int z)
        {
            var local=ReadGrid(x,z);
            int gap=local.Demand-local.Renewable;
            float hours=Blackout || gap<=0 ? 0 : ReserveHours(PowerGrid().GroupAt(x,z),gap,local.ProtectedDraw);
            return (local.Stored,hours,Math.Max(0,local.Surplus-local.Used));
        }

        public (int Generation,int Demand,int Used) PowerAt(int x,int z)
        {
            var local=ReadGrid(x,z);
            return (local.Renewable+local.StorageDraw,local.Demand,local.Used);
        }

        public float MotorSpeed(Site s)
        {
            if(!HasPowerEquipment || !s.Motor && !s.Adapter) return 1f;
            AllocatePower();
            if(s.Feeder) return FeederPowered(s) ? 2 : 1;
            if(s.Adapter && s.Kind!=Kind.Sawmill) return AdapterPowered(s) ? 2 : 1;
            var w=DriveOperator(Sites.IndexOf(s));
            if(s.Kind==Kind.Blacksmith) return w!=null && driven.Contains(w) ? 2 : 1;
            return w!=null && driven.Contains(w) ? 1+w.SawBoost*.5f : 1f;
        }

        public bool MotorRunning(Site s) => s.Motor && MotorSpeed(s)>1f;

        public bool ValidPower()
        {
            if(!ValidDistrict()) return false;
            if(Turbines==null || Turbines.Count>Cells || Poles==null) return false;
            var seen=new HashSet<int>();
            foreach(var p in Turbines)
                if(!ClearPoleCell(p.X,p.Z) || HasPole(p.X,p.Z) || !seen.Add(Cell(p.X,p.Z)) || !RotorClear(p.X,p.Z))
                    return false;
            int motors=0, automatic=0, adapters=0;
            foreach(var s in Sites)
            {
                if(s.Adapter)
                {
                    if(!s.Complete || s.Motor || s.Feeder || s.DistrictKit || !SupportsAdapter(s.Kind)) return false;
                    adapters++;
                }
                if(s.Motor)
                {
                    if(!s.Complete || s.Kind is not (Kind.Sawmill or Kind.Blacksmith)) return false;
                    motors++;
                    if(s.Feeder) automatic++;
                }
            }
            foreach(var w in Workers)
            {
                if(w.Stonecutting && (w.Task!=Work.Processing || w.Timer<=0 ||
                    (uint)w.SiteIndex>=Sites.Count || Sites[w.SiteIndex].Kind!=Kind.Quarry || !Sites[w.SiteIndex].Complete))
                    return false;
                if(w.SawBoost!=0 || w.SawRemainder!=0)
                {
                    if((uint)w.SawBoost>2 || (uint)w.SawRemainder>1 || w.SawBoost!=1 && w.SawRemainder!=0 ||
                        w.Task!=Work.Processing || w.Product!=Good.Plank || w.Timer<=0 ||
                        (uint)w.SiteIndex>=Sites.Count || Sites[w.SiteIndex].Kind!=Kind.Sawmill ||
                        !Sites[w.SiteIndex].Complete) return false;
                }
            }
            return Wire<=int.MaxValue-Poles.Count-2*Turbines.Count-motors-automatic &&
                Gears<=int.MaxValue-Turbines.Count-motors-2*automatic-adapters;
        }
    }
}
