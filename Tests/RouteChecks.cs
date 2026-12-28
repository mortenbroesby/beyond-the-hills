using System;
using System.Collections.Generic;
using System.Diagnostics;
using Hills;

namespace Hills
{
    // Tests compile alongside the simulation. Keep private route access out of the player API.
    public partial class Town
    {
        internal void CheckVisitChoices()
        {
            // CrowdedValley has two equidistant cottage gates west and east of the hall.
            int west=Sites.FindIndex(s=>s.GateX==-4 && s.GateZ==1);
            int east=Sites.FindIndex(s=>s.GateX==4 && s.GateZ==1);
            var guest=Workers[0];
            guest.X=HomeX;
            guest.Z=HomeZ;
            foreach(var site in Sites) site.ResidentFaces=0;
            void Expect(int budget,int gate,int pause,int at=-1,int shared=0)
            {
                DayTick=SupperTick-1-budget;
                var plan=PlanVisit(guest,at,shared);
                if(plan.Gate!=gate || plan.Pause!=pause)
                    throw new Exception($"Visit budget {budget} expected {gate}/{pause}, got {plan.Gate}/{plan.Pause}");
            }
            int back=ReturnTicks(Sites[west]);
            Expect(back+ShortRest-1,0,0,west);
            Expect(back+ShortRest,west,ShortRest,west);
            Expect(back+FullRest-1,west,ShortRest,west);
            Expect(back+FullRest,west,FullRest,west);
            Expect(600,west,FullRest);
            Workers[1].Task=Work.Visit;
            Workers[1].SiteIndex=west;
            Expect(600,east,FullRest);
            Expect(600,west,FullRest,shared:west);
            Sites[west].Suspended=true;
            Expect(600,0,0,shared:west);
        }

        internal void CheckGrades()
        {
            for(int z=-MapRadius;z<=MapMaxCoord;z+=7)
                for(int x=-MapRadius;x<MapMaxCoord;x+=3)
                {
                    int a=Cell(x,z), b=Cell(x+1,z);
                    if(Land.Climb(a,b)!=Land.Climb(x,z,x+1,z) || Land.Climb(b,a)!=Land.Climb(x+1,z,x,z))
                        throw new Exception("Uphill cost changed");
                }
        }

        internal void CheckMovedWall()
        {
            Workers.Clear();
            var walker=new Worker { X=-8,Z=0 };
            Workers.Add(walker);
            var house=new Site { Kind=Kind.Cottage,X=-4,Z=0,Complete=true };
            Sites.Add(house);
            SpaceWorkers(false);
            if(walker.FootX!=-8 || walker.FootZ!=0) throw new Exception("Open lane displaced a walker");
            house.X=-8;
            SpaceWorkers(false);
            if(Body(house.X,house.Z,house.Facing,house.Kind).CrowdsWall(walker.FootX,walker.FootZ))
                throw new Exception("Ignored a moved wall with unchanged site count");
        }

        internal void CheckTrip(int x, int z, string expected, bool stroll = false)
        {
            int from = Cell(0, 1);
            var path = new List<int>();
            int cost = Route(from, Cell(x, z), path, stroll);
            var steps = new char[path.Count];
            for (int i = 0; i < path.Count; i++)
            {
                steps[i] = (path[i] - from) switch
                {
                    1 => 'E', -1 => 'W', Width => 'N', -Width => 'S',
                    Width+1 => 'A', -Width-1 => 'B', Width-1 => 'C', 1-Width => 'D',
                    _ => throw new Exception("Non-adjacent step")
                };
                from = path[i];
            }
            string actual = cost + ":" + new string(steps);
            if (actual != expected)
                throw new Exception($"{Map} to ({x},{z}) expected {expected}, got {actual}");
        }
    }
}

static class RouteChecks
{
    public static void Verify()
    {
        Town.CrowdedValley().CheckVisitChoices();
        foreach(var map in Enum.GetValues<Valley>()) Town.NewValley(0,map).CheckGrades();
        // Original SortedSet routes, with A/B/C/D denoting NE/SW/NW/SE.
        foreach (var (map, distant) in new[]
        {
            (Valley.Meadow, "1502:WWWWWWWCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCWCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCWWWWWCCWWCWWWWWWWWWWWWWWWWWWWCC"),
            (Valley.Pine, "1610:WWBBBBWBSWWWCCCCCCWCCCCCCNCCCCCCCCCNCCCCCCCCCCCCCCCCNCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCWCWCWCWWWWWWWWWWWWWWWWCCCCCCC"),
            (Valley.Crown, "1522:WWWWWWWCCCCCCCCCCCCCCCWCWWWWCCCCCCCCCCCCCCCCNNCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCCWCCCCWWCCCWWWWWWWWWWWWWWWWWWWWW"),
        })
        {
            var town = Town.NewValley(0, map, Difficulty.Easy);
            town.CheckTrip(-116, 83, distant);
            town.CheckTrip(3, 1, "27:EEE");
        }
        var meadow = new Town();
        meadow.CheckTrip(3, 3, "35:EAA");
        meadow.CheckTrip(0, -3, "67:WWSSSDE");
        meadow.CheckTrip(0, 0, "-1:");
        meadow.CheckTrip(10, 0, "-1:");
        meadow.Bridges.Add(meadow.CrossingZ);
        meadow.CheckTrip(10, 0, "94:EEDEEEEEEE");
        meadow.CheckTrip(3, 3, "57:AAE", true);
        var preview = meadow.PlanRoad(0, 1, 3, 3);
        meadow.CheckTrip(3, 3, "35:EAA");
        if (!meadow.BuildRoad(0, 1, 3, 3) || meadow.TravelTime(0, 1, 3, 3) != preview.TripSeconds)
            throw new Exception("Committed road differs from preview");
        meadow.CheckTrip(3, 3, "35:EAA");
        new Town().CheckMovedWall();
    }

    public static void Measure()
    {
        foreach (Valley map in Enum.GetValues<Valley>())
        {
            var town = Town.NewValley(0, map, Difficulty.Easy);
            Sample(town, 3, 1, 5000);
            Sample(town, -116, 83, 3);
        }
    }

    static void Sample(Town town, int x, int z, int count)
    {
        float cost = town.TravelTime(0, 1, x, z);
        if (cost <= 0) throw new Exception("Unreachable benchmark trip");
        var times = new double[5];
        var bytes = new long[5];
        for (int batch = 0; batch < times.Length; batch++)
        {
            long start = GC.GetAllocatedBytesForCurrentThread();
            long clock = Stopwatch.GetTimestamp();
            for (int i = 0; i < count; i++)
                if (town.TravelTime(0, 1, x, z) != cost) throw new Exception("Unstable cost");
            times[batch] = Stopwatch.GetElapsedTime(clock).TotalMilliseconds / count;
            bytes[batch] = (GC.GetAllocatedBytesForCurrentThread() - start) / count;
        }
        Array.Sort(times);
        Array.Sort(bytes);
        Console.WriteLine($"{town.Map} ({x},{z}) cost={cost} median={times[2]:F6} ms {bytes[2]} B/query");
    }
}
