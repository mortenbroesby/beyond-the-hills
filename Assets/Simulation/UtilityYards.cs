using System;
using System.Collections.Generic;

namespace Hills
{
    public enum Machine { Workshop, Battery, Generator, Boiler, Dynamo, Engine }

    [Serializable]
    public sealed class YardMachine
    {
        public Machine Kind;
        public int X,Z,Charge,Fuel,Logs,Ordered,Ticks;
        public HandBatch Batch;
        public bool Suspended,Protected,Twin;
        public int LogLimit => Kind==Machine.Boiler ? (Twin ? 4 : 2) : Kind==Machine.Generator ? 2 : 0;
        public int OrderSize => Ordered>0 || Suspended || Kind==Machine.Generator && Logs!=0 ?
            0 : Math.Min(2,LogLimit-Logs);
        public int Cells=1;
        public int Capacity => Cells*Town.BankCapacity;
        public int Rate => Cells*20;
        internal int Floor => Protected ? Cells*Town.BankReserve : 0;
        internal int GateZ => Z+Town.MachineSize(Kind)-1;
        internal GridFootprint Area => Town.MachineArea(Kind,X,Z);
    }

    public partial class Town
    {
        public List<YardMachine> Machines=new();

        public static int MachineSize(Machine k) => k switch
        {
            Machine.Battery=>1, _=>2
        };

        static (int planks,int gears) Materials(Machine k) => k switch
        {
            Machine.Workshop or Machine.Dynamo=>(3,1), Machine.Battery=>(1,0),
            Machine.Generator or Machine.Engine or Machine.Boiler=>(2,1),
            _=>throw new ArgumentOutOfRangeException(nameof(k))
        };

        static bool NeedsWire(Machine k) => k is not (Machine.Engine or Machine.Boiler);

        public string MachineCost(Machine k)
        {
            var (planks,gears)=Materials(k);
            return planks+(planks==1 ? " plank" : " planks")+
                (gears==0 ? " · 1 zinc" : " · 1 gear")+(NeedsWire(k) ? " · 1 wire" : "");
        }

        internal static GridFootprint MachineArea(Machine kind,int x,int z)
        {
            int side=MachineSize(kind)*Subdivisions;
            return new GridFootprint(x*Subdivisions,z*Subdivisions,side,side);
        }

        public YardMachine MachineAt(int x,int z)
        {
            foreach(var m in Machines)
                if(x>=m.X && z>=m.Z && x<m.X+MachineSize(m.Kind) && z<=m.GateZ) return m;
            return null;
        }

        bool MachineIn(GridFootprint area)
        {
            foreach(var m in Machines) if(area.Overlaps(m.Area)) return true;
            return false;
        }

        bool YardGround(Machine k,int x,int z,bool placing)
        {
            if((uint)k>(uint)Machine.Engine || !Inside(x,z)) return false;
            int side=MachineSize(k);
            if(side>1 && NearBridge(MachineArea(k,x,z))) return false;
            for(int i=x;i<x+side;i++)
                for(int j=z;j<z+side;j++)
                    if(!ClearPoleCell(i,j) || HasPole(i,j) || HasTurbine(i,j) ||
                        placing && (MachineAt(i,j)!=null || Claimed(i,j))) return false;
            return Land.LevelYard(x,z,MachineArea(k,x,z)) && TravelTime(HomeX,HomeZ,x,z+side-1)>=0;
        }

        public bool MachineGround(Machine k,int x,int z) => YardGround(k,x,z,true);

