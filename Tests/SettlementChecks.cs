using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Hills;

static class SettlementChecks
{
    static readonly JsonSerializerOptions Fields = new() { IncludeFields = true, IgnoreReadOnlyProperties = true };

    static void Check(bool ok, string issue)
    {
        if (!ok) throw new Exception(issue);
    }

    static void CheckStorageSpace()
    {
        var sites=new List<Site> { new Site { Kind=Kind.Hall,Complete=true } };
        var supply=new HallSupply(new int[8],sites,new List<Worker>(),new List<Recovery>());
        var hall=sites[0];
        hall.Furnish();
        var last=hall.Chests[^1];
        foreach(var chest in hall.Chests)
            Array.Fill(chest.Slots,new PackSlot {Good=Good.Log,Count=ProductionCatalog.Item(Good.Log).Stack});
        Check(!supply.HasSpace(Good.Log) && !supply.HasSpace(Good.Bread),"Full public stores");
        last.Slots[^1].Count--;
        Check(supply.HasSpace(Good.Log) && !supply.HasSpace(Good.Bread),"One partial stack at the end");
        last.Slots[^1]=default;
        Check(supply.HasSpace(Good.Bread),"Last slot empty");
        hall.Floor[last.Cell]=Furnishing.Chest;
        Check(!supply.HasSpace(Good.Bread),"Exclude private chest");
    }

    static void CheckMayorGates()
    {
        var t=Town.NewSettlement(7,Valley.Meadow,Difficulty.Easy);
        t.Trees.Clear();
        Check(t.StewardFacing(Kind.Woodcutter,-6,1)==3 &&
            t.StewardFacing(Kind.Woodcutter,0,6)==2,"Point entrances back to the hall");
        Check(t.BuildRoad(-7,3,-5,3) && t.StewardFacing(Kind.Woodcutter,-6,1)==0,
            "Face a lane one step beyond the entrance");
        Check(t.BuildRoad(-7,0,-5,0) && !t.CanPlace(Kind.Woodcutter,-6,1,0) &&
            t.StewardFacing(Kind.Woodcutter,-6,1)==2,"Turn a blocked building to the usable street");
        t.SetPlanning(false);
        Check(t.Place(Kind.Woodcutter,0,6,1) && t.Sites[^1].Facing==1,"Keep manual rotation");
    }

    internal static void CheckNeighbourhoods()
    {
        var t=Town.NewSettlement(7,Valley.Meadow,Difficulty.Easy);
        t.Trees.Clear();
        var planner=new ConstructionPlanner(7,0,default);
        bool Options(Kind kind,int x,int z) => z==6 && (x==-6 || x==6);
        foreach(var (anchor,next) in new[]{(Kind.Cottage,Kind.FamilyCottage),(Kind.Woodcutter,Kind.Sawmill),
            (Kind.Farm,Kind.Windmill),(Kind.Windmill,Kind.Bakery)})
        {
            var site=new Site { Kind=anchor,X=-6,Z=0,Complete=true };
            t.Sites.Add(site);
            foreach(int side in new[]{-6,6})
            {
                site.X=side;
                Check(planner.FindYard(next,6,t.Sites,Options,neighbourhood:t.NeighbourhoodCost)==(side,6),
                    $"Place {next} on the same lane as {anchor}");
            }
            Check(planner.FindYard(next,6,t.Sites,(_,x,z)=>x==-6 && z==6,neighbourhood:t.NeighbourhoodCost)==(-6,6),
                "A distant legal yard remains usable");
            t.Sites.Remove(site);
        }
        t.SquareOpen=true;
        t.SquareX=0;
        t.SquareZ=3;
        Check(t.NeighbourhoodCost(Kind.School,-5,3)<t.NeighbourhoodCost(Kind.School,-5,-3),"School near the square");
        Check(t.BuildRoad(-7,8,-5,8) &&
            planner.FindYard(Kind.Cottage,6,t.Sites,Options,neighbourhood:t.NeighbourhoodCost)==(-6,6),
            "Use the existing street");
        Check(t.StewardFacing(Kind.Cottage,-6,6)==0 &&
            BreadRouteChecks.Copy(t).StewardFacing(Kind.Cottage,-6,6)==0,"Keep the street entrance after restore");
        // The extra column of a south-facing cottage now covers the corner of a second lane.
        Check(t.BuildRoad(-8,5,-7,5) && !t.CanPlace(Kind.Cottage,-6,6,0) &&
            t.StewardFacing(Kind.Cottage,-6,6)>0,"Another rotation still fits");
        Check(t.NeighbourhoodCost(Kind.Cottage,-6,6)==t.NeighbourhoodCost(Kind.Cottage,6,6),
            "A street behind a blocked cottage entrance earns no preference");
    }

