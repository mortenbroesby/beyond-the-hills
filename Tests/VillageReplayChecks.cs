using System;
using System.Linq;
using Hills;

static class VillageReplayChecks
{
    internal static void Run()
    {
        foreach(int count in new[]{8,32})
        foreach(int route in new[]{0,2,-1})
        {
            var expected=new VillageRun(count,route).Steps(null).ToArray();
            foreach(string line in expected) Console.WriteLine(line);
            for(int repeat=0;repeat<2;repeat++)
                if(!new VillageRun(count,route).Steps(BreadRouteChecks.Copy).SequenceEqual(expected))
                    throw new Exception($"Village restore differed at {count} route {route}");
        }
    }
}
