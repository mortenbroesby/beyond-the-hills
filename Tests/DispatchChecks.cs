using System;
using System.Diagnostics;
using System.Text.Json;
using Hills;

static class DispatchChecks
{
    public static void Verify()
    {
        var town = new Town { Priority = 2 };
        town.Recoveries.Add(new Recovery { Good = Good.Stone, X = 3, Z = 1 });
        town.Sites.Add(new Site { Kind = Kind.Cottage, X = -4, Planks = 1, Stones = 2 });
        town.Sites.Add(new Site { Kind = Kind.Cottage, X = 4, Planks = 1, Stones = 2, CrewLimit = 2 });
        town.Workers[2].Learn(Gear.Hammer);
        town.Workers[3].Learn(Gear.Hammer);
        town.Tick(.05f);
        if (town.Workers[0].Task != Work.Recover || town.Workers[2].SiteIndex != 2 ||
            town.Workers[3].SiteIndex != 1 || town.Workers[1].Task != Work.Idle)
            throw new Exception("Recovery, priority or hammer tie order changed");
        town.Tick(.05f);
        if (town.Workers[1].SiteIndex != 2 || town.Workers[4].Task != Work.Idle)
            throw new Exception("Staged crew limits changed");

        var reserved = new Town { Priority = 1 };
        reserved.Sites.Add(new Site { Kind = Kind.Cottage, X = 4, Planks = 1, Stones = 2 });
        reserved.Sites.Add(new Site { Kind = Kind.Sawmill, X = -4, Complete = true });
        reserved.Sites.Add(new Site { Kind = Kind.Woodcutter, Z = 5, Complete = true });
        reserved.Workers[^1].Learn(Gear.Hammer);
        reserved.Tick(.05f);
        if (reserved.Workers[0].SiteIndex != 1 || reserved.Workers[^1].Task != Work.Idle)
            throw new Exception("Reserved hauler took a construction job");
    }

    // Compare the same two minutes of simulation across batches. The larger
    // workforce is synthetic and does not change the playable population.
    public static void Measure()
    {
        var fields = new JsonSerializerOptions { IncludeFields = true, IgnoreReadOnlyProperties = true };
        foreach (int population in new[] { 8, 32 })
        {
            var town = Town.NewValley(7, Valley.Meadow, Difficulty.Easy);
            town.Tick(300);
            while (town.Workers.Count < population)
            {
                int i = town.Workers.Count;
                town.Workers.Add(new Worker { Name = $"Extra {i}", Face = i % 8 });
            }
            string Save(Town value) => JsonSerializer.Serialize(value, fields);
            Town Restore(string json) => JsonSerializer.Deserialize<Town>(json, fields);
            string start = Save(town);
            town.Tick(60);
            town.Tick(0);
            town = Restore(Save(town));
            town.Tick(60);
            string expected = Save(town);
            const int steps = 2400;
            var times = new double[5];
            var bytes = new long[5];
            for (int batch = 0; batch < times.Length; batch++)
            {
                var run = Restore(start);
                long before = GC.GetAllocatedBytesForCurrentThread();
                long clock = Stopwatch.GetTimestamp();
                for (int i = 0; i < steps; i++) run.Tick(.05f);
                times[batch] = Stopwatch.GetElapsedTime(clock).TotalMicroseconds / steps;
                bytes[batch] = (GC.GetAllocatedBytesForCurrentThread() - before) / steps;
                if (Save(run) != expected) throw new Exception("Dispatch diverged after restore");
            }
            Array.Sort(times);
            Array.Sort(bytes);
            Console.WriteLine($"{population} workers, {town.Sites.Count} final sites, {steps} ticks, median {times[2]:F2} us/tick, {bytes[2]} B/tick");
        }
    }
}
