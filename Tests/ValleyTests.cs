using System;
using Hills;

static class ValleyTests
{
    // Fingerprint every cell as well as both one-dimensional water profiles.
    static ulong Geography(Town t)
    {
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
        const ulong meadow=6496662728918438969UL;
        if (Geography(Town.NewJourney(9))!=meadow ||
            Geography(Town.NewValley(7))!=1159916789515947060UL ||
            Geography(Town.NewVillage(17,Difficulty.Normal))!=meadow)
            throw new Exception("Valley geography changed across starts");
        var t = new Town();
        const int radius=385;
        if(!t.Inside(-radius,0) || !t.Inside(radius-1,0) || t.Inside(-radius-1,0) || t.Inside(radius,0)
            || t.TravelTime(-radius,0,-radius-1,0)>=0)
            throw new Exception("Playable boundary changed");
        if(t.Definition.Logs!=0 || t.Definition.Stone!=0) throw new Exception("Starting supplies changed");
        CheckPasture();
        Console.WriteLine("Passed expanded Meadow and valley boundaries.");
    }
}