        // SpaceFor counts the same empty slot for every item. Allocate each free slot only once.
        bool YardRefundFits(int planks,int zinc,int logs)
        {
            int empty=0;
            foreach(var chest in Supply.Chests)
                foreach(var slot in chest.Slots)
                {
                    if(slot.Empty) empty++;
                    else if(slot.Good==Good.Plank) planks-=slot.Limit-slot.Count;
                    else if(slot.Good==Good.Zinc) zinc-=slot.Limit-slot.Count;
                    else if(slot.Good==Good.Log) logs-=slot.Limit-slot.Count;
                }
            int Slots(int amount,Good g)
            {
                int limit=ProductionCatalog.Item(g).Stack;
                return (Math.Max(0,amount)+limit-1)/limit;
            }
            return Slots(planks,Good.Plank)+Slots(zinc,Good.Zinc)+Slots(logs,Good.Log)<=empty;
        }

        public string TwinIssue(YardMachine boiler)
        {
            if(!HallReady || boiler?.Kind!=Machine.Boiler || !Machines.Contains(boiler)) return "Select a steam boiler";
            if(boiler.Twin) return "Already a twin boiler";
            return MachineMaterials(Machine.Boiler);
        }

        public bool AddTwin(YardMachine boiler)
        {
            if(TwinIssue(boiler)!=null) return false;
            var (planks,gears)=Materials(Machine.Boiler);
            Supply.Withdraw(Good.Plank,planks);
            Gears-=gears;
            boiler.Twin=true;
            MapRevision++;
            return true;
        }

        public const int MaxCells=3;

        public int LinkedCells(YardMachine bank,int dx,int dz)
        {
            if(bank.Kind!=Machine.Battery || Math.Abs(dx)+Math.Abs(dz)!=1) return 0;
            var other=MachineAt(bank.X+dx,bank.Z+dz);
            if(other?.Kind!=Machine.Battery) return 0;
            var network=PowerGrid();
            int group=network.GroupAt(bank.X,bank.Z);
            return group>=0 && network.GroupAt(other.X,other.Z)==group ? Math.Min(bank.Cells,other.Cells) : 0;
        }

        public string CellIssue(YardMachine bank)
        {
            if(!HallReady || bank?.Kind!=Machine.Battery || !Machines.Contains(bank)) return "Select a battery bank";
            if(bank.Cells>=MaxCells) return "Stack full · Add a bank beside it";
            return MachineMaterials(Machine.Battery);
        }

        public bool StackCell(YardMachine bank)
        {
            if(CellIssue(bank)!=null) return false;
            Supply.Withdraw(Good.Plank,1);
            Supply.Withdraw(Good.Zinc,1);
            Wire--;
            bank.Cells++;
            MapRevision++;
            return true;
        }

        public string MachineIssue(Machine k,int x,int z,bool remove)
        {
            if(!HallReady) return "Build the village hall first";
            if((uint)k>(uint)Machine.Engine) return "Select equipment";
            var (planks,gears)=Materials(k);
            if(remove)
            {
                var m=MachineAt(x,z);
                if(m==null || m.Kind!=k) return "Select existing equipment";
                if(m.Ordered!=0 || m.Ticks!=0 || m.Batch!=HandBatch.None || YardWorker(m)!=null) return "Finish or cancel the order first";
                if(m.Fuel!=0 && k!=Machine.Boiler) return "Use remaining fuel first";
                if(m.Charge>(m.Cells-1)*BankCapacity) return m.Cells==1 ? "Discharge the bank first" : "Discharge the top cell first";
                if(m.Twin) { planks*=2; gears*=2; }
                if(!YardRefundFits(planks,k==Machine.Battery ? 1 : 0,m.Logs) ||
                    (NeedsWire(k) && Wire==int.MaxValue) || Gears>int.MaxValue-gears) return "Make room in public stores";
                return null;
            }
            if(MachineSize(k)>1 && NearBridge(MachineArea(k,x,z))) return BridgeWarning;
            if(!MachineGround(k,x,z)) return "Choose clear level land near a path";
            return MachineMaterials(k);
        }

        string MachineMaterials(Machine k)
        {
            var (planks,gears)=Materials(k);
            if(SparePlanks<planks) return planks==1 ? "Need 1 spare plank" : $"Need {planks} spare planks";
            if(NeedsWire(k) && Wire<1) return "Draw wire at the hall";
            if(Gears<gears) return "Carve 1 gear";
            if(k==Machine.Battery && Available(Good.Zinc)<1) return "Need 1 zinc ore";
            return null;
        }

