using System;
using Hills;
using static Hills.SawyerTrial;

static class SawyerChecks
{
    static Town Restore(Town t)
    {
        var copy=BreadRouteChecks.Copy(t);
        RequireSaw(SettlementCheckpoint.Accepts(copy,true),"reload "+copy.DayTick);
        Count(copy);
        return copy;
    }

    public static void Run()
    {
        var start=Start();
        var t=Restore(start);
        var mill=Mill(t);
        RequireSaw(t.ChangeMotor(mill,false),"motor");
        Wait(t,()=>Operator(t)!=null && t.MotorRunning(mill),"staffed");
        var sawyer=Operator(t);
        int face=sawyer.Face;
        int timer=sawyer.Timer;
        t.Tick(.5f);
        RequireSaw(t.SawOperator(mill)==sawyer && sawyer.Timer==timer-20 && !t.ChangeMotor(mill,true),"powered rate");
        Console.WriteLine($"Sawyer {sawyer.Name} face {face} {timer} -> {sawyer.Timer} tick {t.DayTick}");
        timer=sawyer.Timer;
        RequireSaw(t.ChangeTurbine(TowerX,TowerZ,true) && sawyer.Timer==timer,"staffed outage");
        t=Restore(t);
        mill=Mill(t);
        RequireSaw(t.SawOperator(mill)?.Face==face && Operator(t)?.Face==face && Operator(t).Timer==timer && !t.MotorRunning(mill),"unpowered");
        int stop=t.DayTick;
        Wait(t,()=>mill.MadeToday==2,"staffed finish");
        RequireSaw(t.DayTick-stop==timer,"ordinary cut");
        Wait(t,()=>t.Available(Good.Plank)==12,"manual stock");
        t=Restore(start);
        mill=Mill(t);
        RequireSaw(t.ChangeMotor(mill,false) && t.ChangeFeeder(mill,false),"automation");
        int worker=t.Workers.FindIndex(w=>w.Face==face);
        int frame=t.Sites.IndexOf(Frame(t));
        RequireSaw(t.AssignBuilder(1,worker),"assign "+worker);
        t.Suspend(frame);
        Wait(t,()=>mill.FeedTicks==10,"auto cut");
        RequireSaw(t.ChangeTurbine(TowerX,TowerZ,true) && !t.ChangeFeeder(mill,true),"feeder outage");
        t=Restore(t);
        mill=Mill(t);
        Wait(t,()=>t.Workers[worker].SiteIndex==frame && t.Workers[worker].Task==Work.Processing,"builder");
        Wait(t,()=>Frame(t).Complete,"home");
        RequireSaw(t.Workers[worker].Practice[(int)Gear.Hammer]>start.Workers[worker].Practice[(int)Gear.Hammer] &&
            t.Workers[worker].Face==face && mill.FeedTicks==10 && mill.Logs==2 && t.ChangeTurbine(TowerX,TowerZ,false),"restore wind");
        stop=t.DayTick;
        Wait(t,()=>mill.ReadyCount==2,"feeder finish");
        RequireSaw(t.DayTick-stop==30 && !t.ChangeFeeder(mill,true) && t.ChangeTurbine(TowerX,TowerZ,true),"unplug");
        Wait(t,()=>t.Carried(Good.Plank)>0,"hauler");
        t=Restore(t);
        mill=Mill(t);
        Wait(t,()=>t.Available(Good.Plank)==10,"collect");
        RequireSaw(t.ChangeFeeder(mill,true) && !t.ChangeFeeder(mill,true) &&
            t.ChangeMotor(mill,true) && !t.ChangeMotor(mill,true),"refund");
        Wait(t,()=>Operator(t)!=null,"manual");
        RequireSaw(t.SawOperator(mill)==Operator(t) && t.MotorSpeed(mill)==1,"manual drive");
        Wait(t,()=>t.Available(Good.Plank)==12,"last board");
        Restore(t);
        Console.WriteLine("Passed staffed motor, builder reassignment, feeder outage, hauling and manual recovery.");
    }
}
