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
            where t.MachineGround(k,x,z) && t.PoleGround(x-1,z) && t.PoleGround(x-1,z-1)
            orderby Math.Abs(x+5)+Math.Abs(z+4) select (x,z)).First();
        Check(t.ChangeMachine(k,p.x,p.z,false),t.MachineIssue(k,p.x,p.z,false));
        Check(t.ValidMachines() && t.Wire==(k is Machine.Boiler or Machine.Engine ? 1 : 0),"Valid placement");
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
        int copper=t.CopperIngots;
        t.CopperIngots=0;
        Check(t.OrderMachine(m,HandBatch.Wire) && t.EngineeringStop(m)==WorkshopStop.Blocked,"Missing copper");
        Check(t.SuspendMachine(m) && t.EngineeringStop(m)==WorkshopStop.Suspended &&
            t.SuspendMachine(m) && t.CancelMachineOrder(m) && t.EngineeringStop(m)==WorkshopStop.None,"Stop precedence");
        t.CopperIngots=copper;
        Check(t.OrderMachine(m,HandBatch.Wire),"Order wire");
        Wait(t,()=>m.Ticks==40);
        Check(t.CopperIngots==0 && !t.NeedsPower(m) && !t.CancelMachineOrder(m),"Paid inputs before travel");
        Check(t.SuspendMachine(m) && t.SuspendMachine(m) && t.ValidMachines(),"Interruption");
        t=Copy(t);
        m=t.Machines[0];
        Wait(t,()=>t.NeedsPower(m));
        Check(m.Ticks==40 && t.MachineRunning(m)==powered && t.EngineeringStop(m)==WorkshopStop.None,"Travel excluded");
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

    static void Fuel(Machine kind)
    {
        var t=Place(kind);
        var m=t.Machines[0];
        m.Protected=true;
        Check(!t.ValidMachines(),"Only banks may protect a reserve");
        m.Protected=false;
        t.SetStock(Good.Log,2);
        t.Tick(1);
        Check(m.Logs==0 && t.Available(Good.Log)==2,"No automatic supply");
        Check(t.SetHaulers(0) && t.OrderMachine(m) && t.FuelStop(m)==WorkshopStop.Blocked,"Missing fuel crew");
        Check(t.SuspendMachine(m) && t.FuelStop(m)==WorkshopStop.Suspended && t.SuspendMachine(m) &&
            t.CancelMachineOrder(m) && t.FuelStop(m)==WorkshopStop.None,"Remove fuel stop");
        Check(t.SetHaulers(1) && t.AssignHauler(1,1) && t.OrderMachine(m),"Named fuel crew");
        Wait(t,()=>t.Workers[1].Task==Work.FetchFuel);
        Check(t.FuelStop(m)==WorkshopStop.None && t.CancelMachineOrder(m) &&
            t.Available(Good.Log)==2 && t.ValidHauling(),"Release reservation");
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

    static void ProtectedFuel(Machine kind)
    {
        var t=Place(kind);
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
        Check(t.FuelStop(m)==WorkshopStop.Blocked && m.Logs==0 && m.Ordered==2 && t.Available(Good.Log)==t.HeatTarget,"Do not divert heating logs");
        t.SetStock(Good.Log,t.HeatTarget+1);
        Wait(t,()=>t.Workers.Any(w=>w.Task==Work.DeliverFuel));
        Check(t.FuelStop(m)==WorkshopStop.None,"Last spare log in transit");
        Wait(t,()=>m.Logs==1);
        Check(t.FuelStop(m)==WorkshopStop.Blocked && t.Available(Good.Log)==t.HeatTarget && t.CancelMachineOrder(m) && m.Logs==1,"Cancel outstanding only");
    }

    static void TwinBoiler()
    {
        var t=Place(Machine.Boiler);
        var b=t.Machines[0];
        t.SetStock(Good.Log,4);
        int stock=t.Available(Good.Plank);
        t.Gears=0;
        Check(!t.AddTwin(b) && t.Available(Good.Plank)==stock,"No partial upgrade");
        t.Gears=1;
        Check(t.AddTwin(b) && !t.AddTwin(b) && b.Twin && b.LogLimit==4 &&
            t.Available(Good.Plank)==stock-2 && t.Gears==0,"One extra boiler");
        Check(t.AssignHauler(1,1) && t.OrderMachine(b),"Order first pair");
        Wait(t,()=>b.Logs==2);
        Check(b.OrderSize==2 && t.OrderMachine(b),"Order second pair");
        Wait(t,()=>b.Logs==3);
        Check(t.CancelMachineOrder(b) && b.OrderSize==1 && t.OrderMachine(b) && b.Ordered==1,"Order one remaining log");
        t=Copy(t);
        b=t.Machines[0];
        Wait(t,()=>b.Logs==4);
        Check(b.Twin && !t.OrderMachine(b) && t.Available(Good.Log)==0,"Full twin survives restore");
        b.Ordered=1;
        Check(!t.ValidMachines(),"No excess pending fuel");
        b.Ordered=0;
        Check(t.ChangeMachine(b.Kind,b.X,b.Z,true) && t.Gears==2 && t.Available(Good.Plank)==stock+2 &&
            t.Available(Good.Log)==4,"Recover both vessels and full rack");
        t=Place(Machine.Engine);
        b=t.Machines[0];
        Check(!t.AddTwin(b),"Only a boiler can be upgraded");
        b.Twin=true;
        Check(!t.ValidMachines(),"Reject wrong twin");
    }

    static void WorkshopDrives()
    {
        var t=new Town{DayTick=1200,Gears=5};
        t.SetStock(Good.Plank,15);
        var boiler=new YardMachine{Kind=Machine.Boiler,X=-6,Z=-4,Logs=1};
        t.Machines.Add(boiler);
        t.Machines.Add(new YardMachine{Kind=Machine.Engine,X=-3,Z=-4});
        Worker Staff(Kind kind,Work work,Good product,int x,int z)
        {
            var s=new Site{Kind=kind,Complete=true,X=x,Z=z};
            t.RegisterSite(s);
            Check(Town.SupportsAdapter(kind) && t.ChangeAdapter(s,false),"Fit "+kind);
            var w=new Worker{X=s.GateX,Z=s.GateZ,SiteIndex=t.Sites.IndexOf(s),Task=work,Product=product,Timer=24};
            t.Workers.Add(w);
            return w;
        }
        var secondOven=Staff(Kind.Bakery,Work.Processing,Good.Bread,-3,-8);
        var bakery=Staff(Kind.Bakery,Work.Processing,Good.Bread,1,-7);
        var smith=Staff(Kind.Blacksmith,Work.Fire,Good.None,-7,-7);
        var joiner=Staff(Kind.Carpenter,Work.Joinery,Good.None,-6,0);
        t.Sites[1].Stores[(int)Good.Flour]=1;
        t.Sites[2].Stores[(int)Good.Flour]=1;
        smith.Metal=MetalLoad.Charge;
        joiner.Cargo=Good.Plank;
        Check(!Town.SupportsAdapter(Kind.Cottage) && !t.ChangeMotor(t.Sites[3],false),"No unsupported or stacked drive");
        t.Tick(.05f);
        Check(secondOven.Timer==22 && bakery.Timer==22 && smith.Timer==23 && joiner.Timer==23 &&
            boiler.Fuel==Town.LogEnergy-20,"Two ordinary drives");
        Check(t.AddTwin(boiler),"Increase capacity");
        t.Tick(.05f);
        Check(secondOven.Timer==20 && bakery.Timer==20 && smith.Timer==21 && joiner.Timer==21 &&
            boiler.Fuel==Town.LogEnergy-60,"Four simultaneous drives, same energy per log");
        joiner.X++;
        smith.Metal=MetalLoad.None;
        Check(!t.AdapterRunning(t.Sites[3]) && !t.AdapterRunning(t.Sites[4]),"Travel and collection need no power");
        joiner.X--;
        smith.Metal=MetalLoad.Charge;
        t.SuspendMachine(boiler);
        t.Tick(.05f);
        Check(secondOven.Timer==19 && bakery.Timer==19 && smith.Timer==20 && joiner.Timer==20 &&
            boiler.Fuel==Town.LogEnergy-60,"Four manual fallbacks");
    }

    static void SteamValley()
    {
        var t=Town.NewValley(0,Valley.Meadow,Difficulty.Easy);
        t.DayTick=Town.DaySeconds*20/4;
        t.SetPlanning(false);
        t.ReleaseControl();
        t.SetStock(Good.Plank,19);
        t.SetStock(Good.Log,12);
        t.CopperIngots=1;
        t.Wire=6;
        t.Gears=8;
        YardMachine Build(Machine k,int x,int z)
        {
            Check(t.ChangeMachine(k,x,z,false),k+" "+t.MachineIssue(k,x,z,false));
            return t.MachineAt(x,z);
        }
        void Fit(Kind kind,int x,int z)
        {
            Check(t.CanPlace(kind,x,z),"Place "+kind);
            var s=new Site{Kind=kind,X=x,Z=z,Complete=true};
            t.RegisterSite(s);
            Check(t.ChangeAdapter(s,false),"Fit "+kind);
        }
        var b=Build(Machine.Boiler,-8,-8);
        Check(t.OrderMachine(b),"Order boiler logs");
        Wait(t,()=>b.Logs==2);
        Build(Machine.Engine,-4,-8);
        Check(t.ChangePole(-6,-4,false),"Place pole");
        var d=Build(Machine.Dynamo,-8,-4);
        var shop=Build(Machine.Workshop,-8,-1);
        Check(t.OrderMachine(shop,HandBatch.Wire),"Order wire");
        Wait(t,()=>t.SteamRunning(d));
        t=Copy(t);
        Check(SettlementCheckpoint.Accepts(t,true),"Restore generating power");
        Wait(t,()=>t.Machines[3].Batch==HandBatch.None);
        Check(t.CopperIngots==0 && t.Wire==7,"Correct wire balance");
        Fit(Kind.Sawmill,1,-8);
        Fit(Kind.Quarry,-4,-5);
        Wait(t,()=>t.SteamRunning(t.Machines[1]));
        t=Copy(t);
        Check(SettlementCheckpoint.Accepts(t,true) && t.Sites.Count(s=>s.Adapter)==2 &&
            t.SteamRunning(t.Machines[1]),"Restore active adapters and steam");
    }

    static void Steam()
    {
        var t=Place(Machine.Boiler);
        var b=t.Machines[0];
        var d=new YardMachine{Kind=Machine.Dynamo,X=b.X+6,Z=b.Z};
        Check(t.BoilerFor(d)==b,"Preview steam reach");
        d.X++;
        Check(t.BoilerFor(d)==null,"Beyond pipe range");
        var p=(from x in Enumerable.Range(b.X-4,9) from z in Enumerable.Range(b.Z-4,9)
            where t.MachineGround(Machine.Dynamo,x,z) && t.PoleGround(x-1,z)
            select (x,z)).First();
        Check(t.ChangeMachine(Machine.Dynamo,p.x,p.z,false) && t.Wire==0,"Build dynamo");
        d=t.Machines[1];
        Check(!t.OrderMachine(d),"Only boilers and log generators take logs");
        d.Logs=1;
        Check(!t.ValidMachines(),"Invalid converter stock");
        d.Logs=0;
        b.Logs=1;
        t.Poles.Add(new Pole(d.X-1,d.Z));
        Check(!t.SteamRunning(d) && b.Fuel==0 && b.Logs==1,"No idle burn");
        t=Copy(t);
        b=t.Machines[0]; d=t.Machines[1];
        Check(t.BoilerFor(d)==b && b.Logs==1,"Restore steam connection and stock");
        b.Fuel=7;
        int stock=t.Available(Good.Log);
        Check(t.ChangeMachine(b.Kind,b.X,b.Z,true) && t.Available(Good.Log)==stock+1 &&
            t.BoilerFor(d)==null,"Recover only unburned logs, disconnect steam");

        t=new Town{DayTick=1200,Gears=2};
        t.Poles.Add(new Pole(5,0));
        b=new YardMachine{Kind=Machine.Boiler,X=0,Z=-5,Logs=1};
        d=new YardMachine{Kind=Machine.Dynamo,X=4,Z=-4};
        var engine=new YardMachine{Kind=Machine.Engine,X=-4,Z=-4};
        t.Machines.AddRange(new[]{b,d,engine});
        Site Staff(Kind kind,int x,int z,int index,bool motor)
        {
            var s=new Site{Kind=kind,X=x,Z=z,Complete=true,Motor=motor};
            t.RegisterSite(s);
            if(!motor) Check(t.ChangeAdapter(s,false) && !t.ChangeAdapter(s,false),"Fit once");
            var w=t.Workers[index];
            w.SiteIndex=t.Sites.IndexOf(s);
            w.Task=Work.Processing;
            w.Product=kind==Kind.Quarry ? Good.Stone : Good.Plank;
            w.Timer=30;
            if(w.Product==Good.Plank) { w.SawBoost=2; s.Stores[(int)Good.Log]=1; }
            return s;
        }
        var saw=Staff(Kind.Sawmill,-5,0,0,false);
        var pit=Staff(Kind.Quarry,-4,4,1,false);
        var mill=Staff(Kind.Sawmill,5,3,2,true);
        Check(!t.ChangeMotor(saw,false) && !t.Demolish(1) && t.Gears==0,"Drives are exclusive and recoverable");
        Check(t.EngineFor(pit)==null && t.EngineFor(saw)==engine,"Nearest mechanical input");
        Check(t.SteamRunning(b) && t.SteamRunning(d) && t.AdapterRunning(saw) && t.MotorSpeed(saw)==2 && t.PowerAt(5,0)==(10,10,10)
            && b.Logs==1 && b.Fuel==0,"Preview shared output without spending");
        t.Tick(.05f);
        Check(t.Workers[0].Timer==28 && t.Workers[1].Timer==29 && t.Workers[2].Timer==28 &&
            b.Logs==0 && b.Fuel==Town.LogEnergy-20,"One log powers both local work and grid");
        t.Machines.Add(new YardMachine{Kind=Machine.Engine,X=-3,Z=0});
        Check(t.AdapterRunning(pit) && !t.SteamRunning(d),"Finite supply prioritises mechanical work");
        t.Tick(.05f);
        Check(t.Workers[1].Timer==27 && t.Workers[2].Timer==27,"Only powered quarry gains a tick");
        int fuel=b.Fuel;
        t.SuspendMachine(b);
        t.Tick(.05f);
        Check(t.Workers[0].Timer==25 && t.Workers[1].Timer==26 && b.Fuel==fuel,"Interrupted drives fall back");
        t.SuspendMachine(b);
        t.Poles.Clear();
        Check(t.AdapterRunning(saw) && t.AdapterRunning(pit) && !t.SteamRunning(d),"No grid needed for shafts");
        Wait(t,()=>saw.MadeToday>0 && pit.MadeToday>0);
        Check(t.ChangeAdapter(saw,true) && !t.ChangeAdapter(saw,true) && t.Gears==1,"Recover one gear");
        pit.Motor=true;
        Check(!t.ValidPower(),"Reject conflicting drives");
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
        ProtectedFuel(Machine.Generator);
        ProtectedFuel(Machine.Boiler);
        Workshop(false);
        Workshop(true);
        Fuel(Machine.Generator);
        Fuel(Machine.Boiler);
        TwinBoiler();
        WorkshopDrives();
        SteamValley();
        Steam();
        Console.WriteLine("Passed utility yard costs, staffing and physical deliveries.");
    }
}
