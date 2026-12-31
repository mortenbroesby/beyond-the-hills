using System;
using Hills;

namespace Hills
{
    public partial class Town
    {
        // Fix dispatch and power supply, then exercise the real worker transitions.
        internal void AssignBuilder(int index,Worker builder) =>
            Assign(index,DispatchRoster(),search:false,helper:builder);

        internal void FixedShift(Worker motor)
        {
            driven??=new();
            driven.Clear();
            if(motor!=null) driven.Add(motor);
            DayTick++;
            var changes=new TickChanges();
            StepWorkers(0,0,ref changes);
        }
    }
}

static class ForecastChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    internal static void Run()
    {
        var t=BreadRouteChecks.LateFlour(out _);
        var crew=new BatchCrew(t.Workers[0],t.Workers[1],t.Workers[0]);
        var near=t.ForecastBread(1,2,crew,Town.SupperTick);
        var far=t.ForecastBread(1,3,crew,Town.SupperTick);
        Check(near.Input<far.Input && near.First>far.First && near.Units==0 && far.Units==2,"Compare full routes");
        Observe(2,3010);
        Observe(3,3010);
        for(int tick=3399;tick<=3401;tick++) Check(Observe(3,3009+tick-far.First)==tick,"Exact boundary");
        Capacity(t,crew,far);
        var hand=Timber(false,false,600);
        var motor=Timber(true,false,600);
        var cart=Timber(false,true,600);
        var equipped=Timber(false,false,600,true);
        Check(hand.First==equipped.First+Worker.PickupDuration,"Last plank tool pickup");
        var earlier=Timber(true,false,0);
        Check(hand.Finish>motor.Finish && hand.First==motor.First && motor.First>earlier.First,"Builder release dominates");
        Check(cart.Load==2 && hand.Load==1 && cart.First==hand.First,"A second log is not a second batch");
    }

    static int Observe(int oven,int start)
    {
        var t=BreadRouteChecks.LateFlour(out _);
        t.HaulPriority=oven;
        t.DayTick=start+1; // Query at the first dispatch point.
        var carrier=t.Workers[0];
        var baker=t.Workers[1];
        var f=t.ForecastBread(1,oven,new BatchCrew(carrier,baker,carrier),Town.SupperTick);
        t.DayTick=start;
        Check(f.Status==BatchStatus.Conditional,"Fixed crew");
        void At(int tick)
        {
            while(t.DayTick<tick) t.Tick(.05f);
        }
        At(f.Pickup);
        Check(carrier.Cargo==Good.Flour,"Flour pickup");
        At(f.Input);
        Check(baker.Task==Work.Out,"Dispatch at oven input");
        At(f.Finish-1);
        Check(baker.Timer==1,"Final oven tick");
        At(f.First-1);
        Check(baker.Cargo==Good.Bread,"First still carried");
        At(f.First);
        Check(baker.Cargo==Good.None,"First unloaded");
        At(f.Last-1);
        Check(carrier.Cargo==Good.Bread,"Second still carried");
        At(f.Last);
        Check(carrier.Cargo==Good.None,"Second unloaded");
        At(Town.SupperTick);
        Console.WriteLine($"Oven {oven} input {f.Input}, baked {f.Finish}, home {f.First}/{f.Last}, served {t.LastSupper}");
        Check(t.LastSupper==4+2*f.Units,"Supper precedes same-step receipt");
        return f.First;
    }

    static void Capacity(Town t,BatchCrew crew,BatchForecast first)
    {
        BatchForecast Offer(BatchCrew c) => t.ForecastBread(1,3,c,Town.SupperTick);
        var lone=Offer(new BatchCrew(crew.Carrier,crew.Carrier));
        Check(lone.Last>first.Last && lone.Units<first.Units,"One worker returns before reassignment");
        Check(Offer(default).Status==BatchStatus.Unknown,"Absent baker");
        var queued=Offer(new BatchCrew(crew.Carrier,crew.Operator,crew.Helper,first.Input+20));
        Check(queued.First==first.First+20 && queued.Limit==BatchLimit.Crew,"Baker release");
        var oven=t.Sites[3];
        oven.Suspended=true;
        Check(Offer(crew).Status==BatchStatus.Blocked,"Suspended");
        oven.Suspended=false;
        oven.Ready=Good.Bread;
        oven.ReadyCount=1;
        Check(Offer(crew).Status==BatchStatus.Blocked,"Occupied rack");
        oven.Ready=Good.None;
        oven.ReadyCount=0;
        t.Knowledge[(int)Study.BatchBaking]=true;
        oven.NextBreadBonus=true;
        var extra=Offer(crew);
        Check(extra.Yield==3 && extra.Units==2 && oven.NextBreadBonus,"Extra loaf too late, bonus untouched");
        t.Sites.Add(new Site {Kind=Kind.Cottage,X=-4,Z=-5,Complete=true});
        t.FillHomes();
        Check(t.WorkSaving(crew.Operator)>0 && Offer(crew).Finish<extra.Finish,"Work benefits");
        t.Sites.Add(new Site {Kind=Kind.Windmill,X=0,Z=-6,Complete=true,Ready=Good.Flour,ReadyCount=1});
        var shared=t.ForecastBread(5,2,crew,Town.SupperTick);
        var others=new BatchCrew(t.Workers[2],t.Workers[3]);
        Check(shared.Status==BatchStatus.Conditional && !shared.IndependentOf(first) &&
            t.ForecastBread(5,2,others,Town.SupperTick).IndependentOf(first) &&
            !t.ForecastBread(1,2,others,Town.SupperTick).IndependentOf(first),"Parallel lines require separate crew and flour");
        var full=BreadRouteChecks.Copy(t);
        full.SetStock(Good.Bread,full.Available(Good.Bread)+full.SpaceFor(Good.Bread));
        var noRoom=full.ForecastBread(1,3,new BatchCrew(full.Workers[0],full.Workers[1]),Town.SupperTick);
        Check(noRoom.Status==BatchStatus.Blocked && noRoom.Limit==BatchLimit.Storage,"No space in Hall");
        oven.X=12;
        oven.Z=4;
        t.MapRevision++;
        var detour=Offer(crew);
        t.Bridges[0]=5;
        t.MapRevision++;
        var direct=Offer(crew);
        Check(direct.Status==BatchStatus.Conditional && direct.First<detour.First,"Bridge detour");
        t.Bridges.Clear();
        t.MapRevision++;
        Check(Offer(crew).Limit==BatchLimit.Route,"Crossing removed after selection");
    }

    static BatchForecast Timber(bool powered,bool cart,int release,bool equipped=false)
    {
        var t=new Town();
        t.SetStock(Good.Plank,0);
        var shed=new Site { Kind=Kind.Woodcutter,X=-5,Z=-5,Complete=true };
        shed.Stores[(int)Good.Log]=2;
        var mill=new Site { Kind=Kind.Sawmill,X=0,Z=-9,Complete=true };
        var site=new Site { Kind=Kind.Cottage,X=5,Z=-5 };
        t.Sites.AddRange(new[]{shed,mill,site});
        t.Knowledge[(int)Study.Handcarts]=cart;
        t.Turbines.Add(new Pole(-10,-10));
        var carrier=t.Workers[0];
        var sawyer=t.Workers[1];
        var builder=t.Workers[2];
        if(equipped) { builder.Slots[0]=new PackSlot {Tool=Gear.Hammer,Count=1}; builder.Equipped=0; }
        var crew=new BatchCrew(carrier,sawyer,builder,helperReady:release);
        BatchForecast Offer(BatchDrive drive,int deadline=800) => t.ForecastPlank(1,2,3,crew,deadline,drive);
        Check(Offer(BatchDrive.Uncertain).Status==BatchStatus.Unknown,"Power interruption");
        var f=Offer(powered ? BatchDrive.Motor : BatchDrive.Hand);
        Check(f.Status==BatchStatus.Conditional && f.Units==1,"One requested plank");
        var tight=Offer(powered ? BatchDrive.Motor : BatchDrive.Hand,680);
        carrier.Task=Work.FetchLog;
        carrier.SiteIndex=2;
        carrier.PickupX=shed.X;
        carrier.PickupZ=shed.Z;
        void Until(Func<bool> done)
        {
            while(!done() && t.DayTick<900) t.FixedShift(powered ? sawyer : null);
            Check(done(),"Timber timeout");
        }
        Until(()=>carrier.Task==Work.HaulLog);
        Check(t.DayTick==f.Pickup && carrier.LoadCount==f.Load,"Rack pickup");
        Until(()=>mill.Logs>0);
        Check(t.DayTick==f.Input,"Mill input");
        sawyer.Task=Work.Out;
        sawyer.SiteIndex=2;
        sawyer.Product=Good.Plank;
        Until(()=>sawyer.Cargo==Good.Plank);
        Check(t.DayTick==f.Finish && mill.ReadyCount+1==f.Yield,"Saw finish");
        Until(()=>t.Available(Good.Plank)>0 && t.DayTick>=release);
        t.AssignBuilder(3,builder);
        Check(builder.Cargo==Good.Plank && builder.BorrowedHammer!=equipped,"Real builder assignment");
        Until(()=>site.Planks==1);
        Check(t.DayTick==f.First && tight.Units==(t.DayTick<680 ? 1 : 0),
            $"Construction handoff expected {f.First}, observed {t.DayTick}");
        Console.WriteLine($"Motor {powered} cart {cart} saw {f.Finish} site {f.First}");
        return f;
    }
}
