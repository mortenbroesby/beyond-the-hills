using System;
using Hills;

static void Check(bool success, string message)
{
    if (!success) throw new Exception(message);
}

static void Advance(Economy game, Func<bool> until)
{
    for (int tick = 0; tick < 60 * 150; tick++)
    {
        if (until()) return;
        game.Tick(1d / 60);
        int installed = game.Built[0] + game.Built[1];
        Check(game.Deliveries == installed, "Installed plank count");
        Check(game.Harvested == game.Logs + game.Planks + installed
              + (game.Cargo == "" ? 0 : 1), "Each log or its plank must be in exactly one place");
    }
    throw new Exception("Stalled during " + game.Status);
}

foreach (int site in new[] { 0, 1 })
{
    var town = new Economy { Supply = false };
    Check(town.Active[0] && !town.Active[1], "Initial sites");
    town.Place(1);
    town.Prioritize(site);
    town.Tick(30);
    Check(town.Harvested == 0, "No timber without supply");
    town.Supply = true;
    Advance(town, () => town.Deliveries == 1);
    Check(town.Built[site] == 1, "Priority must change the first recipient");
    town.Supply = false;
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
    Advance(town, () => town.Cargo == cargo && (cargo == "Log" ? town.X > -5 : town.X > 2));
    town.Cancel(0);
    town.Supply = false;
    Check(town.Cargo == cargo, "Cancellation must not teleport cargo");
    Advance(town, () => town.Logs + town.Planks == 1);
    Check(town.X == 0 && town.Z == 1, "Unload at mill");
    town.Place(1);
    Advance(town, () => town.Deliveries == 1);
    Check(town.Built[1] == 1 && town.Harvested == 1, "Reallocate returned goods");
}

var diverted = new Economy();
diverted.Place(1);
Advance(diverted, () => diverted.Cargo == "Plank" && diverted.X > 2);
diverted.Prioritize(1);
Advance(diverted, () => diverted.Deliveries == 1);
Check(diverted.Built[1] == 1 && diverted.Harvested == 1, "Priority change redirects an existing plank");
diverted.Cancel(1);
diverted.Place(1);
Check(diverted.Built[1] == 1, "Installed materials stay on their foundation");

var first = new Economy();
var second = new Economy();
first.Tick(24);
for (int i = 0; i < 720; i++) second.Tick(1d / 30);
Check((first.X, first.Z, first.Deliveries, first.Cargo, first.Status) ==
      (second.X, second.Z, second.Deliveries, second.Cargo, second.Status), "Frame partition");
Console.WriteLine("Passed: priorities, stall/recovery, conservation, cancellation, reuse and replay.");
