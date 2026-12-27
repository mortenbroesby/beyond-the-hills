using System;
using System.Linq;
using Hills;

static class VillageScenarioChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Scenario: "+detail);
    }

    public static void CheckFarmSpace(Town t)
    {
        const int gap=Town.Subdivisions;
        foreach(var farm in t.Sites.Where(s=>s.Kind==Kind.Farm))
        foreach(var other in t.Sites.Where(s=>s!=farm))
        {
            Check(other.Kind!=Kind.Farm || farm.Field.All(p=>other.Field.All(q=>
                Math.Abs(p.X-q.X)>1 || Math.Abs(p.Z-q.Z)>1)),"keep neighbouring farm plots distinct");
            var yard=Town.Yard(other.X,other.Z,other.Kind,other.Facing);
            var border=new GridFootprint(yard.GX-gap,yard.GZ-gap,yard.Width+2*gap,yard.Height+2*gap);
            Check(!border.Overlaps(Town.Yard(farm.X,farm.Z,farm.Kind,farm.Facing)) &&
                farm.Field.All(p=>!border.Overlaps(Town.StepArea(p.X,p.Z))),
                $"farm {farm.X},{farm.Z} needs room beside {other.Kind} {other.X},{other.Z}");
        }
    }

    static void CheckInhabitedStart()
    {
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        foreach(bool mayor in new[]{false,true})
        foreach(int seed in new[]{0,9,17,24519})
        {
            var village=Town.InhabitedVillage(seed,mode);
            var frame=village.Sites.Single(s=>!s.Complete);
            Check(frame.Kind==Kind.Cottage && frame.Stage==2 && frame.Planks==1 &&
                village.Available(Good.Plank)==4,"one frame with staged wood, four planks free");
            Check(village.Villagers==6 && village.Beds==6 && village.ValidHomes() &&
                village.Sites.Count(s=>s.Occupants>0)==2,"six neighbours in two cottages");
            Check(village.Plots.Any(p=>p.Crop==Crop.Turnip && p.Ripe) && village.ValidCrops() &&
                village.CanPlace(Kind.Woodcutter,-5,0),"garden and timber site");
            Check(village.Steward==-1 && village.SquareOpen && village.BedGoal==32 && SettlementCheckpoint.Accepts(village,true),"planner pending");
            var restored=BreadRouteChecks.Copy(village);
            Check(restored.SetPlanning(mayor) && restored.TakeControl(restored.Player),"choose planner and guide Runa");
            restored=BreadRouteChecks.Copy(restored);
            Check(restored.Planning==mayor && restored.GuidingHero,"planner survives recovery");
            restored.Tick(Town.DaySeconds-restored.DayTick/20,busy:true);
            Check(restored.Sites.Any(s=>s.X==frame.X && s.Z==frame.Z && s.Complete) &&
                restored.Beds>=8 && SettlementCheckpoint.Accepts(restored,false),"builders finish the frame");
            Check(restored.Yesterday.Diners==6 && restored.Yesterday.Fed==6 && restored.ValidHomes() &&
                restored.ValidEconomy(),"six served on first night away");
            var solo=Town.NewJourney(seed,mode);
            Check(solo.Villagers==0 && solo.Sites.Count==0 && solo.GuidingHero,"solo remains independent");
        }
    }

    static void CheckRestorations()
    {
        var choices=new[]{Restoration.Mill,Restoration.Field,Restoration.Crossing};
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        foreach(var first in choices)
        foreach(var second in choices.Where(c=>c!=first))
        {
            bool delegated=second==Restoration.Crossing;
            var t=Town.InhabitedVillage(9,mode,delegated);
            int bridges=t.Bridges.Count;
            Check(t.RestorationAdvice().Pick==Restoration.Mill,"Marta suggests mill");
            foreach(var order in new[]{first,second,choices.Single(c=>c!=first && c!=second)})
            {
                string issue=t.RestorationIssue(order);
                Check(t.RestoreWorks(order),$"{mode} {first}/{second} cannot restore {order}: {issue}");
                Check(SettlementCheckpoint.Accepts(t,true),"restoration checkpoint "+order);
                t=BreadRouteChecks.Copy(t);
                Check(!t.RestoreWorks(order),"one recovered board per project");
            }
            Check(t.Available(Good.Plank)==2 && t.Available(Good.Stone)==0 && t.CanPlace(Kind.Woodcutter,-5,0),
                "woodcutter reserve and yard");
            if(!delegated) Check(t.Place(Kind.Woodcutter,-5,0),"order timber supply");
            t.Tick(Town.DaySeconds-t.DayTick/20);
            Check(t.Bridges.Count==bridges+1 && t.Sites.Any(s=>s.Kind==Kind.Farm && s.Complete && s.Extended) &&
                t.Sites.Any(s=>s.Kind==Kind.Sawmill && s.Complete && t.MillBank(s.X,s.Z)!=0) &&
                t.Yesterday.Goods[(int)Good.Grain].Made>0 && t.Yesterday.Goods[(int)Good.Plank].Made>0 &&
                SettlementCheckpoint.Accepts(t,true),"working farm, river mill and extra crossing "+mode);
        }
        var poor=Town.InhabitedVillage(17,Difficulty.Normal,true);
        poor.SetStock(Good.Stone,0);
        Check(choices.All(c=>!poor.RestoreWorks(c)) && poor.OldWorks==Restoration.All &&
            poor.Available(Good.Plank)==4 && poor.BridgeBuilder==null,"no charge without stone");
        poor.OldWorks=(Restoration)32;
        Check(!SettlementCheckpoint.Accepts(poor,true),"reject unknown work");
        Check(Town.NewJourney().RestorationAdvice().Pick==Restoration.None,"solo has no orders");
    }

    public static void Run()
    {
        CheckRestorations();
        CheckInhabitedStart();
        var small=Town.EstablishedVillage();
        var busy=Town.BuildingRush();
        var city=Town.ElectricVillage();
        foreach(var village in new[]{small,busy,city})
            Check(village.OpenMeadow && village.FoundedVillage && village.ValidSquare() &&
                village.ValidHomes(),"founded River Meadow with valid homes and square");
        CheckHarvest(Town.EstablishedVillage());
        CheckHarvest(Town.BuildingRush());
        Check(small.Steward==-1 && !small.Planning && small.Villagers==4 && small.Beds==6 && small.ValidHomes() && small.ValidSquare() &&
            small.Sites.Exists(s=>s.Kind==Kind.Farm && s.Complete) &&
            small.Sites.Exists(s=>s.Kind==Kind.Sawmill && s.Complete),"established suppliers before any mayor choice");
        Check(small.Appoint(0),"appoint after entry");
        small.Tick(120);
        Check(small.SquareOpen && small.BedGoal==32,"planning continues");
        var orders=busy.Sites.Where(s=>!s.Complete).ToArray();
        Check(!busy.StressTest && busy.Planning && busy.Villagers==busy.Capacity && busy.Beds==32 &&
            busy.ValidHomes() && orders.Length==12 && busy.Workers.Count(w=>w.Task==Work.Out)>1,"construction load");
        busy.Tick(120);
        Check(orders.All(s=>s.Complete) && busy.ValidEconomy(),"finish twelve orders");
        var factory=city.Machines.Single(m=>m.Kind==Machine.Factory);
        var battery=city.Machines.Single(m=>m.Kind==Machine.Battery);
        var grid=city.PowerGrid();
        Check(!city.StressTest && city.Villagers==4 && !city.Planning && city.Sites.Count==3 && grid.Groups==1 && grid.Leads.Count==1 &&
            city.Sites.Exists(s=>s.Kind==Kind.Sawmill && s.Motor) && city.Machines.All(m=>grid.GroupAt(m.X,m.Z)==0) &&
            city.Turbines.Count==3 && city.MachineRunning(factory) && factory.Ticks>0 &&
            city.ValidPoles() && city.ValidMachines() && city.ValidPower(),"connected and drawing power");
        int charge=battery.Charge, gears=city.Gears;
        city.Tick(1.75f);
        Check(factory.Boards>0 && battery.Charge>charge,"produce boards and bank surplus");
        city.Tick(30);
        Check(city.Gears>gears && city.ValidMachines() && city.ValidEconomy(),"workshop completes gear");
        Console.WriteLine("Passed established, construction and electric scenarios.");
    }

    static void CheckHarvest(Town t)
    {
        CheckFarmSpace(t);
        Check(t.ValidFields() && t.ValidForaging(),"valid starting land orders");
        foreach(var farm in t.Sites.Where(s=>s.Kind==Kind.Farm))
        {
            Check(farm.Field.Length>=6 && farm.Field.All(p=>!t.CanRoad(p.X,p.Z)),"protect the plot including pending construction");
            Check(!farm.Complete || farm.Beds.Any(b=>b==Site.Ripe) && farm.Beds.Any(b=>b>0 && b<Site.Ripe),"staggered crop");
        }
        var hut=t.Sites.Single(s=>s.Kind==Kind.Forager);
        Check(hut.Patches.Count>=6 && hut.Patches.Any(p=>p.Ripe),"bushes ready for picking");
        bool sow=false, harvest=false, sheaf=false, picking=false, delivered=false;
        for(int i=0;i<480;i++)
        {
            t.Tick(.25f);
            delivered|=t.Berries>0; // Supper can consume the whole delivery.
            foreach(var w in t.Workers)
            {
                sow|=w.Task==Work.Sow;
                harvest|=w.Task==Work.Harvest;
                sheaf|=w.Task==Work.CarrySheaf;
                picking|=w.Task==Work.Forage && w.Basket;
            }
        }
        Check(sow && harvest && sheaf && t.Sites.Any(f=>f.Kind==Kind.Farm && f.MadeToday>0),"plant and bring grain to the gate");
        Check(picking && delivered && hut.Patches.Any(p=>!p.Pending && p.Age>0 && !p.Ripe),"pick, deliver and regrow berries");
        Check(t.ValidFields() && t.ValidForaging(),"working field and bush orders");
    }
}
