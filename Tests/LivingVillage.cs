using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Hills;

// Opt-in, no orders, no stock injection and no changes to the game clock.
static class LivingVillage
{
    public static void Run()
    {
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        Console.WriteLine("mode,seed,minutes,residents,beds,finished,projects,suppers,fed,diners,meal_pct,idle_s,adult_s,idle_pct,idle_with_projects_s,social_s,runa_fish,runa_logs,farms,usable,unreachable,max_still_s,max_project_s,planks,grain,bread,timber_chain,oldest_pending,labour_s,idle_during_labour_s,eligible_during_labour_s,farm_stock_s,farm_seed_s,farm_labour_s,route_s,projects_done");
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
            foreach(int seed in new[]{9,7,17}) Measure(Town.InhabitedVillage(seed,mode,appointMayor:true));
    }

    static void Measure(Town t)
    {
        int fed=0,diners=0,idle=0,adult=0,waiting=0,social=0,fish=0,logs=0,still=0,longest=0;
        int planks=0,grain=0,bread=0,labour=0,unfilled=0,eligible=0;
        int stocked=0,seeds=0,farmLabour=0,routes=0;
        var motion=new Dictionary<Worker,(Work task,float x,float z,int timer,int since)>();
        var projects=new Dictionary<Site,int>();
        for(int second=1;second<=7200;second++)
        {
            // Follow every custody change, even short trips that end between snapshots.
            for(int tick=0;tick<20;tick++)
            {
                var runa=t.Workers[t.Player];
                bool catchInHand=runa.Catch,logInHand=runa.Cargo==Good.Log;
                t.Tick(.05f);
                if(catchInHand && !runa.Catch) fish++;
                if(logInHand && runa.Cargo!=Good.Log) logs++;
            }
            if(t.DayTick==Town.SupperTick)
            {
                fed+=t.LastSupper;
                diners+=t.LastDiners;
            }
            if(t.DayTick==0)
            {
                planks+=t.Yesterday.Goods[(int)Good.Plank].Made;
                grain+=t.Yesterday.Goods[(int)Good.Grain].Made;
                bread+=t.Yesterday.Goods[(int)Good.Bread].Made;
            }
            int pending=0,oldest=0;
            bool needsWorker=false;
            foreach(var s in t.Sites)
            {
                if(s.HasOrders)
                {
                    var state=s.Shift.Last;
                    needsWorker|=state==SiteActivity.Labour;
                    if(state==SiteActivity.Route) routes++;
                    if(s.Kind==Kind.Farm)
                    {
                        if(state is SiteActivity.Stocked or SiteActivity.Target or SiteActivity.Full) stocked++;
                        if(state==SiteActivity.Seeds) seeds++;
                        if(state==SiteActivity.Labour) farmLabour++;
                    }
                }
                if(s.Complete) continue;
                pending++;
                projects.TryAdd(s,second);
                oldest=Math.Max(oldest,second-projects[s]+1);
            }
            if(needsWorker) labour++;
            longest=Math.Max(longest,oldest);
            foreach(var w in t.Workers)
            {
                if(w.Adventurer) continue;
                if(w.Task is Work.Visit or Work.Square) social++;
                if(t.DayTick>=Town.SupperTick || w.Task is Work.Rest or Work.Sleeping or Work.Visit or Work.Square or Work.StrollHome)
                {
                    motion.Remove(w);
                    continue;
                }
                adult++;
                if(needsWorker) eligible++;
                if(w.Task==Work.Idle)
                {
                    idle++;
                    if(needsWorker) unfilled++;
                    if(pending>0) waiting++;
                    motion.Remove(w);
                    continue;
                }
                if(!motion.TryGetValue(w,out var prev) || prev.task!=w.Task || prev.x!=w.X || prev.z!=w.Z || prev.timer!=w.Timer)
                    motion[w]=(w.Task,w.X,w.Z,w.Timer,second);
                else still=Math.Max(still,second-prev.since);
            }
            if(second is not (300 or 900 or 1800 or 3600 or 7200)) continue;
            var farms=t.Sites.Where(s=>s.Complete && s.Kind==Kind.Farm).ToArray();
            int usable=farms.Count(s=>s.Field.Length>=6 && s.Field.Any(p=>p.Tilled));
            int blocked=t.Sites.Count(s=>t.TravelTime(t.HomeX,t.HomeZ,s.GateX,s.GateZ)<0);
            bool timber=t.Sites.Any(s=>s.Complete && s.Kind==Kind.Woodcutter) && t.Sites.Any(s=>s.Complete && s.Kind==Kind.Sawmill);
            int Made(Good g)=>t.Today.Goods[(int)g].Made;
            Console.WriteLine($"{t.Mode},{t.LayoutSeed},{second/60},{t.Villagers},{t.Beds},{t.Sites.Count-pending},{pending},{t.FullSuppers()},{fed},{diners},{100.0*fed/diners:F1},"+
                $"{idle},{adult},{100.0*idle/adult:F1},{waiting},{social},{fish},{logs},{farms.Length},{usable},{blocked},{still},{longest},"+
                $"{planks+Made(Good.Plank)},{grain+Made(Good.Grain)},{bread+Made(Good.Bread)},{timber},{oldest},{labour},{unfilled},{eligible},{stocked},{seeds},{farmLabour},{routes},{projects.Count(s=>s.Key.Complete)}");
            if(!t.Planning || !t.ValidFields() || !t.ValidHomes() || !t.ValidEconomy() || !t.ValidHelp())
                throw new Exception($"Invalid village at {t.Mode} seed {t.LayoutSeed} second {second}");
        }
    }
}
