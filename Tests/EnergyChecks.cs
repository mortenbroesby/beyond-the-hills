using System;
using Hills;

static class EnergyChecks
{
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }

    static Site Load(Town t,int x,int z)
    {
        var mill=new Site{Kind=Kind.Sawmill,Complete=true,Motor=true,Feeder=true,X=x,Z=z,FeedTicks=1};
        mill.Stores[(int)Good.Log]=1;
        t.RegisterSite(mill);
        return mill;
    }

    static void Protect()
    {
        var t=new Town();
        t.Poles.Add(new Pole(0,0));
        var bank=new YardMachine{Kind=Machine.Battery,X=1,Z=1,Charge=Town.BankReserve+10,Protected=true};
        var shop=new YardMachine{Kind=Machine.Workshop,X=-2,Z=-2,Ticks=20};
        t.Machines.AddRange(new[]{bank,shop});
        var engineer=t.Workers[0];
        engineer.Task=Work.Engineer;
        engineer.YardX=shop.X;
        engineer.YardZ=shop.Z;
        Check(t.BatteryFlow(bank)==-10 && t.StorageAt(1,1).Hours==1f/Town.PowerHour,"Time to protected limit");
        t.AllocatePower(true);
        Check(bank.Charge==Town.BankReserve && !t.MachineRunning(shop) && t.BatteryFlow(bank)==0,"Protect the last quarter");
        var mill=Load(t,2,1);
        t.AllocatePower(true);
        Check(t.FeederPowered(mill) && !t.MachinePowered(shop) && bank.Charge==Town.BankReserve-10,"Reserve belongs to feeder");
        bank.Protected=false;
        Check(t.MachineRunning(shop) && t.BatteryFlow(bank)==-20,"Release reserve");
        bank.Protected=true;
        var extra=new YardMachine{Kind=Machine.Battery,X=1,Z=2,Charge=20};
        t.Machines.Add(extra);
        Check(t.MachineRunning(shop) && t.StorageAt(1,1).Hours==2f/Town.PowerHour,"Shared load and protected energy");
        t.AllocatePower(true);
        Check(extra.Charge==10 && bank.Charge==Town.BankReserve-20,"Mixed bank draw");
        t.Poles.Clear();
        Check(t.BatteryFlow(bank)==0 && !t.MachineRunning(shop),"Disconnected flow");
    }

    static void Blocks()
    {
        var t=new Town {Wire=8,DayTick=1200};
        t.SetStock(Good.Plank,14);
        t.SetStock(Good.Zinc,6);
        t.Poles.Add(new Pole(-4,2));
        Check(t.ChangeMachine(Machine.Battery,-4,0,false) && t.ChangeMachine(Machine.Battery,-5,0,false),"Place two adjacent banks");
        var bank=t.Machines[0];
        var next=t.Machines[1];
        Check(t.LinkedCells(bank,-1,0)==1 && t.LinkedCells(bank,0,1)==0,"Neighbour rail");
        bank.Charge=100;
        Check(t.StackCell(bank) && t.StackCell(bank) && !t.StackCell(bank) &&
            bank.Charge==100 && bank.Capacity==3*Town.BankCapacity && t.Wire==4 &&
            t.Available(Good.Plank)==10 && t.Available(Good.Zinc)==2,"Three paid layers");
        Check(t.StackCell(next) && t.LinkedCells(bank,-1,0)==2 && t.ValidMachines(),"Joining levels");
        t.Turbines.AddRange(new[]{new Pole(-2,1),new Pole(-3,1),new Pole(-1,1)});
        Check(t.BatteryFlow(bank)==60,"Charging at three times the cell rate");
        t.Turbines.Clear();
        for(int i=0;i<4;i++) Load(t,-3,i);
        Check(t.BatteryFlow(bank)==-40,"Supply four simultaneous feeders");
        bank.Charge=2*Town.BankCapacity+1;
        Check(!t.ChangeMachine(Machine.Battery,-4,0,true),"Cannot discard charge");
        bank.Charge--;
        Check(t.ChangeMachine(Machine.Battery,-4,0,true) && bank.Cells==2 && bank.Capacity==bank.Charge &&
            t.Wire==4 && t.Available(Good.Plank)==10 && t.Available(Good.Zinc)==2,"Return exactly one empty cell");
        bank.Cells=4;
        Check(!t.ValidMachines(),"Invalid tower");
        bank.Cells=2;
        t.Poles.Clear();
        t.Poles.AddRange(new[]{new Pole(-9,0),new Pole(0,0)});
        Check(t.LinkedCells(bank,-1,0)==0,"Never bridge split grids");
    }

    static void RiverOnly()
    {
        var t=Town.ElectricVillage();
        t.Turbines.Clear();
        t.Machines.Clear();
        var feeder=t.Sites.Find(s=>s.Feeder);
        Check(t.MotorRunning(feeder),"River-only feeder drive");
        var mill=t.Sites.Find(s=>s.Motor && !s.Feeder);
        int index=t.Sites.IndexOf(mill);
        for(int tick=0;tick<1200;tick++)
        {
            t.Tick(.05f);
            var worker=t.Workers.Find(w=>w.SiteIndex==index && w.Task==Work.Processing && w.Timer>6);
            if(worker==null) continue;
            int before=worker.Timer;
            t.Tick(.1f);
            Check(t.MotorRunning(mill) && worker.Timer==before-2-worker.SawBoost,"River-only staffed speed");
            return;
        }
        throw new Exception("No staffed cutting under river power");
    }

    static void DistrictChecks()
    {
        var t=new Town();
        Check(!t.District,"No trial in ordinary play");
        Site Add(Kind k,int x)
        {
            var s=new Site { Kind=k,X=x,Z=1,Complete=true };
            t.RegisterSite(s);
            return s;
        }
        var wheel=Add(Kind.Sawmill,0);
        wheel.Suspended=true;
        var home=Add(Kind.FamilyCottage,1);
        t.Poles.Add(new Pole(0,0));
        t.StartDistrict(wheel,Add(Kind.Windmill,2),Add(Kind.Bakery,3),Add(Kind.Warehouse,4));
        t.DayTick=0;
        var flow=t.PowerAt(0,0);
        Check(flow.Generation==20 && t.ColdRunning && t.LampLit(0,0) && t.LampLit(1,1),"River supplies a calm night");
        t.Poles.Clear();
        for(int i=0;i<Town.PowerHour;i++) t.AllocatePower(true);
        Check(!t.ColdRunning && !t.LampLit(0,0) && t.ChillTicks==Town.PowerHour,"Insulated hold during outage");
        t.Poles.Add(new Pole(0,0));
        for(int i=0;i<20;i++) t.ReadPowerState();
        Check(t.ChillTicks==Town.PowerHour,"Read-only meters");
        t.AllocatePower(true);
        Check(t.ChillTicks>Town.PowerHour,"Refrigerate on reconnection");
        var bank=new YardMachine { Kind=Machine.Battery,X=-1,Z=1,Charge=200 };
        t.Machines.Add(bank);
        t.SetBlackout(true);
        t.AllocatePower(true);
        Check(!t.HydroRunning && !t.ColdRunning && bank.Charge==200 && t.LightsOn==0 && t.StorageAt(0,0).Hours==0,"Open breaker isolates storage");
        t.SetBlackout(false);
        Check(t.ColdRunning && t.LightsOn==2,"Reclose breaker");
        t.Machines.Clear();
        t.SetRiver(false);
        for(int i=0;i<3*Town.PowerHour;i++) t.AllocatePower(true);
        Check(t.ChillTicks==0 && !t.ReleaseCatch(),"Expired fish unavailable");
    }

    static void Connections()
    {
        var t=new Town { District=true };
        var bank=new YardMachine { Kind=Machine.Battery, X=6, Protected=true, Charge=Town.BankReserve };
        var engine=new YardMachine { Kind=Machine.Engine, X=-6 };
        var dynamo=new YardMachine { Kind=Machine.Dynamo, Z=6 };
        var boiler=new YardMachine { Kind=Machine.Boiler, Logs=1 };
        t.Machines.AddRange(new[]{bank,engine,dynamo});
        bool Blocked(YardMachine m)=>t.PowerStop(m)==WorkshopStop.Blocked;
        bool Ready(YardMachine m)=>t.PowerStop(m)==WorkshopStop.None;
        Check(Blocked(bank) && Blocked(engine) && Blocked(dynamo),"Isolated machines");
        t.Machines.Add(boiler);
        Check(Ready(engine) && Blocked(dynamo),"Only dynamo needs a pole");
        t.Poles.Add(new Pole(0,0));
        Check(Ready(bank) && Ready(dynamo),"Lead range includes six tiles");
        t.Blackout=true;
        Check(Blocked(bank) && Blocked(dynamo) && Ready(engine),"Mechanical drive independent of grid");
        bank.Suspended=true;
        Check(t.PowerStop(bank)==WorkshopStop.Suspended && bank.Charge==Town.BankReserve,"Keep reserve");
        t.Blackout=false;
        boiler.Suspended=true;
        Check(Blocked(engine) && Blocked(dynamo),"Boiler suspended");
        boiler.Suspended=false;
        boiler.Logs=0;
        Check(Blocked(engine) && Blocked(dynamo),"Empty boiler");
        boiler.Fuel=10;
        Check(Ready(engine) && Ready(dynamo) && boiler.Fuel==10,"Residual heat");
    }

    public static void Run()
    {
        Connections();
        RiverOnly();
        DistrictChecks();
        Blocks();
        Protect();
        var night=new Town { DayTick=0 };
        night.Poles.Add(new Pole(0,0));
        night.Turbines.Add(new Pole(0,1));
        var empty=new YardMachine{Kind=Machine.Generator,X=1,Z=1};
        var idle=Load(night,-2,-2);
        night.Machines.Add(empty);
        night.SetStock(Good.Log,4);
        night.SetHaulers(0);
        Check(night.Hour==3 && night.WindPower==0,"Calm before dawn");
        night.Tick(1);
        Check(idle.FeedTicks==1 && empty.Fuel==0 && night.Available(Good.Log)==4,"No implicit fuel at night");

        // Hold the two cutting loads constant to meter exactly six game hours.
        var t=new Town();
        t.Poles.Add(new Pole(0,0));
        var bank=new YardMachine{Kind=Machine.Battery,X=1,Z=1,Charge=Town.BankCapacity};
        var backup=new YardMachine{Kind=Machine.Generator,X=2,Z=1,Logs=1};
        var a=Load(t,1,-2);
        var b=Load(t,-3,0);
        t.Machines.AddRange(new[]{bank,backup});
        for(int i=0;i<100;i++)
            Check(t.PowerAt(0,0).Used==20 && t.StorageAt(1,1).Hours==6,"Constant two-motor estimate");
        Check(bank.Charge==Town.BankCapacity && backup.Logs==1,"Meters spent energy");
        for(int i=0;i<6*Town.PowerHour;i++)
        {
            t.AllocatePower(true);
            Check(t.FeederPowered(a) && t.FeederPowered(b),"Battery supply dropped");
        }
        Check(bank.Charge==0 && backup.Logs==1 && t.MachineRunning(backup),"Backup order");
        t.AllocatePower(true);
        Check(backup.Fuel==Town.LogEnergy-20 && backup.Logs==0,"One physical log");
        b.Suspended=true;
        t.AllocatePower(true);
        Check(backup.Fuel==Town.LogEnergy-30 && t.PowerAt(0,0).Used==10,"Partial log");
        a.Suspended=true;
        t.AllocatePower(true);
        Check(backup.Fuel==Town.LogEnergy-30,"No idle burn");
        t.DayTick=1200;
        t.Turbines.AddRange(new[]{new Pole(2,-1),new Pole(-2,-1)});
        t.AllocatePower(true);
        Check(bank.Charge==20 && t.StorageAt(1,1).Spilled==20,"Charge rate or curtailment");
        bank.Charge=Town.BankCapacity-10;
        t.AllocatePower(true);
        Check(bank.Charge==Town.BankCapacity && backup.Fuel==Town.LogEnergy-30,"Capacity");
        t.Poles.Clear();
        a.Suspended=false;
        t.AllocatePower(true);
        Check(!t.FeederPowered(a) && bank.Charge==Town.BankCapacity,"Disconnected");
        t.Poles.AddRange(new[]{new Pole(1,6),new Pole(1,-6)});
        t.Turbines.Clear();
        t.AllocatePower(true);
        Check(!t.FeederPowered(a) && bank.Charge==Town.BankCapacity,"Split");
        t.Poles.Add(new Pole(0,0));
        t.AllocatePower(true);
        Check(t.FeederPowered(a) && bank.Charge==Town.BankCapacity-10,"Reconnection");
        backup.Suspended=true;
        bank.Charge=0;
        t.AllocatePower(true);
        Check(!t.FeederPowered(a) && backup.Fuel==Town.LogEnergy-30,"Suspended generator");
        bank.Charge=Town.BankCapacity;
        b.Suspended=false;
        var small=new YardMachine{Kind=Machine.Battery,X=2,Z=3,Charge=10};
        t.Machines.Add(small);
        Load(t,2,-3);
        Check(t.StorageAt(1,1).Hours==1f/Town.PowerHour && t.MachineStatus(bank)=="Discharging","Unequal bank rates");
        t.AllocatePower(true);
        Check(small.Charge==0 && t.StorageAt(1,1).Hours==0,"Reserve outlasted discharge limit");
        foreach(bool accelerated in new[]{true,false})
        {
            var clock=new Town{DayTick=1200};
            clock.Poles.Add(new Pole(0,0));
            clock.Turbines.Add(new Pole(1,0));
            var cell=new YardMachine{Kind=Machine.Battery,X=2,Z=2};
            clock.Machines.Add(cell);
            clock.Tick(0);
            Check(cell.Charge==0 && clock.MachineStatus(cell)=="Charging","Pause");
            if(accelerated) clock.Tick(1);
            else for(int i=0;i<20;i++) clock.Tick(.05f);
            Check(cell.Charge==400,"Charge depends on frame timing");
        }
        Console.WriteLine("Passed six-hour batteries, curtailment, backup fuel and grid isolation.");
    }
}
