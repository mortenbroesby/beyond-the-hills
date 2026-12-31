using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class MilestoneChecks
{
    static readonly JsonSerializerOptions Fields=new(){IncludeFields=true,IgnoreReadOnlyProperties=true};

    public static void Costs()
    {
        var t=Town.NewValley(7,mode:Difficulty.Easy);
        if(!GrowthChecks.PlaceSquare(t)) throw new Exception("Found square");
        foreach(var (beds,skill,seconds) in new[]{(12,Study.Milling,140),(16,Study.Joinery,140),
            (24,Study.Handcarts,140),(32,Study.Hospitality,140)})
        {
            if(!t.SetBedGoal(beds) || t.GrowthStudy()!=skill ||
                SimulationClock.NormalSeconds(t.RemainingStudy(skill))!=seconds || t.Scholar>=0)
                throw new Exception($"Study estimate for {beds}");
        }
        t.KnowledgeTicks=200;
        if(t.RemainingStudy(Study.Hospitality)!=600) throw new Exception("Banked work");
        t.KnowledgeTicks=0;
        foreach(var skill in new[]{Study.Practice,Study.Sawing,Study.Joinery,Study.Hospitality})
            t.Knowledge[(int)skill]=true;
        if(t.RemainingStudy(Study.Hospitality)!=0 || t.RemainingStudy(Study.Milling)!=800)
            throw new Exception("Finished path and independent sibling");
        Console.WriteLine("Passed four study paths, point balances and completion.");
    }

    public static void Run()
    {
        Grow(Valley.Meadow,Difficulty.Easy);
        Grow(Valley.Meadow,Difficulty.Normal);
    }

    static void Grow(Valley map,Difficulty mode)
    {
        var t=Town.NewValley(7,map,mode);
        t.DayTick=Town.DaySeconds*20/4;
        t.SetPlanning(false);
        t.ReleaseControl();
        if(!t.HallReady) t.FoundHall();
        foreach(int size in new[]{12,16,24,32})
        {
            while(t.Villagers<size && t.Day<=45)
            {
                if(t.HallReady)
                {
                    if(!t.SquareOpen) GrowthChecks.PlaceSquare(t);
                    t.WelcomeVisitor(false);
                    GrowthChecks.Build(t,size);
                }
                t.Tick(10);
            }
            Console.WriteLine($"{map} {mode} day {t.Day} {t.Villagers}/{t.Beds} goal {size}");
            if(t.Villagers!=size || !t.SetBedGoal(size)) throw new Exception("Stalled expansion");
            var snapshot=JsonSerializer.SerializeToUtf8Bytes(t,Fields);
            Trial(snapshot,false);
            Trial(snapshot,true);
            if(size==24) Trial(snapshot,true,true);
        }
    }

    static void Trial(byte[] snapshot,bool study,bool hall=false)
    {
        var t=JsonSerializer.Deserialize<Town>(snapshot,Fields);
        var skill=t.GrowthStudy();
        int cost=t.RemainingStudy(skill);
        int staff=0,carts=0,food=-t.Today.Baked;
        int flour=-t.Today.Goods[(int)Good.Flour].Made,grain=-t.Today.Goods[(int)Good.Grain].Used;
        int beds=t.Beds,missed=0;
        bool sent=false;
        for(int tick=0;tick<3*Town.DaySeconds*20;tick++)
        {
            if(study && tick%20==0)
            {
                if(t.SchoolIndex<0) GrowthChecks.Place(t,Kind.School);
                else if(!t.Learned(skill))
                {
                    if(t.Scholar<0) t.AssignScholar();
                    if(t.MissingWorkshop(skill)==Kind.Carpenter)
                    {
                        if(!t.Unlocked(Kind.Carpenter)) t.BuyKnowledge(Study.Joinery);
                        else if(!t.Sites.Exists(s=>s.Kind==Kind.Carpenter)) GrowthChecks.Place(t,Kind.Carpenter);
                    }
                    else if(t.BuyKnowledge(skill)) t.PauseStudy();
                }
                else if(!sent) sent=Use(t,skill,hall);
            }
            if(tick==Town.DaySeconds*20)
            {
                var bytes=JsonSerializer.SerializeToUtf8Bytes(t,Fields);
                var copy=JsonSerializer.Deserialize<Town>(bytes,Fields);
                copy.Tick(1);
                t.Tick(1);
                if(!JsonSerializer.SerializeToUtf8Bytes(t,Fields).SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(copy,Fields)))
                    throw new Exception("Different replay after restore");
                t=JsonSerializer.Deserialize<Town>(bytes,Fields);
            }
            if(t.Scholar>=0) staff++;
            foreach(var w in t.Workers) if(w.CartLog) carts++;
            t.Tick(.05f);
            if(t.DayTick==0)
            {
                missed+=t.Yesterday.Diners-t.Yesterday.Fed;
                food+=t.Yesterday.Baked;
                flour+=t.Yesterday.Goods[(int)Good.Flour].Made;
                grain+=t.Yesterday.Goods[(int)Good.Grain].Used;
            }
        }
        food+=t.Today.Baked;
        flour+=t.Today.Goods[(int)Good.Flour].Made;
        grain+=t.Today.Goods[(int)Good.Grain].Used;
        Console.WriteLine($"{skill} {study} cost {cost} assigned {staff} hall {hall} cart ticks {carts} logs {t.Available(Good.Log)} beds +{t.Beds-beds} gatherings {t.Sites.Sum(s=>s.Gatherings)} grain {grain} flour {flour} bread {food} fed {t.LastSupper}/{t.LastDiners} stored {t.FullSuppers()} missed {missed}");
        if(t.Villagers!=t.BedGoal || !t.ValidStudy() || !t.ValidTrades() || !t.ValidEconomy())
            throw new Exception("Invalid milestone outcome");
        if(!study) return;
        bool delivered=skill switch {
            Study.Milling=>flour>grain,
            Study.Joinery=>t.FurnishedHomes>0 && t.Beds==beds,
            Study.Handcarts=>t.PostIndex>=0 && (!hall || (carts>0 && t.Available(Good.Log)>0)),
            Study.Hospitality=>t.Sites.Sum(s=>s.Gatherings)==1,
            _=>false
        };
        if(!t.Learned(skill) || staff<cost || !sent || !delivered) throw new Exception($"Study failed {skill}");
    }

    static bool Use(Town t,Study skill,bool hall)
    {
        if(skill==Study.Milling) return true;
        var kind=skill==Study.Handcarts ? Kind.HaulingPost : Kind.Carpenter;
        int site=t.Sites.FindIndex(s=>s.Kind==kind);
        if(site<0) { GrowthChecks.Place(t,kind); return false; }
        if(!t.Sites[site].Complete) return false;
        if(skill==Study.Handcarts) { t.Sites[site].SupplyHall=hall; return true; }
        if(skill==Study.Joinery) return t.OrderFurniture(site,t.Sites.FindIndex(s=>s.IsHome));
        int tavern=t.Sites.FindIndex(s=>s.Kind==Kind.Tavern);
        if(tavern<0) { GrowthChecks.Place(t,Kind.Tavern); return false; }
        if(!t.Sites[tavern].Furnished) { t.OrderFurniture(site,tavern); return false; }
        return t.Invite(tavern);
    }
}
