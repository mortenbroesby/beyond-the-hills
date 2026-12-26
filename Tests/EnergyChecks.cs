using System;
using Hills;

static class EnergyChecks
{
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }

    public static void Run()
    {
        var night=new Town { DayTick=0 };
        night.Poles.Add(new Pole(0,0));
        night.Turbines.Add(new Pole(0,1));
        var empty=new YardMachine{Kind=Machine.Generator,X=1,Z=1};
        var idle=new YardMachine{Kind=Machine.Factory,X=-2,Z=-2,Ticks=40};
        night.Machines.AddRange(new[]{empty,idle});
        night.SetStock(Good.Log,4);
        Check(night.Hour==3 && night.WindPower==0,"Calm before dawn");
        night.Tick(1);
        Check(idle.Ticks==40 && empty.Fuel==0 && night.Available(Good.Log)==4,"No implicit fuel at night");

        // Hold the two cutting loads constant to meter exactly six game hours.
        var t=new Town();
        t.Poles.Add(new Pole(0,0));
        var bank=new YardMachine{Kind=Machine.Battery,X=1,Z=1,Charge=Town.BankCapacity};
        var backup=new YardMachine{Kind=Machine.Generator,X=2,Z=1,Logs=1};
        var a=new YardMachine{Kind=Machine.Factory,X=1,Z=-2,Ticks=40};
        var b=new YardMachine{Kind=Machine.Factory,X=-3,Z=0,Ticks=40};
        t.Machines.AddRange(new[]{bank,a,b,backup});
        for(int i=0;i<100;i++)
            Check(t.PowerAt(0,0).Used==20 && t.StorageAt(1,1).Hours==6,"Constant two-motor estimate");
        Check(bank.Charge==Town.BankCapacity && backup.Logs==1,"Meters spent energy");
        for(int i=0;i<6*Town.PowerHour;i++)
        {
            t.AllocatePower(true);
            Check(t.MachinePowered(a) && t.MachinePowered(b),"Battery supply dropped");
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
        Check(!t.MachinePowered(a) && bank.Charge==Town.BankCapacity,"Disconnected");
        t.Poles.AddRange(new[]{new Pole(1,6),new Pole(1,-6)});
        t.Turbines.Clear();
        t.AllocatePower(true);
        Check(!t.MachinePowered(a) && bank.Charge==Town.BankCapacity,"Split");
        t.Poles.Add(new Pole(0,0));
        t.AllocatePower(true);
        Check(t.MachinePowered(a) && bank.Charge==Town.BankCapacity-10,"Reconnection");
        backup.Suspended=true;
        bank.Charge=0;
        t.AllocatePower(true);
        Check(!t.MachinePowered(a) && backup.Fuel==Town.LogEnergy-30,"Suspended generator");
        bank.Charge=Town.BankCapacity;
        b.Suspended=false;
        var small=new YardMachine{Kind=Machine.Battery,X=2,Z=3,Charge=10};
        t.Machines.Add(small);
        t.Machines.Add(new YardMachine{Kind=Machine.Factory,X=2,Z=-3,Ticks=40});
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
