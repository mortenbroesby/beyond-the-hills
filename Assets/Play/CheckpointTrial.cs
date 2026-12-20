#if UNITY_EDITOR || VALLEY_PROFILE
using System;
using System.Text;
using UnityEngine;

namespace Hills
{
    // Same deterministic settlement for the Editor and packaged restart checks.
    public static class CheckpointTrial
    {
        public static void Require(bool ok, string issue)
        {
            if (!ok) throw new InvalidOperationException(issue);
        }

        public static ValleySave Developed()
        {
            var town = Town.NewValley(7, Valley.Meadow, Difficulty.Easy);
            Require(town.MoveTo(-116,83) == "", "Cannot start checkpoint walk");
            for (int i=0; i<12000 && town.HasTarget; i++) town.Tick(.05f);
            Require(!town.HasTarget && town.BuildRoad(-116,83,-115,83), "Cannot pave distant road");
            town.Tick(300);
            Require(town.Sites.Count >= 8 && town.Workers[0].Add(Good.Grain, 20), "Cannot stock settlement");
            return new ValleySave { Town=town, X=-116, Z=83, Size=8, Seconds=400 };
        }

        public static void Expand(Town town)
        {
            // Synthetic long-term pressure. Use legal yards without waiting for construction.
            Array.Fill(town.Discovered, -1);
            for (int z=-330; z<=330 && town.Sites.Count<750; z+=2)
            for (int x=-330; x<=330 && town.Sites.Count<750; x+=2)
                town.Place(Kind.Cottage,x,z);
            Require(town.Sites.Count==750,"Legal yards "+town.Sites.Count);
        }

        public static int Bytes(string text) => Encoding.UTF8.GetByteCount(text);
    }
}
#endif
