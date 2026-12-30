using System;
using System.Linq;
using Hills;

static class FeederChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Mill feeder: "+detail);
    }

    static void Until(Town t,Func<bool> done)
    {
        for(int i=0;i<1500 && !done();i++) t.Tick(.05f);
        Check(done(),t.Sites[1].Status);
    }

    static Town Mill()
    {
        var t=new Town { DayTick=1200, Gears=3,Wire=2,BrassIngots=1 };
        var s=new Site { Kind=Kind.Sawmill,Complete=true,X=-4,Z=0 };
        t.RegisterSite(s);
        Check(!t.ChangeFeeder(s,false) && t.ChangeMotor(s,false),"motor first");
        Check(t.ChangeFeeder(s,false) && t.Gears==0 && t.Wire==0 && t.BrassIngots==0,"upgrade consumes parts once");
        Check(!t.ChangeMotor(s,true) && !t.ChangeFeeder(s,false),"retain motor");
        return t;
    }

    static void Cutting()
    {
        var t=Mill();
        var s=t.Sites[1];
        t.SetHaulers(0);
        s.Stores[(int)Good.Log]=2;
        t.Tick(.5f);
        Check(s.FeedTicks==0 && s.Logs==2 && t.NeedsFeederPower(s),"idle without power");
        Check(Town.StopAt(s)==WorkshopStop.Blocked,"signal outage");
        var pole=new Pole(-4,-2);
        t.Poles.Add(pole);
        t.Turbines.Add(new Pole(-3,-4));
        t.Tick(.5f);
        Check(s.FeedTicks==10 && !t.ChangeFeeder(s,true) && s.Logs==2,"begin powered cut");
        Check(Town.StopAt(s)==WorkshopStop.None,"clear when powered");
        var paused=BreadRouteChecks.Copy(t);
        paused.Suspend(1);
        paused.Tick(.05f);
        Check(Town.StopAt(paused.Sites[1])==WorkshopStop.Suspended,"manual pause");
        paused.Suspend(1);
        Check(Town.StopAt(paused.Sites[1])==WorkshopStop.None,"resume before next dispatch");
        t.Poles.Clear();
        t.Tick(.5f);
        Check(s.FeedTicks==10 && t.ValidMachines(),"keep work during outage");
        t=BreadRouteChecks.Copy(t);
        s=t.Sites[1];
        Check(Town.StopAt(s)==WorkshopStop.Blocked,"restore outage");
        t.Poles.Add(pole);
        t.Tick(1.5f);
        Check(s.FeedTicks==0 && s.Logs==1 && s.ReadyCount==2 && s.MadeToday==2 &&
            t.Flow(0,Good.Plank).Made==2 && t.Flow(0,Good.Log).Used==1,"one log to two boards");
        t.Tick(3);
        Check(s.ReadyCount==2 && !t.NeedsFeederPower(s) && !t.Workers.Any(w=>w.SiteIndex==1),"wait for pickup");
        int stock=t.Available(Good.Plank);
        t.SetHaulers(1);
        Until(t,()=>t.Carried(Good.Plank)>0);
        Check(t.ValidHauling() && t.ValidMachines(),"delivery remains recoverable");
        t.Poles.Clear();
        Until(t,()=>t.Available(Good.Plank)==stock+2);
        Check(s.ReadyCount==0 && t.ChangeFeeder(s,true) && !t.ChangeFeeder(s,true) &&
            t.Gears==2 && t.BrassIngots==1 && t.Wire==1 && s.Logs==1,"idle disassembly once");
    }

    static void Deliveries()
    {
        var t=Mill();
        var mill=t.Sites[1];
        var rack=new Site { Kind=Kind.Woodcutter,X=-7,Z=4,Complete=true };
        t.RegisterSite(rack);
        t.Trees.Clear();
        rack.Stores[(int)Good.Log]=7;
        t.Knowledge[(int)Study.Practice]=true;
        t.Knowledge[(int)Study.Handcarts]=true;
        t.SetHaulers(2);
        t.Tick(.1f);
        Check(t.Workers.Count(w=>w.Task==Work.FetchLog)==1 && t.ValidMachines(),"reserve one pickup per mill");
        Check(t.CanCartToMill(rack,1),"second log fits alongside the booking");
        Until(t,()=>mill.Logs==4);
        Until(t,()=>t.Workers.Any(w=>w.Task==Work.FetchLog));
        Check(rack.Logs>1 && !t.CanCartToMill(rack,1),"approach on foot for the last mill slot");
        Until(t,()=>t.Carried(Good.Log)>0);
        Check(t.Carried(Good.Log)==1,"one space left for last cart");
        t=BreadRouteChecks.Copy(t);
        mill=t.Sites[1];
        Check(t.ValidHauling() && t.ValidMachines(),"restore inbound delivery");
        mill.Stores[(int)Good.Log]++;
        Check(!t.ValidMachines(),"reject overbooked rack");
        mill.Stores[(int)Good.Log]--;
        Until(t,()=>mill.Logs==5);
        t.Tick(3);
        Check(mill.Logs==t.MillCapacity && t.Inventory(Good.Log)==7 && t.Sites[2].Logs==2,
            "four spares plus the log waiting to cut");
        Check(!t.Workers.Any(w=>w.SiteIndex==1),"no operator without power");
        mill.FeedTicks=1;
        Check(t.ValidMachines(),"paused cut");
        mill.FeedTicks=Town.FeedDuration;
        Check(!t.ValidMachines(),"reject overrun");
        mill.FeedTicks=0;
        mill.Motor=false;
        Check(!t.ValidMachines(),"reject missing motor");
        mill.Motor=true;
        t.BrassIngots=int.MaxValue;
        Check(!t.ValidMachines() && !t.ChangeFeeder(mill,true),"no lost refund");
    }

    static void HallSupply()
    {
        var t=Mill();
        var mill=t.Sites[1];
        t.RegisterSite(new Site {Kind=Kind.Cottage,X=4,Z=4,Complete=true});
        t.FillHomes();
        t.Day=42;
        t.HeatingTrial=true;
        t.ShortFirstYear=false;
        int reserve=t.HeatTarget;
        t.SetStock(Good.Log,reserve);
        t.Tick(1);
        Check(reserve>0 && mill.Logs==0 && t.Carried(Good.Log)==0,"keep winter stock");
        t.SetStock(Good.Log,reserve+1);
        Until(t,()=>t.Carried(Good.Log)>0);
        Check(t.Available(Good.Log)==reserve && mill.Logs==0,"hall delivery in transit");
        t.Suspend(1);
        Until(t,()=>t.Available(Good.Log)==reserve+1);
        Check(mill.Logs==0 && t.ValidHauling(),"interrupted trip returned once");
        t.Suspend(1);
        Until(t,()=>mill.Logs==1);
        Check(t.Available(Good.Log)==reserve,"deliver only surplus");
    }

    static void Checkpoint()
    {
        var t=Town.NewVillage(9,Difficulty.Easy);
        t.Trees.Clear();
        Check(t.Place(Kind.Sawmill,0,-6),"place mill");
        var mill=t.Sites[1];
        mill.Complete=true;
        mill.Furnish();
        mill.Motor=mill.Feeder=true;
        mill.Stores[(int)Good.Log]=1;
        mill.FeedTicks=12;
        t=BreadRouteChecks.Copy(t);
        Check(SettlementCheckpoint.Accepts(t,true),"restore interrupted cut");
        mill=t.Sites[1];
        mill.Stores[(int)Good.Log]=0;
        Check(!SettlementCheckpoint.Accepts(t,true),"reject missing cutting log");
        mill.FeedTicks=0;
        mill.Ready=Good.Plank;
        mill.ReadyCount=2;
        Check(SettlementCheckpoint.Accepts(t,true),"full board rack");
        mill.ReadyCount++;
        Check(!SettlementCheckpoint.Accepts(t,true),"excess boards");
        mill.ReadyCount=2;
        t.Tick(.05f);
        Check(t.Workers.Count(w=>w.Task==Work.Out && w.Product==Good.Plank)==1 &&
            SettlementCheckpoint.Accepts(BreadRouteChecks.Copy(t),true),"save a booked board pickup");
        int stock=t.Available(Good.Plank);
        t.SetStock(Good.Plank,stock+t.SpaceFor(Good.Plank));
        t.Tick(5);
        Check(mill.ReadyCount==2 && t.Carried(Good.Plank)==0,"recheck storage before loading");
        t.SetStock(Good.Plank,stock);
        Until(t,()=>t.Carried(Good.Plank)>0);
        t.SetStock(Good.Plank,stock+t.SpaceFor(Good.Plank));
        t.Tick(5);
        Check(t.Carried(Good.Plank)==1 && mill.ReadyCount==1 && t.Overflow==0,"retain the load while stores are full");
        t.SetStock(Good.Plank,stock);
        Until(t,()=>t.Available(Good.Plank)==stock+2);
    }

    static void Manual()
    {
        var t=Mill();
        var mill=t.Sites[1];
        var rack=new Site { Kind=Kind.Woodcutter,X=-7,Z=4,Complete=true };
        t.RegisterSite(rack);
        rack.Stores[(int)Good.Log]=2;
        t.Trees.Clear();
        Check(t.TakeControl(0),"control mill visitor");
        var visitor=t.Workers[0];
        visitor.X=mill.GateX;
        visitor.Z=mill.GateZ;
        Check(visitor.Add(Good.Log,5),"pack five logs");
        t.Tick(.05f);
        Check(t.Workers.Any(w=>w.Task==Work.FetchLog),"hauler booked first");
        for(int i=0;i<4;i++) Check(t.DeliverLog(mill),"spare space");
        Check(!t.DeliverLog(mill) && visitor.Count(Good.Log)==1,"reserve the last slot");
        Until(t,()=>mill.Logs==5);
        Check(!t.CanDeliverLog(mill) && t.ValidMachines(),"five real positions");
    }

    public static void Run()
    {
        Manual();
        Checkpoint();
        Deliveries();
        HallSupply();
        Cutting();
        Console.WriteLine("Passed automatic sawmill supply, cutting, recovery and delivery.");
    }
}
