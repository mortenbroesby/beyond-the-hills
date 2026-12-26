using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class YardChecks
{
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }

    static Town Copy(Town t)
    {
        var json=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        var copy=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,json),json);
        Check(copy.ValidMachines() && copy.ValidHauling(),"Recover yard work");
        return copy;
    }

    static void Wait(Town t,Func<bool> done)
    {
        for(int i=0;i<1200;i++)
        {
            if(done()) return;
            t.Tick(.05f);
        }
        throw new Exception(string.Join(", ",t.Machines.Select(m=>t.MachineStatus(m)))+" "+string.Join(", ",t.Workers.Select(w=>w.Status)));
    }

    static Town Place(Machine k)
    {
        var t=new Town { DayTick=1200,Wire=1,Gears=2,BrassIngots=1,CopperIngots=1 };
        t.SetStock(Good.Plank,12);
        t.SetStock(Good.Zinc,1);
        var p=(from x in Enumerable.Range(-7,12) from z in Enumerable.Range(-7,12)
            where t.MachineGround(Machine.Factory,x,z) && t.PoleGround(x-1,z) && t.PoleGround(x-1,z-1)
            orderby Math.Abs(x+5)+Math.Abs(z+4) select (x,z)).First();
        Check(t.ChangeMachine(k,p.x,p.z,false),t.MachineIssue(k,p.x,p.z,false));
        Check(t.ValidMachines() && t.Wire==0,"Valid placement");
        return t;
    }

    static void Workshop(bool powered)
    {
        var t=Place(Machine.Workshop);
        var m=t.Machines[0];
        if(powered)
        {
            t.Poles.Add(new Pole(m.X-1,m.Z));
            t.Turbines.Add(new Pole(m.X-1,m.Z-1));
        }
        Check(t.OrderMachine(m,HandBatch.Wire),"Order wire");
        Wait(t,()=>m.Ticks==40);
        Check(t.CopperIngots==0 && !t.NeedsPower(m) && !t.CancelMachineOrder(m),"Paid inputs before travel");
        Check(t.SuspendMachine(m) && t.SuspendMachine(m) && t.ValidMachines(),"Interruption");
        t=Copy(t);
        m=t.Machines[0];
        Wait(t,()=>t.NeedsPower(m));
        Check(m.Ticks==40 && t.MachineRunning(m)==powered,"Travel excluded");
        t.Tick(.05f);
        t=Copy(t);
        m=t.Machines[0];
        int remaining=1;
        while(m.Ticks>0 && remaining<60) { t.Tick(.05f); remaining++; }
        Check(remaining==(powered ? 20 : 40) && t.Wire==4 && t.CopperIngots==0,"One batch");
        int stock=t.Available(Good.Plank);
        Check(t.OrderMachine(m,HandBatch.Gear),"Order gear");
        Wait(t,()=>m.Batch==HandBatch.None);
        Check(t.Gears==2 && t.Available(Good.Plank)==stock-1,"One gear blank");
    }

    static void Fuel()
    {
        var t=Place(Machine.Generator);
        var m=t.Machines[0];
        t.SetStock(Good.Log,2);
        t.Tick(1);
        Check(m.Logs==0 && t.Available(Good.Log)==2,"No automatic supply");
        Check(t.AssignHauler(1,1) && t.OrderMachine(m),"Named fuel crew");
        Wait(t,()=>t.Workers[1].Task==Work.FetchFuel);
        Check(t.CancelMachineOrder(m) && t.Available(Good.Log)==2 && t.ValidHauling(),"Release reservation");
        Check(t.OrderMachine(m),"Try again");
        Wait(t,()=>t.Workers[1].Task==Work.DeliverFuel);
        t=Copy(t);
        m=t.Machines[0];
        Check(t.CancelMachineOrder(m) && t.ValidHauling(),"Recall live cargo");
        Wait(t,()=>t.Available(Good.Log)==2);
        Check(t.OrderMachine(m),"Order two logs");
        Wait(t,()=>m.Logs==2);
        Check(m.Ordered==0 && t.Available(Good.Log)==0 && !t.OrderMachine(m),"Rack limit");
        Check(t.ChangeMachine(m.Kind,m.X,m.Z,true) && t.Available(Good.Log)==2,"Recover unspent fuel");
    }

    static void Factory()
    {
        var t=Place(Machine.Factory);
        var m=t.Machines[0];
        var shed=new Site { Kind=Kind.Woodcutter,X=3,Z=0,Complete=true };
        shed.Stores[(int)Good.Log]=1;
        t.RegisterSite(shed);
        Check(t.OrderMachine(m),"Order a cut");
        Wait(t,()=>t.Workers.Any(w=>w.Task==Work.FetchFuel));
        t=Copy(t);
        m=t.Machines[0];
        Wait(t,()=>m.Logs==1);
        t.Tick(1);
        Check(m.Ticks==0 && m.Boards==0 && m.Logs==1 && t.NeedsPower(m),"No power");
        t.Poles.Add(new Pole(m.X-1,m.Z));
        t.Turbines.Add(new Pole(m.X-1,m.Z-1));
        t.DayTick=1200;
        t.Tick(.5f);
        Check(m.Logs==0 && m.Ticks==30,"First ten ticks");
        t.Poles.Clear();
        t.Tick(.5f);
        Check(m.Ticks==30,"Outage");
        t=Copy(t);
        m=t.Machines[0];
        int planks=t.Available(Good.Plank);
        t.Poles.Add(new Pole(m.X-1,m.Z));
        t.SetHaulers(0);
        t.Tick(1.5f);
        int yield=ProductionCatalog.Batch(Good.Plank).Yield;
        Check(m.Ticks==0 && m.Boards==yield && !t.OrderMachine(m) && t.Available(Good.Plank)==planks,"Output waits");
        t.SetHaulers(1);
        Wait(t,()=>t.Workers.Any(w=>w.Task==Work.StoreBoard));
        t=Copy(t);
        m=t.Machines[0];
        Wait(t,()=>t.Available(Good.Plank)==planks+yield);
        Check(m.Boards==0 && t.ValidMachines() && t.ValidHauling(),"Deliver boards");
    }

    static void RecoveryLimits()
    {
        var t=Place(Machine.Battery);
        var bank=t.Machines[0];
        t.Machines.Add(new YardMachine {Kind=Machine.Generator,X=bank.X,Z=bank.Z});
        Check(!t.ValidMachines(),"Invalid overlap");
        t.Machines.RemoveAt(1);
        bank.Charge=Town.BankCapacity+1;
        Check(!t.ValidMachines(),"Invalid charge");
        bank.Charge=0;
        foreach(var c in t.Sites[0].Chests)
            Array.Fill(c.Slots,new PackSlot{Good=Good.Stone,Count=ProductionCatalog.Item(Good.Stone).Stack});
        var slots=t.Sites[0].Chests[0].Slots;
        slots[0]=default;
        Check(!t.ChangeMachine(bank.Kind,bank.X,bank.Z,true) && t.Wire==0,"One free slot cannot hold zinc and plank");
        slots[1]=default;
        Check(t.ChangeMachine(bank.Kind,bank.X,bank.Z,true) && t.Available(Good.Zinc)==1,"Split refund");
    }

    static void ProtectedFuel()
    {
        var t=Place(Machine.Generator);
        var m=t.Machines[0];
        t.Sites.Add(new Site {Kind=Kind.Cottage,X=4,Z=4,Complete=true});
        t.FillHomes();
        t.Day=42;
        t.HeatingTrial=true;
        t.ShortFirstYear=false;
        Check(t.HeatTarget>0,"Autumn reserve");
        t.SetStock(Good.Log,t.HeatTarget);
        Check(t.OrderMachine(m),"Order before stock arrives");
        t.Tick(2);
        Check(m.Logs==0 && m.Ordered==2 && t.Available(Good.Log)==t.HeatTarget,"Do not divert heating logs");
        t.SetStock(Good.Log,t.HeatTarget+1);
        Wait(t,()=>m.Logs==1);
        Check(t.Available(Good.Log)==t.HeatTarget && t.CancelMachineOrder(m) && m.Logs==1,"Cancel outstanding only");
    }

    public static void Run()
    {
        foreach(var k in Enum.GetValues<Machine>())
        {
            var t=Place(k);
            int x=t.Machines[0].X+Town.MachineSize(k)-1,z=t.Machines[0].GateZ;
            Check(t.MachineAt(x,z)==t.Machines[0] && !t.PoleGround(x,z) && !t.GardenGround(x,z) &&
                !t.CanRoad(x,z) && !t.MachineGround(Machine.Battery,x,z),"Reserve whole footprint");
            Check(t.ChangeMachine(k,x,z,true) && !t.ChangeMachine(k,x,z,true) && t.Gears==2 && t.Wire==1 &&
                t.Available(Good.Zinc)==1 && t.BrassIngots==1 && t.Available(Good.Plank)==12,"Return once");
        }
        RecoveryLimits();
        ProtectedFuel();
        Workshop(false);
        Workshop(true);
        Fuel();
        Factory();
        Console.WriteLine("Passed utility yard costs, staffing and physical deliveries.");
    }
}
