using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Town
    {
        const int Width = 19, Cells = Width * Width;
        public bool[] Roads = new bool[Cells];
        public int[] Traffic = new int[Cells];
        public int MapRevision;

        static bool Inside(int x, int z) => x >= -11 && x <= 7 && z >= -9 && z <= 9;
        static int Cell(int x, int z) => x + 11 + (z + 9) * Width;
        static int CellX(int cell) => cell % Width - 11;
        static int CellZ(int cell) => cell / Width - 9;
        public bool Road(int x, int z) => Inside(x, z) && Roads[Cell(x, z)];
        public int Worn(int x, int z) => Inside(x, z) ? Traffic[Cell(x, z)] : 0;

        public bool BuildRoad(int x1, int z1, int x2, int z2)
        {
            if (!Inside(x1, z1) || !Inside(x2, z2)) return false;
            var cells = new List<int>();
            while (true)
            {
                foreach (Site site in Sites)
                    if (site.X == x1 && site.Z == z1) return false;
                cells.Add(Cell(x1, z1));
                if (x1 != x2) x1 += Math.Sign(x2 - x1);
                else if (z1 != z2) z1 += Math.Sign(z2 - z1);
                else break;
            }
            foreach (int cell in cells) Roads[cell] = true;
            MapRevision++;
            return true;
        }

        // Integer costs keep ties deterministic. Dijkstra visits a maximum of 361 cells.
        int Cost(int cell) => Roads[cell] ? 4 : 9;
        static readonly int[] Directions = { -Width, -1, 1, Width };
        int Route(int start, int end, List<int> path)
        {
            path?.Clear();
            int[] distances = new int[Cells], previous = new int[Cells];
            Array.Fill(distances, int.MaxValue);
            foreach (Site site in Sites) distances[Cell(site.X, site.Z)] = -1;
            distances[start] = 0;
            var frontier = new SortedSet<int> { start };
            while (frontier.Count > 0)
            {
                int entry = frontier.Min;
                frontier.Remove(entry);
                int cell = entry % Cells;
                if (entry / Cells != distances[cell]) continue;
                if (cell == end)
                {
                    if (path != null)
                    {
                        for (int i = end; i != start; i = previous[i]) path.Add(i);
                        path.Reverse();
                    }
                    return distances[cell];
                }
                foreach (int direction in Directions)
                {
                    int next = cell + direction;
                    if (next < 0 || next >= Cells || Math.Abs(CellX(next) - CellX(cell)) > 1) continue;
                    int distance = distances[cell] + Cost(next);
                    if (distance >= distances[next]) continue;
                    previous[next] = cell;
                    distances[next] = distance;
                    frontier.Add(distance * Cells + next);
                }
            }
            return -1;
        }

        public float TravelTime(int x1, int z1, int x2, int z2)
        {
            if (!Inside(x1, z1) || !Inside(x2, z2)) return -1;
            int cost = Route(Cell(x1, z1), Cell(x2, z2), null);
            return cost < 0 ? -1 : cost / 20f;
        }

        bool Walk(Worker w, int x, int z)
        {
            if (w.Steps == 0)
            {
                if (w.X == x && w.Z == z) return true;
                if (w.Revision != MapRevision || w.Cursor >= w.Path.Count)
                {
                    if (Route(Cell((int)w.X, (int)w.Z), Cell(x, z), w.Path) < 0) return false;
                    w.Cursor = 0;
                    w.Revision = MapRevision;
                }
                w.Steps = Cost(w.Path[w.Cursor]);
            }
            int next = w.Path[w.Cursor];
            w.X += (CellX(next) - w.X) / w.Steps;
            w.Z += (CellZ(next) - w.Z) / w.Steps;
            if (--w.Steps > 0) return false;
            w.X = CellX(next);
            w.Z = CellZ(next);
            w.Cursor++;
            Traffic[next]++;
            return w.X == x && w.Z == z;
        }
    }
}
