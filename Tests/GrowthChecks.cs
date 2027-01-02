using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class GrowthChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    internal static bool PlaceSquare(Town t)
    {
        if(!t.HallReady || t.SquareOpen || t.SparePlanks<1) return false;
        if(t.BuildSquare(0,3)) return true;
        for(int z=-10;z<=10;z++)
            for(int x=-10;x<=5;x++)
                if(t.BuildSquare(x,z)) return true;
        return false;
    }

    static Town Start(bool delegated)
    {
        var t=Town.NewValley(7,mode:Difficulty.Easy);
        t.DayTick=Town.DaySeconds*20/4;
        t.SetPlanning(delegated);
        t.ReleaseControl();
        Check(!t.SetBedGoal(32) && GrowthChecks.PlaceSquare(t),"Square required");
        int sites=t.Sites.Count,stock=t.Available(Good.Plank);
        Check(!t.SetBedGoal(15) && t.SetBedGoal(32) && t.BedGoal==32 &&
            t.Available(Good.Plank)==stock && t.Sites.Count==sites,"Choosing a target spends nothing");
        return t;
    }

    internal static void Inhabited()
    {
        var t=Town.RiverMeadow(9,Difficulty.Normal,true);
        Check(t.SetPlanning(true) && t.TakeControl(t.Player) && !t.StressTest &&
            t.Villagers==6 && t.Beds==6 && t.PlannedBeds()==2,"Start with the inhabited meadow and frame");
        var fields=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        for(int day=1;day<=40;day++)
        {
            int remaining=Town.DaySeconds-t.DayTick/20;
            if(day==12)
            {
                var copy=BreadRouteChecks.Copy(t);
                Check(SettlementCheckpoint.Accepts(copy,false),"Accept occupied Runa checkpoint");
                copy.Tick(remaining,busy:true);
                t.Tick(remaining,busy:true);
                Check(JsonSerializer.Serialize(copy,fields)==JsonSerializer.Serialize(t,fields),"Replay day 12 housing");
                t=copy;
            }
            else t.Tick(remaining,busy:true);
            Check(t.Day==day+1 && t.DayTick==0 && t.GuidingHero && t.Planning &&
                t.Yesterday.Diners>0 && t.Yesterday.Fed==t.Yesterday.Diners &&
                t.ValidHomes() && t.ValidSquare() && t.Beds>=t.Villagers &&
                t.Beds+t.PlannedBeds()<=32,$"Meadow day {day}, {t.Villagers} residents, {t.Beds} beds");
            if(day==1) Check(t.Beds>=8 && t.Sites.Count(s=>s.Kind==Kind.Cottage && s.Complete)>=2,"Finish the starter frame");
        }
        Check(t.Beds==32 && t.Villagers==32 && t.ValidEconomy(),"Grow through ordinary delegated orders");
        Console.WriteLine($"Meadow after 40 days: {t.Villagers} residents, {t.Beds} beds");
    }

    public static void Rules()
    {
        var t=Start(false);
        Check(!t.NextOrder().Ready && t.SetBedGoal(0) && t.ValidSquare(),"Manual control");
        t.SetBedGoal(12);
        Check(t.PackedSupper && t.GoalSuppers==0 && t.MissingLoaves(12)==6,"Opening pack cannot feed arrivals");
        t.Fish=1;
        t.Berries=1;
        t.Roots=1;
        t.SetStock(Good.Bread,3);
        Check(t.MissingLoaves(9)==0 && t.MissingLoaves(12)==2 && t.GoalSuppers==0,"One more diner before the whole goal");
        t.BedGoal=31;
        Check(!t.ValidSquare(),"Reject invalid target");

        t=Start(true);
        t.SetBedGoal(0);
        t.Tick(5*Town.DaySeconds);
        Check(t.Beds==8 && !t.NextOrder().Ready,"Default mayor stops at occupied homes");
        Check(t.SetBedGoal(12) && t.NextOrder().Ready,"Delegation permits expansion");
        t.SetStock(Good.Bread,0);
        Check(!t.CanExpand && !t.NextOrder().Ready,"Store supper before adding a household");
        t.SetStock(Good.Bread,5);
        var order=t.NextOrder();
        Check(order.Ready && order.Project==Kind.Cottage && t.Place(order.Project,order.X,order.Z,t.StewardFacing(order.Project,order.X,order.Z)) &&
            t.SetBedGoal(0) && t.PlannedBeds()==2,"Clearing preserves the existing order");
        t.Tick(Town.DaySeconds);
        Check(t.Beds==10 && !t.NextOrder().Ready && t.VisitorWaiting && t.Villagers==8,"Visitors still wait");
        var crowd=Town.CrowdedValley();
        var waiting=crowd.Workers[29];
        var arriving=crowd.Workers[30];
        waiting.X=arriving.X=0;
        waiting.Z=arriving.Z=1;
        waiting.OffsetX=waiting.OffsetZ=arriving.OffsetZ=0;
        arriving.OffsetX=.4f;
        arriving.GoHome();
        crowd.Tick(.05f);
        Check(waiting.FootX==0 && waiting.FootZ==1 && arriving.FootX>=.48f && arriving.FootX<=.55f,
            "The returning worker takes the last step without moving a bystander");
        arriving.ArrivalTicks=Worker.ArrivalLimit+1;
        Check(!crowd.ValidSquare(),"Reject an unbounded arrival");
        Console.WriteLine("Passed deliberate housing goals, stored food and room at the hall.");
    }

    public static void Spacing()
    {
        var t=Start(true);
        while(t.Day<29)
        {
            t.Tick(Town.DaySeconds-t.DayTick/20);
            t.WelcomeVisitor(false);
        }
        Check(t.Villagers==32 && t.AssignBuilder(1,31),"Ordinary day 29");
        t.SetBedGoal(0);
        t.TakeControl(t.Player);
        t.ReleaseControl();
        var fields=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        bool replayed=false;
        float peak=0;
        for(int tick=0;tick<1200;tick++)
        {
            t.Tick(.05f);
            foreach(var w in t.Workers)
            {
                if(!w.HasPreviousFoot || w.Task!=Work.Idle) continue;
                float dx=w.FootX-w.PreviousFootX,dz=w.FootZ-w.PreviousFootZ;
                peak=Math.Max(peak,MathF.Sqrt(dx*dx+dz*dz));
            }
            if(!replayed && t.Workers.Any(w=>w.ArrivalTicks>0))
            {
                var bytes=JsonSerializer.SerializeToUtf8Bytes(t,fields);
                var copy=JsonSerializer.Deserialize<Town>(bytes,fields);
                copy.Tick(1);
                t.Tick(1);
                Check(JsonSerializer.Serialize(copy,fields)==JsonSerializer.Serialize(t,fields),"Replay mid-arrival");
                t=JsonSerializer.Deserialize<Town>(bytes,fields);
                replayed=true;
            }
        }
        int close=0,tight=0,still=0;
        for(int frame=0;frame<130;frame++)
        {
            t.Tick(.05f);
            if(frame<10) continue;
            for(int i=0;i<32;i++)
            for(int j=0;j<i;j++)
            {
                var a=t.Workers[i];
                var b=t.Workers[j];
                if(a.Task==Work.Sleeping || b.Task==Work.Sleeping) continue;
                float dx=a.FootX-b.FootX,dz=a.FootZ-b.FootZ;
                float gap=MathF.Sqrt(dx*dx+dz*dz);
                if(gap>=.42f) continue;
                close++;
                if(gap<.4f) tight++;
                if(a.Task==Work.Idle && b.Task==Work.Idle && a.FootX==a.PreviousFootX && a.FootZ==a.PreviousFootZ &&
                    b.FootX==b.PreviousFootX && b.FootZ==b.PreviousFootZ) still++;
            }
        }
        Console.WriteLine($"close {close} tight {tight} still {still} peak {peak} replay {replayed}");
        Check(still==0 && close<120,"Keep room outside the hall");
        Check(replayed && peak<=.28f,"Check ordinary arrivals and save recovery");
    }

    internal static void Build(Town t,int beds=32)
    {
        if(t.Sites.Any(s=>!s.Complete)) return;
        var kind=new[]{Kind.Woodcutter,Kind.Sawmill,Kind.Quarry,Kind.Farm,Kind.Windmill,Kind.Bakery,Kind.Cottage}
            .First(k=>k==Kind.Cottage || !t.Sites.Any(s=>s.Kind==k));
        if(t.Villagers>=24 && t.Sites.Count(s=>s.Kind==Kind.Bakery)<2) kind=Kind.Bakery;
        if((t.SparePlanks<1 && kind!=Kind.Woodcutter && kind!=Kind.Sawmill) || (kind==Kind.Cottage && t.Beds>=beds)) return;
        Place(t,kind);
    }

    internal static void Place(Town t,Kind kind)
    {
        for(int r=4;r<=34;r++)
            for(int x=-r;x<=r;x++)
                for(int z=-r;z<=r;z++)
                    if(Math.Max(Math.Abs(x),Math.Abs(z))==r && t.Place(kind,x,z))
                    {
                        if(kind==Kind.Farm) t.Sites[t.Sites.Count-1].MayorField=true;
                        return;
                    }
    }

    static void ToggleBakeries(Town t)
    {
        for(int i=1;i<t.Sites.Count;i++) if(t.Sites[i].Kind==Kind.Bakery) t.Suspend(i);
    }

    public static void Run(bool delegated,bool verbose=false)
    {
        var t=Start(delegated);
        var fields=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        int milestones=0;
        for(int day=1;day<=40;day++)
        {
            t.WelcomeVisitor(false);
            if(verbose) Console.WriteLine($"{delegated} day {day} {t.Villagers}/{t.Beds} bread {t.Available(Good.Bread)} planks {t.Available(Good.Plank)} meals {t.FullSuppers()} last {t.LastSupper}/{t.LastDiners} {t.NextOrder().Detail} sites {t.Sites.Count}");
            if(t.Villagers==new[]{12,16,24,32}[milestones])
            {
                milestones++;
                var bytes=JsonSerializer.SerializeToUtf8Bytes(t,fields);
                if(verbose) Console.WriteLine($"Save {bytes.Length}");
                var copy=JsonSerializer.Deserialize<Town>(bytes,fields);
                copy.Tick(1);
                t.Tick(1);
                Check(JsonSerializer.Serialize(copy,fields)==JsonSerializer.Serialize(t,fields),"Replay after restore");
                t=JsonSerializer.Deserialize<Town>(bytes,fields);
                Check(t.ValidEconomy() && t.ValidHomes() && t.ValidSquare() && !t.StressTest && t.BedGoal==32,"Restore");
            }
            if(!delegated && t.Villagers>=24 && t.Priority==0)
                t.Prioritize(t.Sites.FindIndex(s=>s.Kind==Kind.Bakery && s.Complete));
            if(t.Villagers==31)
            {
                var stalled=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,fields),fields);
                stalled.SetStock(Good.Bread,13);
                Check(stalled.Beds==32 && stalled.MissingLoaves(32)==3 && stalled.GoalSuppers==0 &&
                    !stalled.WelcomeVisitor(false),"Beds alone do not secure a welcome");
                stalled.SetBedGoal(12);
                Check(stalled.GoalDiners==31 && stalled.GoalSuppers==0,"Never undercount existing residents");
            }
            if(t.Villagers==32)
            {
                Check(milestones==4 && !t.VisitorWaiting && t.Workers.Select(w=>w.Name).Distinct().Count()==33 &&
                    t.Player==32 && t.Workers[t.Player].Adventurer,"Full ordinary roster");
                Check(t.Sites.Count(s=>s.Kind==Kind.Bakery && s.Complete)==2,"Two working bakeries at capacity");
                Console.WriteLine($"Delegated {delegated}, full village on day {t.Day}");
                ToggleBakeries(t);
                for(int d=0;d<5 && t.LastSupper==t.LastDiners;d++) t.Tick(Town.DaySeconds);
                Console.WriteLine($"Paused day {t.Day} {t.LastSupper}/{t.LastDiners}");
                Check(t.LastSupper<32 && t.LastDiners==32,"Detect food shortage");
                ToggleBakeries(t);
                for(int d=0;d<2 && t.LastSupper<32;d++) t.Tick(Town.DaySeconds);
                Console.WriteLine($"Restart day {t.Day} {t.LastSupper}/{t.LastDiners}");
                Check(t.LastSupper==32 && t.Villagers==32,"Recover supper");
                return;
            }
            for(int i=t.DayTick/20;i<Town.DaySeconds;i+=10)
            {
                if(t.DayTick<Town.SupperTick) t.WelcomeVisitor(false);
                if(!delegated) Build(t);
                t.Tick(10);
            }
        }
        throw new Exception("Stalled");
    }
}
