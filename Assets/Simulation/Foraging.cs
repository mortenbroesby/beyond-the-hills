using System;
using System.Collections.Generic;

namespace Hills
{
    [Serializable]
    public sealed class WildFind
    {
        public int X, Z;

        // Longer walks yield more grain.
        public int GrainSeeds => 2 + Math.Min(6,(Math.Abs(X) + Math.Abs(Z)) / 10);
        public int FirSeeds => 1;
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

        // Only a picked-clean valley gets a new patch at dawn. The stride is
        // coprime to Width², so each day's search visits every cell at most once.
        void RenewWildSeeds()
        {
            if (Finds.Count != 0) return;
            int stride = Width * 17 + 13;
            int cell = (int)((long)Day * stride % Cells);
            for (int i = 0; i < Cells; i++, cell = (cell + stride) % Cells)
            {
                int x = CellX(cell), z = CellZ(cell);
                var area = StepArea(x, z);
                if (Math.Abs(x) + Math.Abs(z) < 6 || Occupied(area) || Claimed(x, z)) continue;
                if (Recoveries.Exists(r => r.X == x && r.Z == z)) continue;
                if (Workers.Exists(w => area.Contains(Fine(w.X), Fine(w.Z)) ||
                    area.Contains(Fine(w.FootX), Fine(w.FootZ)) ||
                    (w.Steps > 0 && w.Path[w.Cursor] == cell) ||
                    (w.Task == Work.Recover && w.PickupX == x && w.PickupZ == z))) continue;
                if (TravelTime(0, 1, x, z) < 0) continue;
                Finds.Add(new WildFind { X = x, Z = z });
                return;
            }
        }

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
            if (Independent) GardenSeeds += find.GrainSeeds;
            GrainSeeds += find.GrainSeeds;
            FirSeeds += find.FirSeeds;
            w.Status = $"Found {find.GrainSeeds} grain and {find.FirSeeds} fir seeds";
        }
    }
}
