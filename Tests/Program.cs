using System;
using System.Linq;
using System.Text.Json;
using Hills;

static void Check(bool success, string message)
{
    if (!success) throw new Exception(message);
}
static void Until(Town t, Func<bool> test)
{
    for (int i = 0; i < 12000; i++)
    {
        if (test()) return;
        t.Tick(.05f);
        Check(t.Stock.All(g => g >= 0), "Negative stock");
    }
    throw new Exception("Stalled: " + string.Join(", ", t.Sites.Select(s => s.Status)));
}

var town = new Town();
Check(town.Stock[(int)Good.Plank] == 3 && town.Stock[(int)Good.Stone] == 2, "Starting supplies");
Check(!town.Place(Kind.Farm, 1, 1) && !town.Place(Kind.Quarry, 7, 0), "Invalid parcels");
Check(town.Place(Kind.Bakery, 5, 4), "Order bakery");
Until(town, () => town.Carried(Good.Plank) == 1);
town.Suspend(1);
Check(town.Carried(Good.Plank) == 1, "Teleport on suspension");
Until(town, () => town.Stock[(int)Good.Plank] == 3);
town.Suspend(1);
Until(town, () => town.Sites[1].Complete);
Check(town.Place(Kind.Farm, 0, -5), "Farm");
town.Tick(60);
Check(!town.Sites[2].Complete && town.Stock[(int)Good.Plank] == 2, "Protect timber startup");
Check(town.Place(Kind.Woodcutter, -7, 4) && town.Place(Kind.Sawmill, -4, -1), "Timber works");
Check(town.Place(Kind.Windmill, 5, -4) && town.Place(Kind.Quarry, -9, -5), "Stone and grain");
town.Prioritize(5);
Until(town, () => town.Carried(Good.Log) > 0);

var options = new JsonSerializerOptions { IncludeFields = true, IgnoreReadOnlyProperties = true };
string Save(Town t) => JsonSerializer.Serialize(t, options);
var copy = JsonSerializer.Deserialize<Town>(Save(town), options);
town.Tick(15);
for (int i = 0; i < 300; i++) copy.Tick(.05f);
Check(Save(town) == Save(copy), "Mid-route save diverged");
Until(town, () => town.Stock[(int)Good.Bread] >= 4);
Check(town.Sites.All(s => s.Complete), "All workshops constructed");
Check(town.Recipe, "Four loaves unlock biscuits");
town.BakeBiscuits = true;
Until(town, () => town.Stock[(int)Good.Biscuit] > 0);
var road = new Town();
float slow = road.TravelTime(0, 1, 6, 1);
Check(road.BuildRoad(0, 1, 6, 1) && road.Road(4, 1) && road.TravelTime(0, 1, 6, 1) < slow, "Road cost");
Check(!road.BuildRoad(1, 0, -1, 0) && !road.Road(1, 0), "Invalid road rollback");
foreach (int target in new[] { 1, 2 })
{
    var t = new Town();
    t.Place(Kind.Farm, -5, 0);
    t.Place(Kind.Quarry, 5, 0);
    t.Prioritize(target);
    Until(t, () => t.Sites[target].Complete);
    Check(t.Sites[3 - target].Planks == 0, "Priority must change the recipient of the unprotected plank");
}

int Arrival(bool shortcut)
{
    var t = new Town();
    t.Place(Kind.Woodcutter, 6, 0);
    t.Tick(.5f);
    if (shortcut) Check(t.BuildRoad(0, 1, 6, 1), "Mid-haul road");
    for (int tick = 0; tick < 200; tick++)
    {
        t.Tick(.05f);
        Check(t.Available(Good.Plank) + t.Carried(Good.Plank) + t.Sites[1].Planks == 3, "Plank on the road");
        if (t.Sites[1].Planks == 1)
        {
            Check(t.Worn(5, 1) > 0, "Path records traffic");
            return tick;
        }
    }
    throw new Exception("Plank did not arrive");
}
Check(Arrival(true) < Arrival(false), "Road must shorten a real delivery");

var salvaged = new Town();
salvaged.Place(Kind.Bakery, -8, -4);
Until(salvaged, () => salvaged.Sites[1].Stones == 1);
salvaged.Cancel(1);
Check(salvaged.Available(Good.Plank) == 2 && salvaged.Reserved(Good.Plank) == 1, "Staged goods wait at cancelled gate");
for (int i = 0; i < 1000; i++)
{
    salvaged.Tick(.05f);
    foreach (Good g in new[] { Good.Stone, Good.Plank })
        Check(salvaged.Available(g) + salvaged.Reserved(g) + salvaged.Carried(g) == (g == Good.Plank ? 3 : 2), "Custody on cancellation");
}
Check(salvaged.Available(Good.Plank) == 3 && salvaged.Available(Good.Stone) == 2, "Salvage arrived");

var village = new Town();
village.Stock[(int)Good.Bread] = 3;
village.Tick(.05f);
Check(!village.Recipe, "Three loaves leave recipe locked");
village.Stock[(int)Good.Bread]++;
village.Tick(.05f);
Check(village.Recipe && village.Available(Good.Bread)==4, "Unlock only once and keep the bread");
village.Take(Good.Bread, 2);
village.Tick(.05f);
Check(village.Recipe, "Recipe survives spending");
Console.WriteLine("Passed settlement production, bakery unlock, shortage, suspension, roads and save replay.");

var reach = new Town();
Check(reach.Place(Kind.Woodcutter, 20, -14), "Build a logging camp across the river");
Check(!reach.Place(Kind.Farm, 8, 2) && !reach.Place(Kind.Farm, -24, 0), "Leave river and border clear");
Check(!reach.BuildRoad(5, 3, 11, 3) && !reach.Road(5, 3), "No roads through water");
Check(reach.BuildRoad(5, 0, 11, 0), "Road across bridge");
Until(reach, () => reach.Workers.Any(w => w.X==8 && w.Z==0 && w.Cargo==Good.Plank));
Until(reach, () => reach.Available(Good.Log)>0);
Check(reach.Place(Kind.Farm,-23,23), "Far corner");
Until(reach, () => reach.Available(Good.Grain)>0);
Console.WriteLine("Passed distant construction, bridge crossing and deliveries.");
var legacy=new Town { Roads=new bool[361], Traffic=new int[361] };
legacy.Roads[201]=true;
legacy.Traffic[201]=5;
legacy.Workers[0].Path.Add(201);
Check(legacy.ExpandLegacyMap() && legacy.Road(0,1) && legacy.Worn(0,1)==5 &&
    legacy.Workers[0].Path[0]==Town.Radius+(Town.Radius+1)*Town.Width, "Old roads, traffic and paths remapped");
