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

    static Town Outing(int x, int tick = 420)
    {
        var t = new Town { DayTick = tick-1 };
        t.Sites.Add(new Site { Kind = Kind.Cottage, X = x, Complete = true });
        return t;
    }

    public static void Run()
    {
        var t = Outing(6);
        t.Sites.Add(new Site { Kind = Kind.Cottage, X = -5, Complete = true });
        t.Tick(.05f);
        int i = t.Workers.FindIndex(w => w.Task == Work.Visit);
        var guest = t.Workers[i];
        Check(guest.SiteIndex == 2, "Cheaper round trip beats the first available gate");
        t.Tick(.15f);
        Check(guest.Steps > 0 && t.BuildRoad(-1,1,6,1), "Build a faster route mid-step");
        var options = new JsonSerializerOptions { IncludeFields = true };
        string Save(Town town) => JsonSerializer.Serialize(town, options);
        var replay = JsonSerializer.Deserialize<Town>(Save(t), options);
        t.Tick(.4f);
        Check(guest.SiteIndex == 1 && guest.X > -1 && guest.X < 0, "Change destination at the next node");
        t.Tick(1.5f);
        Check(guest.Timer > 60 && guest.Status.Contains("Resting"), "Take a full break when time allows");
        t.Tick(7);
        replay.Tick(8.9f);
        Check(Save(t) == Save(replay), "Same replan after restoring a pending road change");

        var resident = Outing(6, 700); // Marta lives in the first cottage.
        resident.Sites.Add(new Site { Kind = Kind.Cottage, X = -5, Complete = true });
        resident.Tick(.05f);
        Check(resident.Workers[0].SiteIndex == 1, "A modest detour to rest at home");
        Check(resident.BuildRoad(-5,1,0,1), "Road arrives before departure");
        resident.Tick(.05f);
        Check(resident.Workers[0].SiteIndex == 2, "Reconsider a planned trip before the first step");

        var late = Outing(-5, 3220); // 180 ticks left, including 90 walking.
        late.Tick(46*.05f);
        var visitor = late.Workers.Single(w => w.Task == Work.Visit);
        Check(visitor.Timer == 60 && visitor.Status.Contains("Brief"), "Return leg leaves only a brief visit");
        late.Tick(5.5f);
        Check(visitor.Task == Work.Idle && visitor.X == 0 && late.DayTick < Town.SupperTick, "Return before supper");
        var far = Outing(-7, 3220);
        far.Tick(.05f);
        Check(far.Workers.All(w => w.Task == Work.Idle), "Decline a trip with no feasible return");
        Console.WriteLine("Passed outing costs, road replanning, replay, short visit and supper deadline.");
    }
}