    // No Town or running clock is needed to challenge the decision rules.
    static void CheckPlanner()
    {
        var stock = new int[8];
        stock[(int)Good.Plank] = 4;
        stock[(int)Good.Stone] = 1;
        var sites = new List<Site> { new Site { Kind = Kind.Hall, Complete = true } };
        var supply = new HallSupply(stock, sites, new List<Worker>(), new List<Recovery>());
        var planner = new ConstructionPlanner(7, 0, supply);
        Check(supply.CanSpendPlank(Kind.Woodcutter) && supply.CanSpendPlank(Kind.Sawmill)
            && !supply.CanSpendPlank(Kind.Cottage), "Timber reserve exemptions");
        sites.Add(new Site { Kind = Kind.Cottage });
        var choice = planner.Choose(sites, 0, 8, 1);
        Check(choice.Ready && choice.Project == Kind.Woodcutter, "Blocked cottage needs supplier");
        Check(planner.FindYard(choice.Project, 5, sites, (_, x, z) => x == 5 && z == 0) == (5, 0),
            "Only legal anchor missed");
        Check(planner.FindYard(choice.Project, 5, sites, (_, _, _) => false) == null, "No legal yard");
        foreach (var project in new[]{Kind.Cottage,Kind.Woodcutter,Kind.Sawmill,Kind.Quarry,Kind.Farm,Kind.Windmill,Kind.Bakery})
        {
            Check(planner.FindYard(project, 5, sites, (_, x, z) => z==0 && (x==3 || x==6)) == (6,0),
                $"Prefer a garden for {project}");
            Check(planner.FindYard(project, 5, sites, (_, x, z) => z==0 && x==3) == (3,0),
                $"Never reject the only legal adjacent yard for {project}");
        }
        foreach(var (project,expected) in new[]{(Kind.Windmill,5),(Kind.Bakery,4),(Kind.Quarry,6)})
        {
            Check(planner.FindYard(project,6,sites,(_,x,z)=>z==0 && x>=4 && x<=6)==(expected,0),
                $"Short bread routes preserve ordinary spacing for other workshops ({project})");
        }
        bool Options(Kind kind,int x,int z) => z==0 && (x==4 || x==6);
        Check(planner.FindYard(Kind.Cottage,6,sites,Options)==(6,0),"Default garden");
        Check(planner.FindYard(Kind.Cottage,6,sites,Options,(x,z)=>x==4)==(4,0),"Sheltered garden");
        Check(planner.FindYard(Kind.Cottage,6,sites,(_,x,z)=>z==0 && (x==3 || x==6),(x,z)=>x==3)==(6,0),
            "No bonus for touching walls");
        Check(planner.FindYard(Kind.Cottage,6,sites,(_,x,z)=>z==0 && (x==6 || x==12),(x,z)=>x==12)==(6,0),
            "Do not chase distant shelter");
        Check(planner.FindYard(Kind.Cottage,6,sites,(_,x,z)=>x==6 && z==0,(x,z)=>x==4)==(6,0),
            "An exposed legal site still wins over blocked shelter");
        sites[1].Suspended = true;
        var paused = planner.Choose(sites, 0, 8, 1);
        Check(!paused.Ready && paused.Site == 1 && paused.Detail == "Cottage paused", "Paused site bypassed");
        Check(stock[(int)Good.Plank] == 4 && sites.Count == 2, "Planning spent stock or placed a site");
    }

