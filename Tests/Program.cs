using System;
using System.Linq;
using Hills;

static void Check(bool success, string message)
{
    if (!success) throw new Exception(message);
}

static void Verify(Economy game)
{
    int installed = game.Built.Sum();
    Check(game.Deliveries == installed, "Installed plank count");
    Check(game.Workers.All(w => w.Cargo is "" or "Log" or "Plank"), "One cargo per carrier");
    int loads = game.Workers.Count(w => w.Cargo != "");
    Check(game.Harvested == game.Logs + game.Planks + installed + loads, "Each unit in one place");
    Check(game.Workers.Count(w => w.Status == "Sawing a plank") <= 1, "Single saw");
    for (int site = 0; site < 2; site++)
    {
        int assigned = game.Workers.Count(w => w.Destination == site);
        Check(game.Active[site] || assigned == 0, "No suspended deliveries");
        Check(assigned + game.Built[site] <= Economy.Required, "No duplicate reservation");
    }
}

static void Advance(Economy game, Func<bool> until)
{
    for (int tick = 0; tick < 60 * 150; tick++)
    {
        if (until()) return;
        game.Tick(1d / 60);
        Verify(game);
    }
    throw new Exception("Stalled during " + string.Join(", ", game.Workers.Select(w => w.Status)));
}

var crew = new Economy();
var initial = crew.Workers.ToArray();
Check(initial.Select(w => w.Name).SequenceEqual(new[] { "Marta", "Liv", "Erik" }), "Named residents");
crew.Tick(1);
Check(initial[0].IsWalking && !initial[1].IsWalking && !initial[2].IsWalking, "Staggered starts");
Advance(crew, () => crew.Carried("Log") >= 2);
Advance(crew, () => crew.Carried("Plank") >= 2);
Advance(crew, () => crew.Deliveries == 3);
crew.Tick(30);
Check(initial.SequenceEqual(crew.Workers), "Persistent identities");
Check(crew.Harvested == 3 && crew.Built[1] == 0, "No timber beyond one order");

foreach (int site in new[] { 0, 1 })
{
    var town = new Economy { Supply = false };
    Check(town.Active[0] && !town.Active[1], "Initial sites");
    town.Place(1);
    town.Prioritize(site);
    town.Tick(30);
    Check(town.Harvested == 0, "No timber without supply");
    town.Supply = true;
    Advance(town, () => town.Harvested == 1);
    town.Supply = false;
    Advance(town, () => town.Deliveries == 1);
    Check(town.Built[site] == 1, "Priority must change the first recipient");
    town.Tick(30);
    Check(town.Deliveries == 1 && town.Harvested == 1, "Stall with unfinished job");
    town.Supply = true;
    Advance(town, () => town.Built[site] == 3);
    Check(town.Deliveries == 3, "Finish priority site first");
    Advance(town, () => town.Deliveries == 6);
    town.Tick(30);
    Check(town.Harvested == 6, "No production without demand");
}

foreach (string cargo in new[] { "Log", "Plank" })
{
    var town = new Economy();
    Advance(town, () => town.Carried(cargo) == 2);
    int harvested = town.Harvested;
    town.Cancel(0);
    town.Supply = false;
    Check(town.Carried(cargo) == 2, "Cancellation must not teleport cargo");
    Advance(town, () => town.Logs + town.Planks == harvested);
    Check(town.Deliveries == 0, "Unload at mill");
    town.Place(1);
    Advance(town, () => town.Deliveries == harvested);
    Check(town.Built[1] == harvested && town.Harvested == harvested, "Reallocate returned goods");
}

var diverted = new Economy();
diverted.Place(1);
Advance(diverted, () => diverted.Carried("Plank") == 2);
diverted.Prioritize(1);
Check(diverted.Workers.Count(w => w.Status == "Returning plank") == 2, "Reassign both reservations");
Advance(diverted, () => diverted.Deliveries == 1);
Check(diverted.Built[1] == 1, "New priority");
diverted.Cancel(1);
diverted.Place(1);
Check(diverted.Built[1] == 1, "Installed materials stay on their foundation");
Advance(diverted, () => diverted.Deliveries == 6);
Check(diverted.Harvested == 6, "No excess harvest after disruption");

// Exercise changes during harvest, sawing, delivery and the empty return.
var random = new Random(87);
for (int run = 0; run < 10; run++)
{
    var town = new Economy();
    for (int tick = 0; tick < 2400; tick++)
    {
        if (tick % 73 == 0)
        {
            int site = random.Next(2);
            switch (random.Next(4))
            {
                case 0: town.Cancel(site); break;
                case 1: town.Place(site); break;
                case 2: town.Prioritize(site); break;
                case 3: town.Supply = !town.Supply; break;
            }
        }
        town.Tick(1d / 60);
        Verify(town);
    }
    town.Place(0);
    town.Place(1);
    town.Supply = true;
    Advance(town, () => town.Deliveries == 6);
    Check(town.Harvested == 6, "Recovery after repeated disruptions");
}

var first = new Economy();
var second = new Economy();
first.Tick(12);
for (int i = 0; i < 360; i++) second.Tick(1d / 30);
Check(first.Harvested == second.Harvested && first.Deliveries == second.Deliveries, "Replay totals");
foreach (var (a,b) in first.Workers.Zip(second.Workers))
    Check((a.X, a.Z, a.Cargo, a.Status) == (b.X, b.Z, b.Cargo, b.Status), "Frame partition");
Console.WriteLine("Passed: shared workers, reservations, priorities, stall/recovery, conservation, cancellation, reuse and replay.");
