using System;
using Hills;

static class ValleyTests
{
    // Fingerprint every cell as well as both one-dimensional water profiles.
    static ulong Geography(Valley map)
    {
        var t = new Town { Map = map };
        ulong hash = 14695981039346656037UL;
        void Record(int n) => hash = unchecked((hash ^ (uint)n) * 1099511628211UL);
        for (int z = -Town.Radius; z <= Town.MaxCoord; z++)
        {
            Record(t.RiverX(z));
            Record(t.HalfWidth(z));
            Record(t.SeaDistance(z, 0));
            for (int x = -Town.Radius; x <= Town.MaxCoord; x++) Record(t.Rise(x, z));
        }
        return hash;
    }

    public static void Run()
    {
        if (Geography(Valley.Meadow) != 9157444001234891805UL ||
            Geography(Valley.Pine) != 13439328770556472676UL ||
            Geography(Valley.Crown) != 6831923620910009742UL)
            throw new Exception("Original valley geography changed");
        foreach (var (map, logs, stone) in new[] {
            (Valley.Meadow, 0, 0), (Valley.Pine, 3, 0), (Valley.Crown, 0, 2), (Valley.Inlet, 0, 0) })
        {
            var preset = ValleyDefinition.For(map);
            if (preset.Logs != logs || preset.Stone != stone) throw new Exception($"Starting supplies changed on {map}");
        }
        var inlet = Town.NewValley(0, Valley.Inlet, Difficulty.Easy);
        if (inlet.FishingSpot(0, -26) || inlet.MoveTo(0, -26) != "")
            throw new Exception("Inlet shore must be explored on foot");
        for (int i = 0; i < 2000 && inlet.HasTarget; i++) inlet.Tick(.05f);
        if (inlet.HasTarget || !inlet.LevelYard(0, 0) || inlet.SeaDistance(0, -27) != 0 ||
            inlet.CrossingZ != -4 || inlet.TravelTime(0, 1, 0, -26) <= 0 ||
            !inlet.FishingSpot(0, -26))
            throw new Exception("Willow Inlet needs a reachable fishing shore");
        Console.WriteLine("Passed original geography and Willow Inlet shore.");
    }
}
