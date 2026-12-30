using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class PlanningChecks
{
    static readonly JsonSerializerOptions Fields=new() { IncludeFields=true,IgnoreReadOnlyProperties=true };
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception(detail);
    }

    static void Match(Town control,Town shadow)
    {
        Check(JsonSerializer.Serialize(control,Fields)==JsonSerializer.Serialize(shadow,Fields),
            $"Observer changed state at {shadow.Day}/{shadow.DayTick}");
    }

    static void Flour()
    {
        foreach(string variant in new[]{"short","late","priority","named","suspended","unavailable","early","enough","target","work","overflow"})
        {
            var control=BreadRouteChecks.LateFlour(out _);
            switch(variant)
            {
                case "late": control.DayTick=Town.SupperTick-80; break;
                case "early": control.DayTick-=100; break;
                case "enough": control.SetStock(Good.Bread,4); control.OpenDay(); break;
                case "target": control.Sites[3].StockTarget=10; break;
                case "work": control.Prioritize(2); break;
                case "overflow":
                    for(int i=0;i<3;i++) Check(control.TryTrialSite(Kind.Bakery,true),"Additional oven");
                    break;
                case "priority": control.HaulPriority=2; break;
                case "named": Check(control.AssignHut(3,3),"Appoint baker"); break;
                case "suspended": control.Suspend(3); break;
                case "unavailable":
                    foreach(var w in control.Workers.Skip(1).Where(w=>!w.Adventurer)) { w.X=-4; w.GoHome(); }
                    break;
            }
            var t=BreadRouteChecks.Copy(control);
            var p=t.Shadow=new PlanningTrace();
            t.Observation=new DecisionTrace(64);
            control.Tick(.05f);
            t.Tick(.05f);
            Match(control,t);
            var choice=p.Flour;
            Check(choice.Current==2 && t.Workers.Single(w=>w.Task==Work.FetchFood).SiteIndex==choice.Proposed,
                "Claim the chosen oven "+variant);
            Check(choice.Proposed==(variant=="short" ? 3 : 2),"Preserve "+variant);
            Console.WriteLine($"{variant} oven {choice.Current} vs {choice.Proposed} {choice.Reason} receipts {choice.First}/{choice.Other}");
            if(variant=="short") Check(t.Observation.Saw(3,Town.FoodOption.Selected),"Trace actual receiver");
            if(variant=="unavailable") continue;
            float remaining=(Town.SupperTick-t.DayTick)/20f;
            control.Tick(remaining);
            t.Tick(remaining);
            Match(control,t);
            if(variant=="short")
                Check(t.LastSupper==8 && choice.First==3436 && choice.Other==3330,"Recover four portions");
        }
    }

    internal static Town Shortage(int start)
    {
        var t=Town.RiverMeadow(1,Difficulty.Easy,true);
        t.SetPlanning(true);
        var frame=t.Sites[^1];
        frame.Complete=true;
        frame.Progress=1;
        frame.Furnish();
        t.SetStock(Good.Plank,16);
        t.SetStock(Good.Stone,8);
        foreach(var kind in new[]{Kind.Woodcutter,Kind.Sawmill,Kind.Farm,Kind.Windmill})
            Check(t.TryTrialSite(kind,true),"Missing workshop "+kind);
        t.SetStock(Good.Flour,8);
        t.SetStock(Good.Bread,0);
        t.Plots.Clear();
        t.PackedSupper=false;
        Check(t.TakeControl(t.Player),"Reserve Runa");
        t.DayTick=start;
        t.PlanningTicks=t.PlanningInterval-1;
        t.OpenDay();
        return t;
    }

    static void Mayor(int start)
    {
        var t=Shortage(start);
        Check(SettlementCheckpoint.Accepts(t,false),"Shortage checkpoint");
        var p=t.Shadow=new PlanningTrace();
        var control=BreadRouteChecks.Copy(t);
        var player=BreadRouteChecks.Copy(t);
        Check(player.TryTrialSite(Kind.Bakery,false),"Bakery yard");
        var preview=t.NextOrder();
        Match(control,t);
        t.Tick(.05f,busy:true);
        control.Tick(.05f,busy:true);
        player.Tick(.05f,busy:true);
        Match(control,t);
        Kind expected=start is 2200 or 2600 ? Kind.Bakery : Kind.School;
        Check(preview.Project==expected && (preview.X,preview.Z)==(p.Last.X,p.Last.Z) &&
            p.Last.Current==expected && p.Last.Proposed==Kind.Bakery && p.Last.Ready &&
            p.Last.Review==1 && p.Last.Round==0 && t.PlanningRound==1 && t.Sites[^1].Kind==expected &&
            (p.Last.X,p.Last.Z)==(t.Sites[^1].X,t.Sites[^1].Z),"Actual yard and competing goal");
        Console.WriteLine($"Review {start} {p.Last}");
        for(int day=1;day<=(start==2200 ? 5 : 1);day++)
        {
            float left=(Town.DaySeconds*20-t.DayTick)/20f;
            t.Tick(left,busy:true);
            control.Tick(left,busy:true);
            player.Tick(left,busy:true);
            Match(control,t);
            if(day==1 && start is 2200 or 2600)
                Check(t.Yesterday.Fed==6 && player.Yesterday.Fed==6,"Recover the four missed portions");
            if(day==1 && start==3000)
                Check(t.Yesterday.Fed==0 && player.Yesterday.Fed==0,"Too late for either order");
            if(start==2200)
            {
                Check(t.Adults>=player.Adults && t.Yesterday.Fed==t.Yesterday.Diners && t.DepartureDay==0,
                    "No further shortfalls or lost adults");
                if(day>=2) Check(t.Sites.Any(s=>s.Kind==Kind.Forester && s.Complete && s.GroveSet),"Renewal by second dawn");
            }
            Console.WriteLine($"Day {day} served {t.Yesterday.Fed}/{t.Yesterday.Diners} vs {player.Yesterday.Fed}/{player.Yesterday.Diners} baked {t.Yesterday.Baked}/{player.Yesterday.Baked} adults {t.Adults}/{player.Adults} renewal {t.Sites.Any(s=>s.Kind==Kind.Forester && s.Complete)}/{player.Sites.Any(s=>s.Kind==Kind.Forester && s.Complete)}");
        }
    }

    static void Admission(int seed,int bread)
    {
        var t=Town.RiverMeadow(seed,Difficulty.Easy,true);
        Check(t.SetPlanning(true) && t.TakeControl(t.Player),"Public opening");
        t.SetStock(Good.Bread,bread);
        t.OpenDay();
        var p=t.Shadow=new PlanningTrace();
        var control=BreadRouteChecks.Copy(t);
        int bakery=0;
        bool admittedBeforeBakery=false;
        for(int i=0;i<5;i++)
        {
            while(t.Day==i+1)
            {
                float duration=Math.Min(10,(Town.DaySeconds*20-t.DayTick)/20f);
                t.Tick(duration,busy:true);
                control.Tick(duration,busy:true);
                if(bakery==0 && t.Sites.Any(s=>s.Kind==Kind.Bakery && s.Complete)) bakery=t.Day;
                if(bakery==0 && p.Seventh.Day>0) admittedBeforeBakery=true;
            }
            Match(control,t);
        }
        Check(p.ThirdDawn==(8,seed==1 && bread==0 ? 2 : 0),"Check stores before square invitation");
        Check(p.Seventh.Day==(seed==1 && bread==0 ? 4 : 3) && p.Seventh.Gap==0 &&
            p.Seventh.Beds>=7 && admittedBeforeBakery && bakery>0 && p.Attempts>0 && p.Orders==p.Reviews,
            "Admission must follow available food and precede the bakery");
        Console.WriteLine($"Easy {seed} bread {bread} day3 {p.ThirdDawn} seventh {p.Seventh} bakery day {bakery} reviews {p.Reviews} alternatives {p.Divergences}");
    }

    static void Authority()
    {
        var t=Shortage(2600);
        var p=t.Shadow=new PlanningTrace();
        var yard=t.NextOrder();
        t.SetStock(Good.Plank,0);
        t.ReviewNow();
        Check(p.Last.Reason=="Current blocked" && !p.Last.Ready && t.PlanningReview==1 &&
            t.PlanningRound==0,"Blocked proposal does not reroll");
        t.SetStock(Good.Plank,16);
        Check(t.NextOrder()==yard,"Same yard after stock restored");
        Check(t.TryTrialSite(Kind.Cottage,false),"Player blueprint");
        t.Prioritize(t.Sites.Count-1);
        t.ReviewNow();
        Check(p.Last.Current==Kind.Cottage && p.Last.Proposed==Kind.Cottage &&
            p.Last.Reason=="Existing project" && t.PlanningRound==0,"Player order holds");
        Check(t.PausePlanning(),"Pause");
        t.ReviewNow();
        t.TakeCharge();
        t.ReviewNow();
        Check(p.Reviews==2 && p.Orders==2 && t.PlanningReview==2,"Dismissal suppresses reviews");
    }

    static void Guards()
    {
        var original=Shortage(2200);
        void KeepSchool(string reason,Action<Town> change)
        {
            var t=BreadRouteChecks.Copy(original);
            change(t);
            var before=BreadRouteChecks.Copy(t);
            Check(t.NextOrder().Project==Kind.School,reason);
            Match(before,t);
        }
        KeepSchool("Earlier workshops consume both hands",t=>{ foreach(var w in t.Workers.Skip(2).Where(w=>!w.Adventurer)) w.GoHome(); });
        KeepSchool("Covered",t=>t.SetStock(Good.Bread,3));
        KeepSchool("No flour",t=>t.SetStock(Good.Flour,0));
        KeepSchool("No stone",t=>t.SetStock(Good.Stone,1));
        KeepSchool("Keep a school and lodge plank",t=>t.SetStock(Good.Plank,2));
        KeepSchool("Rebuild delay",t=>t.RebuildAfter[(int)Kind.Bakery]=2*Town.DaySeconds*20);
        KeepSchool("Builder limit",t=>t.SetBuilderLimit(1));
        KeepSchool("Named builder",t=>Check(t.AssignBuilder(1,0),"Appoint builder"));
        KeepSchool("No available baker",t=>{
            foreach(var w in t.Workers.Skip(1).Where(w=>!w.Adventurer)) w.GoHome();
        });
        KeepSchool("Player priority",t=>t.Prioritize(4));
        KeepSchool("Haul priority",t=>t.HaulPriority=4);
        // The second review leads into the shorter early expansion interval.
        foreach(int tick in new[]{2200,2300,2400,2500})
        {
            var shorter=BreadRouteChecks.Copy(original);
            shorter.DayTick=tick;
            shorter.PlanningReview=1;
            var preview=shorter.NextOrder();
            shorter.ReviewNow();
            Check(shorter.Sites[^1].Kind==preview.Project,"Preview uses the following review interval at "+tick);
        }
        var exact=BreadRouteChecks.Copy(original);
        exact.SetStock(Good.Plank,3);
        exact.SetStock(Good.Stone,2);
        Check(exact.NextOrder().Project==Kind.Bakery,"Exact combined bill");
    }

    static void Intervention()
    {
        var t=Shortage(2200);
        t.ReleaseControl();
        t.Tick(.05f,busy:true);
        int index=t.Sites.Count-1;
        Check(t.Sites[index].Kind==Kind.Bakery && t.Claims.Materials(index).Planks==1,"Plank in transit");
        Check(t.PausePlanning() && t.TakeControl(t.Player),"Control Runa during delivery");
        var copy=BreadRouteChecks.Copy(t);
        Check(SettlementCheckpoint.Accepts(copy,false) && copy.Temporary && copy.GuidingHero &&
            copy.Claims.Materials(index).Planks==1,"Restore paused delivery");
        foreach(var run in new[]{t,copy})
        {
            run.Tick(5,busy:true);
            Check(run.Sites[index].Planks==1 && run.Claims.Materials(index).Planks==0,"Single plank receipt");
            run.SetPlanning(false);
            run.Tick(45,busy:true);
            Check(run.GuidingHero && run.Steward<0 && run.PlanningReview==1 && run.PlanningRound==1 &&
                run.Sites.Count==index+1 && run.ValidEconomy(),"No orders after dismissal");
        }
        Match(t,copy);
    }

    internal static void Recovery()
    {
        Authority();
        Guards();
        Intervention();
        foreach(int start in new[]{1200,1800,2200,2600,3000}) Mayor(start);
    }

    internal static void Run()
    {
        Flour();
        Recovery();
        foreach(int seed in new[]{1,2}) foreach(int bread in new[]{0,12})
            Admission(seed,bread);
    }
}
