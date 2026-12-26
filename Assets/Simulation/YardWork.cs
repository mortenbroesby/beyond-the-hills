using System;

namespace Hills
{
    public partial class Worker
    {
        public int YardX,YardZ;
        internal bool YardTrip => Task is Work.FetchFuel or Work.DeliverFuel or Work.CollectBoard or Work.StoreBoard;
        internal bool YardJob => YardTrip || Task is Work.ToWorkshop or Work.Engineer;
    }

    public partial class Town
    {
        Worker YardWorker(YardMachine m)
        {
            foreach(var w in Workers)
                if(w.YardJob && w.YardX==m.X && w.YardZ==m.Z) return w;
            return null;
        }

        public bool NeedsPower(YardMachine m) => !m.Suspended &&
            (m.Kind==Machine.Factory && (m.Logs>0 || m.Ticks>0) ||
             m.Kind==Machine.Workshop && m.Ticks>0 && YardWorker(m)?.Task==Work.Engineer);

        public bool OrderMachine(YardMachine m,HandBatch batch=HandBatch.None)
        {
            if(m==null || !Machines.Contains(m) || m.Suspended || m.Ordered!=0 || m.Logs!=0 || m.Boards!=0 ||
                m.Ticks!=0 || m.Batch!=HandBatch.None || YardWorker(m)!=null) return false;
            if(m.Kind==Machine.Workshop && batch is HandBatch.Gear or HandBatch.Wire)
                m.Batch=batch;
            else if(batch==HandBatch.None && m.Kind is Machine.Factory or Machine.Generator)
                m.Ordered=m.Kind==Machine.Factory ? 1 : 2;
            else return false;
            return true;
        }

        public bool CancelMachineOrder(YardMachine m)
        {
            if(m==null || !Machines.Contains(m) || m.Ticks!=0 || (m.Ordered==0 && m.Batch==HandBatch.None)) return false;
            m.Ordered=0;
            m.Batch=HandBatch.None;
            YardWorker(m)?.GoHome(); // A picked-up log returns through ordinary storage.
            return true;
        }

        public bool SuspendMachine(YardMachine m)
        {
            if(m==null || !Machines.Contains(m)) return false;
            m.Suspended=!m.Suspended;
            if(m.Suspended)
            {
                var w=YardWorker(m);
                if(w!=null && w.Task!=Work.StoreBoard) w.GoHome();
            }
            return true;
        }

        bool WorkshopMissing(YardMachine m) => m.Ticks==0 &&
            (m.Batch==HandBatch.Wire && CopperIngots==0 || m.Batch==HandBatch.Gear && SparePlanks==0);

        public string MachineStatus(YardMachine m)
        {
            if(m.Suspended) return "Suspended";
            if(YardWorker(m) is Worker w) return w.Name+" · "+w.Status;
            if(m.Boards>0) return DeliveryRoom(Good.Plank)==0 ? "Make room for planks" : "Boards ready · Need a hauler";
            if(m.Ordered>0)
            {
                if(CrewSize==0) return "Assign a hauler";
                if(WorkshopLogs==0 && HallLogSource()==null) return "Waiting for a spare log";
                return "Waiting for a hauler";
            }
            if(m.Kind==Machine.Generator) return MachineRunning(m) ? "Supplying backup power" : m.Logs>0 || m.Fuel>0 ? "Ready for demand" : "Order fuel";
            if(m.Kind==Machine.Battery)
            {
                var grid=ReadGrid(m.X,m.Z);
                if(MachinePowered(m)) return grid.Used>grid.Wind ? "Discharging" : "Charging";
                return m.Charge==0 ? "Empty" : m.Charge==BankCapacity ? "Full" : "Holding charge";
            }
            if(m.Kind==Machine.Factory)
            {
                if(!NeedsPower(m)) return "Order a cut";
                return MachineRunning(m) ? "Cutting planks" : "Waiting for power";
            }
            if(m.Batch==HandBatch.None) return "Choose a batch";
            if(WorkshopMissing(m)) return m.Batch==HandBatch.Wire ? "Need 1 copper ingot" : "Need 1 spare plank";
            return "Waiting for an engineer";
        }

        // A trip reserves a source until pickup. Only the carrier holds the log after that.
        int PublicFuelClaims()
        {
            int n=0;
            foreach(var w in Workers)
                if(w.Task==Work.FetchFuel && w.PickupX==Sites[0].X && w.PickupZ==Sites[0].Z) n++;
            return n;
        }