        public bool ChangeMachine(Machine k,int x,int z,bool remove)
        {
            if(MachineIssue(k,x,z,remove)!=null) return false;
            var (planks,gears)=Materials(k);
            if(remove)
            {
                var m=MachineAt(x,z);
                if(m.Twin) { planks*=2; gears*=2; }
                if(m.Cells>1) m.Cells--;
                else Machines.Remove(m);
                Supply.Deposit(Good.Plank,planks);
                if(k==Machine.Battery) Supply.Deposit(Good.Zinc,1);
                if(m.Logs>0) Supply.Deposit(Good.Log,m.Logs);
            }
            else
            {
                Supply.Withdraw(Good.Plank,planks);
                if(k==Machine.Battery) Supply.Withdraw(Good.Zinc,1);
                Machines.Add(new YardMachine{Kind=k,X=x,Z=z});
            }
            int sign=remove ? 1 : -1;
            if(NeedsWire(k)) Wire+=sign;
            Gears+=sign*gears;
            MapRevision++;
            return true;
        }

        public bool ValidMachines()
        {
            if(!ValidMills() || Machines==null || Machines.Count>Cells || Machines.Count>0 && !HallReady) return false;
            var used=new HashSet<int>();
            foreach(var m in Machines)
            {
                if(m==null || !YardGround(m.Kind,m.X,m.Z,false)) return false;
                for(int i=m.X;i<m.X+MachineSize(m.Kind);i++)
                    for(int j=m.Z;j<=m.GateZ;j++)
                        if(!used.Add(Cell(i,j))) return false;
                if(m.Twin && m.Kind!=Machine.Boiler) return false;
                if(m.Cells<1 || m.Cells>(m.Kind==Machine.Battery ? MaxCells : 1)) return false;
                if((uint)m.Ticks>EngineeringTicks || (uint)m.Charge>m.Capacity || (uint)m.Fuel>LogEnergy ||
                    (uint)m.Ordered>2 || (uint)m.Logs>m.LogLimit || m.Logs+m.Ordered>m.LogLimit)
                    return false;
                if(m.Kind!=Machine.Battery && (m.Charge!=0 || m.Protected) ||
                    m.Kind is not (Machine.Generator or Machine.Boiler) && m.Fuel!=0 ||
                    m.Kind!=Machine.Workshop && m.Batch!=HandBatch.None) return false;
                if(m.Kind==Machine.Workshop)
                {
                    if(m.Batch is not (HandBatch.None or HandBatch.Wire or HandBatch.Gear) ||
                        m.Batch==HandBatch.None && m.Ticks!=0) return false;
                }
                else if(m.Ticks!=0) return false;
            }
            foreach(var w in Workers)
            {
                if(!w.YardJob) continue;
                var m=MachineAt(w.YardX,w.YardZ);
                if(m==null || w.YardX!=m.X || w.YardZ!=m.Z || YardWorker(m)!=w || w.Adventurer ||
                    w.SiteIndex!=-1 || w.CartLog || w.PairedStone || w.Basket || w.CarriesSeed ||
                    w.YardTrip!=(w.HaulTrip>0) || m.Suspended ||
                    w.Cargo!=(w.Task==Work.DeliverFuel ? Good.Log : Good.None)) return false;
                if(w.Task is Work.ToWorkshop or Work.Engineer)
                {
                    if(m.Kind!=Machine.Workshop || m.Ticks==0 ||
                        w.Task==Work.Engineer && (w.X!=m.X || w.Z!=m.GateZ)) return false;
                }
                else if(m.Ordered==0 || w.Task==Work.FetchFuel &&
                    (w.PickupX!=Sites[0].X || w.PickupZ!=Sites[0].Z) && LogSource(w)==null) return false;
            }
            return true;
        }
    }
}
