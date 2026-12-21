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

    static Town Start(bool delegated)
    {
        var t=Town.NewValley(7,mode:Difficulty.Easy);
        t.DayTick=Town.DaySeconds*20/4;
        t.SetPlanning(delegated);
        t.ReleaseControl();
        Check(!t.SetBedGoal(32) && t.BuildSquare(),"Square required");
        int sites=t.Sites.Count,stock=t.Available(Good.Plank);
        Check(!t.SetBedGoal(15) && t.SetBedGoal(32) && t.BedGoal==32 &&
            t.Available(Good.Plank)==stock && t.Sites.Count==sites,"Choosing a target spends nothing");
        return t;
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
        Check(order.Ready && order.Project==Kind.Cottage && t.Place(order.Project,order.X,order.Z) &&
            t.SetBedGoal(0) && t.PlannedBeds()==2,"Clearing preserves the existing order");
        t.Tick(Town.DaySeconds);
        Check(t.Beds==10 && !t.NextOrder().Ready && t.VisitorWaiting && t.Villagers==8,"Visitors still wait");
        Console.WriteLine("Passed deliberate housing goals and stored food safeguards.");
    }

    static void Build(Town t)
    {
        if(t.Sites.Any(s=>!s.Complete)) return;
        var kind=new[]{Kind.Woodcutter,Kind.Sawmill,Kind.Quarry,Kind.Farm,Kind.Windmill,Kind.Bakery,Kind.Cottage}
            .First(k=>k==Kind.Cottage || !t.Sites.Any(s=>s.Kind==k));
        if(t.Villagers>=24 && t.Sites.Count(s=>s.Kind==Kind.Bakery)<2) kind=Kind.Bakery;
        if((t.SparePlanks<1 && kind!=Kind.Woodcutter && kind!=Kind.Sawmill) || (kind==Kind.Cottage && t.Beds>=32)) return;
        for(int r=4;r<=34;r++)
            for(int x=-r;x<=r;x++)
                for(int z=-r;z<=r;z++)
                    if(Math.Max(Math.Abs(x),Math.Abs(z))==r && t.Place(kind,x,z)) return;
    }

    static void ToggleBakeries(Town t)
    {
        for(int i=1;i<t.Sites.Count;i++) if(t.Sites[i].Kind==Kind.Bakery) t.Suspend(i);
    }

    public static void Run(bool delegated)
    {
        var t=Start(delegated);
        var fields=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        int milestones=0;
        for(int day=1;day<=40;day++)
        {
            t.WelcomeVisitor(false);
            Console.WriteLine($"{delegated} day {day} {t.Villagers}/{t.Beds} bread {t.Available(Good.Bread)} planks {t.Available(Good.Plank)} meals {t.FullSuppers()} last {t.LastSupper}/{t.LastDiners} {t.NextOrder().Detail} sites {t.Sites.Count}");
            if(t.Villagers==new[]{12,16,24,32}[milestones])
            {
                milestones++;
                var bytes=JsonSerializer.SerializeToUtf8Bytes(t,fields);
                Console.WriteLine($"Save {bytes.Length}");
                var copy=JsonSerializer.Deserialize<Town>(bytes,fields);
                copy.Tick(1);
                t.Tick(1);
                Check(JsonSerializer.Serialize(copy,fields)==JsonSerializer.Serialize(t,fields),"Replay after restore");
                t=JsonSerializer.Deserialize<Town>(bytes,fields);
                Check(t.ValidEconomy() && t.ValidHomes() && t.ValidSquare() && !t.StressTest && t.BedGoal==32,"Restore");
            }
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
