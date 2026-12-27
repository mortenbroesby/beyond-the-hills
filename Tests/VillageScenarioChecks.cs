using System;
using System.Linq;
using Hills;

static class VillageScenarioChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Scenario: "+detail);
    }

    public static void Run()
    {
        var small=Town.EstablishedVillage();
        Check(small.Planning && small.Villagers==4 && small.Beds==6 && small.ValidHomes() && small.ValidSquare() &&
            small.Sites.Exists(s=>s.Kind==Kind.Farm && s.Complete) &&
            small.Sites.Exists(s=>s.Kind==Kind.Sawmill && s.Complete),"established suppliers");
        small.Tick(120);
        Check(small.SquareOpen && small.BedGoal==32,"planning continues");
        var busy=Town.BuildingRush();
        var orders=busy.Sites.Where(s=>!s.Complete).ToArray();
        Check(!busy.StressTest && busy.Villagers==busy.Capacity && busy.Beds==32 &&
            busy.ValidHomes() && orders.Length==6 && busy.Workers.Count(w=>w.Task==Work.Out)>1,"construction load");
        busy.Tick(120);
        Check(orders.All(s=>s.Complete) && busy.ValidEconomy(),"finish six orders");
        var city=Town.ElectricVillage();
        var factory=city.Machines.Single(m=>m.Kind==Machine.Factory);
        var battery=city.Machines.Single(m=>m.Kind==Machine.Battery);
        var grid=city.PowerGrid();
        Check(!city.StressTest && city.Villagers==32 && grid.Groups==1 && grid.Leads.Count==1 &&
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
}