    static void CheckConstructionChanges()
    {
        static void Quiet(TickChanges changes)
        {
            Check(!changes.HallOrdered && !changes.HallCompleted && !changes.BridgeCompleted &&
                changes.FirstProject == null, "Replayed a construction notice");
        }

        var town = Town.NewValley();
        Quiet(town.Tick(0));
        Quiet(town.Tick(.025f));
        Quiet(town.Tick(.025f));
        Check(town.Sites[0].Suspended && town.PlanningReview==0, "Founding needs a quiet opening");
        Quiet(town.Tick((town.PlanningInterval-3)/20f));
        town = JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(town, Fields), Fields);
        Quiet(town.Tick(.05f));
        var order = town.Tick(.05f);
        Check(order.HallOrdered && !order.HallCompleted, "Steward founding order");
        Quiet(town.Tick(.05f));
        var finish = town.Tick(30);
        Check(finish.HallCompleted && !finish.HallOrdered, "Hall completion");
        var restored = JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(town, Fields), Fields);
        Quiet(restored.Tick(.05f));
        var batched = Town.NewValley();
        var changes = batched.Tick(160);
        Check(changes.HallOrdered && changes.HallCompleted && batched.Sites.Count > 2 &&
            changes.FirstProject == batched.Sites[1].Kind, "Lost first order in a long advance");

        var manual = Town.NewValley();
        manual.TakeCharge();
        Check(manual.FoundHall(), "Manual founding");
        Quiet(manual.Tick(.05f));
        Check(manual.Tick(30).HallCompleted, "Manual hall completion");
        Quiet(Town.NewValley(0, Valley.Meadow, Difficulty.Easy).Tick(.05f));
        var bridge = new Town();
        Check(bridge.BuildBridge(bridge.CrossingZ), "Commission bridge");
        Quiet(bridge.Tick(.05f));
        Check(bridge.Tick(30).BridgeCompleted, "Missing bridge completion");
        Quiet(bridge.Tick(.05f));
    }

    static void CheckTickOutcomes()
    {
        var t = new Town();
        t.Sites.Add(new Site { Kind=Kind.School, Complete=true, X=-5 });
        Check(t.AssignScholar(),"Staff school");
        t.Tick(0);
        Check(t.KnowledgeTicks==0,"Pause awarded points");
        t.Tick(100);
        Check(t.KnowledgePoints>=40 && !t.Learned(Study.Practice),"No automatic spending");
        t.PauseStudy();
        t.DayTick = Town.SupperTick - 1;
        Check(t.Tick(.1f).SupperServed && !t.Tick(.05f).SupperServed, "Supper transition");
        t.SetStock(Good.Bread,4);
        var restored = JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t, Fields), Fields);
        var next = restored.Tick(.05f);
        Check(restored.Available(Good.Bread)==4 && !next.SupperServed, "Replayed notices after restore");
    }

    internal static void BusyRoster()
    {
        var builder=new Worker { Task=Work.Out, SiteIndex=2 };
        var helper=new Worker { Task=Work.Sleeping };
        var porter=new Worker { Task=Work.Idle, HaulSlot=1 };
        var workers=new List<Worker> { builder,helper,porter };
        var roster=new WorkerScheduler(workers,3,-1,1);
        var crew=new Site { Kind=Kind.Cottage, Planks=1, Stones=5, CrewLimit=2 };
        ulong checks=roster.RoutineSearchMask();
        Check((checks & (1UL<<1))==0 && (checks & (1UL<<3))==0,"Busy crew still searched for empty sites");
        Check((checks & (1UL<<2))!=0 && roster.Staff(crew,2).Assigned==1,"Keep partial crew visible");
        builder.SiteIndex=66;
        Check((roster.RoutineSearchMask() & (1UL<<(builder.SiteIndex&63)))!=0,"Keep high site numbers visible");
        var relief=new WorkerScheduler(workers,3,-1,0);
        Check(relief.RoutineSearchMask()==ulong.MaxValue,"Shared hauler must be available to relief work");
        helper.Task=Work.Idle;
        Check(roster.RoutineSearchMask()==ulong.MaxValue && roster.Staff(crew,1).Candidate==helper,
            "Recheck the returning worker on the next pass");

        foreach(bool batched in new[]{false,true})
        {
            var town=new Town();
            town.RegisterSite(new Site { Kind=Kind.Quarry, X=-5, Complete=true });
            town.RegisterSite(new Site { Kind=Kind.Bakery, X=5, Complete=true });
            foreach(var w in town.Workers)
            {
                w.GoHome();
                w.X=town.HomeX+1;
                w.Z=town.HomeZ;
            }
            var returning=town.Workers[0];
            returning.X=town.HomeX+.15f;
            returning.Z=town.HomeZ;
            if(batched) town.Tick(.1f);
            else
            {
                town.Tick(.05f);
                Check(town.Sites[1].Status=="Waiting for carrier" && town.Sites[2].Status=="Needs Flour",
                    "Keep labour and supply observations while everyone is busy");
                town.Tick(.05f);
            }
            Check(returning.SiteIndex==1 && returning.Task==Work.Out,
                "Dispatch the worker on the step they return, including batched ticks");
        }
    }

    static void CheckClockAndStaffing()
    {
        var half = new SimulationClock(0, .025f);
        Check(half.Steps == 0 && half.Fraction == .5, "Retain half step");
        var pause = new SimulationClock(half.Fraction, 0);
        var next = new SimulationClock(pause.Fraction, .125f);
        Check(pause.Steps == 0 && next.Steps == 3 && next.Fraction == 0, "Resume fractional time");
        Check(SimulationClock.ClockRate == 2f/7f && SimulationClock.NormalSeconds(Town.DaySeconds*20) == 840,
            "Fourteen minute day at normal speed");
        Check(SimulationClock.NormalSeconds(40) == 7 && SimulationClock.NormalSeconds(41) == 8,
            "Round up at normal speed");
        foreach (float invalid in new[]{float.NaN, -1f, 86401f})
        {
            try { _ = new SimulationClock(0, invalid); }
            catch (ArgumentOutOfRangeException) { continue; }
            throw new Exception("Invalid advance accepted");
        }

        var first = new Worker();
        var second = new Worker();
        var porter = new Worker { FishingSkill=4 };
        var player = new Worker { Task=Work.Manual };
        var guest = new Worker { Task=Work.Standby };
        var workers = new List<Worker> { first, second, porter, player, guest };
        first.HaulSlot=2;
        var reserved=new WorkerScheduler(workers,4,3,2);
        Check(reserved.SlotOf(porter)==1 && reserved.SlotOf(second)==0 && reserved.SlotOf(first)==2,
            "Named slot survives an earlier automatic assignment");
        porter.Task=Work.Forage;
        Check(reserved.SlotOf(second)==1 && reserved.SlotOf(first)==2,"Recheck live eligibility");
        porter.Task=Work.Idle;
        first.HaulSlot=0;
        WorkerScheduler Pass() => new WorkerScheduler(workers,4,3,1,fixedCrew:true);
        var pass=Pass();
        Check(pass.SlotOf(porter)==1 && pass.SlotOf(player)==0,"Dispatch skips the controlled worker");
        second.BuilderSlot=1;
        porter.Task=Work.Forage;
        Check(Pass().SlotOf(first)==1,"Next dispatch skips both the builder and forager");
        first.HaulSlot=1;
        porter.Task=Work.Idle;
        Check(Pass().SlotOf(first)==1 && Pass().SlotOf(porter)==0,"Named porter takes precedence");
        first.HaulSlot=second.BuilderSlot=0;
        var scheduler = new WorkerScheduler(workers, villagers:4, controlled:3, haulers:1);
        var hut = new Site { Kind=Kind.Fishery, Complete=true };
        Check(scheduler.IsHauler(porter) && !scheduler.IsHauler(player) && !scheduler.IsHauler(guest),
            "Reserve the last eligible villager");
        Check(scheduler.Staff(hut, 1).Candidate == first, "Stable tie, reserved fisher excluded");
        second.FishingSkill = 1;
        Check(scheduler.Staff(hut, 1).Candidate == second, "Prefer skilled fisher");
        second.Task = Work.Processing;
        second.SiteIndex = 1;
        Check(scheduler.Staff(hut, 1).Occupant == second, "Existing crew wins");
        var yard = new Site { Kind=Kind.Cottage, Planks=1, Stones=5, CrewLimit=2 };
        var crew = scheduler.Staff(yard, 1);
        Check(crew.Candidate == first && crew.Assigned == 1 && crew.Occupant == null,
            "Fill a staged crew without mutating workers");
        Check(first.Task == Work.Idle && second.Task == Work.Processing, "Staffing preview mutated work");
    }

    public static void Verify()
    {
        CheckStorageSpace();
        CheckPlanner();
        CheckMayorGates();
        CheckNeighbourhoods();
        CheckConstructionChanges();
        CheckTickOutcomes();
        CheckClockAndStaffing();
        BusyRoster();
        foreach (var map in Enum.GetValues<Valley>())
        {
            var a = Town.NewValley(3, map, Difficulty.Easy);
            var b = Town.NewValley(3, map, Difficulty.Normal);
            Check(ReferenceEquals(a.Definition.Terrain, b.Definition.Terrain), "Duplicated terrain");
            Check(a.Inside(a.CrossingX, a.CrossingZ) && !b.Inside(b.CrossingX, b.CrossingZ), "Shared crossing");
            Check(a.BuildRoad(0, 1, 3, 3) && !b.Road(3, 3), "Shared pavement");
            Check(a.MoveTo(-116, 83) == "", "Distant walk");
            for (int i = 0; i < 12000 && a.HasTarget; i++) a.Tick(.05f);
            Check(a.Known(-116, 83) && !b.Known(-116, 83), "Shared discovery");
            Check(a.Rise(-116, 83) == b.Rise(-116, 83) && a.SeaDistance(0, 0) == b.SeaDistance(0, 0),
                "Terrain changed during travel");

            var before = JsonSerializer.Serialize(b, Fields);
            var preview = b.NextOrder();
            b.Tick(0);
            Check(preview == b.NextOrder() && before == JsonSerializer.Serialize(b, Fields), "Preview changed camp");
            b.Tick(b.PlanningInterval/20f);
            Check(preview.Ready && preview.Project == Kind.Hall && !b.Sites[0].Suspended, "Founding differs from preview");
        }

        var town = new Town();
        town.SetStock(Good.Plank,4);
        var yard = new Site { Kind = Kind.Woodcutter };
        town.Sites.Add(yard);
        var worker = town.Workers[0];
        Check(town.SparePlanks == 0, "Both timber yards need protection");
        worker.SiteIndex = 1;
        worker.Task = Work.Out;
        worker.Cargo = Good.Plank;
        Check(town.SparePlanks == 1, "Incoming plank counted twice");
        worker.Cargo = Good.None;
        yard.Planks = 1;
        Check(town.SparePlanks == 1, "Delivered plank lost");
        yard.Suspended = true;
        Check(town.SparePlanks == 0, "Paused yard is not secured");
        yard.Complete = true;
        Check(town.SparePlanks == 1, "Completed supplier lost");

        town.SetStock(Good.Stone,15);
        var warehouse = new Site { Kind = Kind.Warehouse, Complete = true };
        warehouse.Furnish();
        town.Sites.Add(warehouse);
        Check(town.Overflow == 0 && town.Demolish(2) && town.Overflow == 0 && town.PublicSlots==144, "Warehouse capacity stale");
        Check(town.Take(Good.Stone, 3) && town.Overflow == 0, "Overflow inaccessible");
        yard.Stores[(int)Good.Grain] = 1;
        town.Recoveries.Add(new Recovery { Good = Good.Grain });
        Check(town.Reserved(Good.Grain) == 2, "Queued recovery missing");
        town.Recoveries.Clear();
        worker.Task = Work.Recover;
        worker.Product = Good.Grain;
        Check(town.Reserved(Good.Grain) == 2, "Assigned recovery missing");
        worker.Task = Work.Back;
        worker.Cargo = Good.Grain;
        Check(town.Reserved(Good.Grain) == 1 && town.Carried(Good.Grain) == 1, "Carried recovery counted twice");
    }

    // Redirect stdout to compare complete checkpoint fields and mayor decisions across revisions.
    public static void Trace()
    {
        var output = new JsonSerializerOptions { IncludeFields = true };
        foreach (var map in Enum.GetValues<Valley>())
        foreach (var mode in Enum.GetValues<Difficulty>())
        {
            var t = Town.NewValley(7, map, mode);
            void Record(string step)
            {
                Console.WriteLine(JsonSerializer.Serialize(new {
                    step, order = t.NextOrder(), t.SparePlanks, t.PublicSlots, t.Overflow,
                    reserved = Enum.GetValues<Good>().Select(t.Reserved).ToArray(),
                    carried = Enum.GetValues<Good>().Select(t.Carried).ToArray(), town = JsonSerializer.SerializeToElement(t, Fields)
                }, output));
            }
            Record("arrival");
            t.Tick(.025f);
            t.Tick(0);
            Record("paused");
            t.Tick(.025f);
            Record("first tick");
            t.Tick(15);
            Record("planning");
            for (int i = 0; i < 1600 && t.Sites.Count == 1; i++) t.Tick(.05f);
            Check(t.Sites.Count > 1, "Missing construction");
            t.SetCrew(1, 3);
            t.Tick(1);
            t.Suspend(1);
            Record("interrupted");
            t = JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t, Fields), Fields);
            Record("restored");
            t.Suspend(1);
            foreach (int seconds in new[] { 1, 5, 35, 120, 240, 240 })
            {
                t.Tick(seconds);
                Record("advance " + seconds);
            }
        }
    }
}
