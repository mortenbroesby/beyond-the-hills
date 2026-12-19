using System;
using System.Collections.Generic;

namespace Hills
{
    [Serializable]
    public sealed class WildFind
    {
        public int X, Z;

        // Longer walks yield more grain. Crossing the river rewards fir planting.
        public int GrainSeeds => 2 + (Math.Abs(X) + Math.Abs(Z)) / 10;
        public int FirSeeds => X > 8 ? 3 : 1;
    }

    public partial class Town
    {
        // The remaining finds are part of the checkpoint, including an empty valley.
        public List<WildFind> Finds = new List<WildFind>
        {
            new WildFind { X = -3, Z = -3 },
            new WildFind { X = 3, Z = 7 },
            new WildFind { X = -12, Z = 6 },
            new WildFind { X = -15, Z = -10 },
            new WildFind { X = 12, Z = 3 },
            new WildFind { X = 15, Z = -9 },
            new WildFind { X = 19, Z = 13 }
        };

        public WildFind FindAt(int x, int z)
        {
            foreach (WildFind find in Finds)
                if (find.X == x && find.Z == z) return find;
            return null;
        }

        public void Gather(Worker w, WildFind find)
        {
            if (find == null || Controlled < 0 || Workers[Controlled] != w || w.Task != Work.Manual ||
                w.X != find.X || w.Z != find.Z || !Finds.Remove(find)) return;
            FoundSeeds = true;
            GrainSeeds += find.GrainSeeds;
            FirSeeds += find.FirSeeds;
            w.Status = $"Found {find.GrainSeeds} grain and {find.FirSeeds} fir seeds";
        }
    }
}
