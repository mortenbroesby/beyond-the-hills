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
        for (int z = -t.MapRadius; z <= t.MapMaxCoord; z++)
        {
            Record(t.RiverX(z));
            Record(t.HalfWidth(z));
            Record(t.SeaDistance(z, 0));
            for (int x = -t.MapRadius; x <= t.MapMaxCoord; x++) Record(t.Rise(x, z));
        }
        return hash;
    }

    static void CheckPasture()
    {
        var t=Town.NewJourney();
        var ordinary=Town.NewSettlement();
        if(t.Rise(-35,0)!=0 || ordinary.Rise(-35,0)==0)
            throw new Exception("Widen only the solo Meadow floor");
        for(int x=-35;x<=2;x++)
            for(int z=-5;z<=5;z++)
                if(!t.Inside(x,z) || t.Rise(x,z)!=0 || Town.PastureEdge(x,z)>0)
                    throw new Exception("Keep the west-bank field connected and clear of decorative trees");

        foreach(int x in new[] {2,-19,-35})
        {
            if(t.MoveTo(x,1)!="") throw new Exception("Reach the next clearing on foot");
            t.Tick(20);
            if(t.HasTarget || t.CampIssue(x,0)!="") throw new Exception($"No camp at {x},0");
            foreach(int z in new[] {-4,4})
                if(!t.LevelYard(x,z) || t.Occupied(Town.Yard(x,z)))
                    throw new Exception($"No neighbouring workshop yard at {x},{z}");
        }

        if(t.MoveTo(-385,1)!="") throw new Exception("Walk beyond the old Meadow edge");
        t.Tick(240);
        t=BreadRouteChecks.Copy(t);
        if(t.HasTarget || t.Workers[t.Player].X!=-385 || !t.Known(-385,1) || t.Known(-386,1)
            || t.MoveTo(-386,1)=="" || !t.ValidOpening())
            throw new Exception("Recover at the expanded edge without stepping off the map");
    }

    public static void Run()
    {
        if (Geography(Valley.Meadow) != 1159916789515947060UL ||
            Geography(Valley.Pine) != 13439328770556472676UL ||
            Geography(Valley.Crown) != 6831923620910009742UL ||
            Geography(Valley.Inlet) != 5540185373821695356UL)
            throw new Exception("Valley geography changed");
        foreach (var (map, logs, stone) in new[] {
            (Valley.Meadow, 0, 0), (Valley.Pine, 3, 0), (Valley.Crown, 0, 2), (Valley.Inlet, 0, 0) })
        {
            var t = new Town { Map=map };
            int radius=map==Valley.Meadow ? 385 : 345;
            if(!t.Inside(-radius,0) || !t.Inside(radius-1,0) || t.Inside(-radius-1,0) || t.Inside(radius,0)
                || t.TravelTime(-radius,0,-radius-1,0)>=0)
                throw new Exception($"Playable boundary changed on {map}");
            var preset = ValleyDefinition.For(map);
            if (preset.Logs != logs || preset.Stone != stone) throw new Exception($"Starting supplies changed on {map}");
        }
        CheckPasture();
        var inlet = Town.NewValley(0, Valley.Inlet, Difficulty.Easy);
        if (inlet.FishingSpot(0, -26) || inlet.MoveTo(0, -26) != "")
            throw new Exception("Inlet shore must be explored on foot");
        for (int i = 0; i < 2000 && inlet.HasTarget; i++) inlet.Tick(.05f);
        if (inlet.HasTarget || !inlet.LevelYard(0, 0) || inlet.SeaDistance(0, -27) != 0 ||
            inlet.CrossingZ != -4 || inlet.TravelTime(0, 1, 0, -26) <= 0 ||
            !inlet.FishingSpot(0, -26))
            throw new Exception("Willow Inlet needs a reachable fishing shore");
        Console.WriteLine("Passed expanded Meadow, valley boundaries and Willow Inlet shore.");
    }
}
