using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class PlannerTests
{
    static void Check(bool success, string reason)
    {
        if (!success) throw new Exception(reason);
    }

    static Town Outing(int x, int tick = 480)
    {
        var t = new Town { DayTick = tick-1 };
        t.Sites.Add(new Site { Kind = Kind.Cottage, X = x, Complete = true });
        return t;
    }

    public static void Run()
    {
        var t = Outing(-8);
        t.Sites.Add(new Site { Kind = Kind.Cottage, X = 7, Complete = true });
        t.Tick(.05f);
        int i = t.Workers.FindIndex(w => w.Task == Work.Visit);
        var guest = t.Workers[i];
        Check(guest.SiteIndex == 2, "Cheaper round trip beats the first available gate");
        t.Tick(.15f);
        Check(guest.Steps > 0 && t.BuildRoad(0,1,-8,1), "Decorate the other route mid-step");
        var options = new JsonSerializerOptions { IncludeFields = true };
        string Save(Town town) => JsonSerializer.Serialize(town, options);
        var replay = JsonSerializer.Deserialize<Town>(Save(t), options);
        t.Tick(.65f);
        Check(guest.SiteIndex == 2 && guest.X > 1, "Decorative paving preserves the destination and direction");
        t.Tick(5.5f);
        Check(guest.Timer > 60 && guest.Status.Contains("Resting"), "Take a full break when time allows");
        t.Tick(7);
        replay.Tick(13.15f);
        Check(Save(t) == Save(replay), "Same replan after restoring a pending road change");

        var resident = Outing(6, 1200); // Marta lives in the first cottage.
        resident.Sites.Add(new Site { Kind = Kind.Cottage, X = -5, Complete = true });
        resident.Tick(.05f);
        Check(resident.Workers[0].SiteIndex == 1, "A modest detour to rest at home");
        Check(resident.BuildRoad(-5,1,0,1), "Road arrives before departure");
        resident.Tick(.05f);
        Check(resident.Workers[0].SiteIndex == 1, "Paving does not lure a resident away from home");

        var late = Outing(-6, 3120); // 280 ticks left, including 180 walking.
        late.Tick(91*.05f);
        var visitor = late.Workers.Single(w => w.Task == Work.Visit);
        Check(visitor.Timer == 60 && visitor.Status.Contains("Brief"), "Return leg leaves only a brief visit");
        late.Tick(7.5f);
        Check(visitor.Task == Work.Idle && visitor.X == 0 && late.DayTick < Town.SupperTick, "Return before supper");
        var far = Outing(-8, 3120);
        far.Tick(.05f);
        Check(far.Workers.All(w => w.Task == Work.Idle), "Decline a trip with no feasible return");
        Console.WriteLine("Passed outing costs, decorative roads, replay, short visit and supper deadline.");
    }
}