        void StaffMachines(WorkerScheduler scheduler)
        {
            foreach(var m in Machines)
            {
                if(m.Suspended || YardWorker(m)!=null) continue;
                if(m.Batch!=HandBatch.None)
                {
                    if(WorkshopMissing(m)) continue;
                    foreach(var w in Workers)
                    {
                        if(w.Adventurer || !scheduler.Available(w) || w.HaulSlot>0 || HasHut(w) || w.BuilderSlot>0) continue;
                        if(m.Ticks==0)
                        {
                            if(m.Batch==HandBatch.Wire) CopperIngots--;
                            else { Supply.Withdraw(Good.Plank,1); Today.Consume(Good.Plank); }
                            m.Ticks=40;
                        }
                        StartYardJob(w,m,Work.ToWorkshop,"To the workshop");
                        break;
                    }
                    continue;
                }
                if(m.Ordered==0 && m.Boards==0) continue;
                if(m.Boards>0 && DeliveryRoom(Good.Plank)<=0) continue;
                foreach(var w in Workers)
                {
                    if(w.Task!=Work.Idle || w.Adventurer || HasHut(w)) continue;
                    int slot=FreeHaulSlot(w);
                    if(slot==0) continue;
                    if(m.Boards>0) StartYardJob(w,m,Work.CollectBoard,"Collecting planks");
                    else
                    {
                        var source=WorkshopLogs>0 ? Sites[0] : NeedsHeatDelivery ? null : TimberRack(m.X,m.GateZ);
                        if(source==null) break;
                        w.PickupX=source.X;
                        w.PickupZ=source.Z;
                        StartYardJob(w,m,Work.FetchFuel,"Collecting a log");
                    }
                    w.HaulTrip=slot;
                    break;
                }
            }
        }

        static void StartYardJob(Worker w,YardMachine m,Work action,string status)
        {
            w.YardX=m.X;
            w.YardZ=m.Z;
            w.SiteIndex=-1;
            w.Task=action;
            w.Status=status;
            w.Revision=-1;
        }

        void StepYard(Worker w)
        {
            var m=MachineAt(w.YardX,w.YardZ);
            if(m==null || (m.Suspended && w.Task!=Work.StoreBoard)) { w.GoHome(); return; }
            switch(w.Task)
            {
                case Work.ToWorkshop:
                    if(!Walk(w,m.X,m.GateZ)) return;
                    w.Task=Work.Engineer;
                    w.Status=m.Batch==HandBatch.Wire ? "Drawing wire" : "Carving a gear";
                    break;
                case Work.Engineer:
                    m.Ticks-=MachinePowered(m) ? 2 : 1;
                    if(m.Ticks>0) return;
                    m.Ticks=0;
                    if(m.Batch==HandBatch.Wire) Wire+=4;
                    else Gears++;
                    m.Batch=HandBatch.None;
                    w.GoHome();
                    break;
                case Work.FetchFuel:
                    bool hall=w.PickupX==Sites[0].X && w.PickupZ==Sites[0].Z;
                    var source=hall ? Sites[0] : LogSource(w);
                    if(source==null || source.Suspended || m.Ordered==0 ||
                        (hall ? Available(Good.Log)<=HeatTarget : source.Logs==0 || NeedsHeatDelivery))
                    { w.GoHome(); return; }
                    if(!Walk(w,source.GateX,source.GateZ)) return;
                    if(hall) Supply.Withdraw(Good.Log,1);
                    else source.Stores[(int)Good.Log]--;
                    w.Cargo=Good.Log;
                    StartYardJob(w,m,Work.DeliverFuel,m.Kind==Machine.Factory ? "Log to factory" : "Log to generator");
                    break;
                case Work.DeliverFuel:
                    if(!Walk(w,m.X,m.GateZ)) return;
                    m.Ordered--;
                    m.Logs++;
                    w.Cargo=Good.None;
                    w.GoHome();
                    break;
                case Work.CollectBoard:
                    if(!Walk(w,m.X,m.GateZ)) return;
                    if(DeliveryRoom(Good.Plank,w)<=0) { w.GoHome(); return; }
                    m.Boards--;
                    w.Cargo=Good.Plank;
                    StartYardJob(w,m,Work.StoreBoard,"Plank to stores");
                    break;
                case Work.StoreBoard:
                    if(!Walk(w,HomeX,HomeZ)) return;
                    if(!Supply.HasSpace(Good.Plank)) { w.Status="Make room for planks"; return; }
                    Supply.Deposit(Good.Plank,1);
                    w.Cargo=Good.None;
                    w.GoHome();
                    break;
            }
        }

        void RunFactories()
        {
            foreach(var m in Machines)
            {
                if(m.Kind!=Machine.Factory || !MachinePowered(m)) continue;
                if(m.Ticks==0)
                {
                    m.Logs--;
                    Today.Consume(Good.Log);
                    m.Ticks=40;
                }
                if(--m.Ticks>0) continue;
                m.Boards=ProductionCatalog.Batch(Good.Plank).Yield;
                Today.Produce(Good.Plank,m.Boards);
            }
        }
    }
}
