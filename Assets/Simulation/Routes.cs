using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Town
    {
        public const int Radius = 24, Width = 2*Radius+1, Cells = Width * Width;
        public bool[] Roads = new bool[Cells];
        public int[] Traffic = new int[Cells];
        public int MapRevision;

        // A bit for each traversed edge prevents neighbouring paths from merging into a grid.
        public int[] Links = new int[Cells];
        public int TrailRevision;
        public static bool Inside(int x, int z) => x>=-Radius && x<=Radius && z>=-Radius && z<=Radius && (x!=8 || z==0);
        static int Cell(int x, int z) => x+Radius+(z+Radius)*Width;
        static int CellX(int cell) => cell % Width - Radius;
        static int CellZ(int cell) => cell / Width - Radius;
        public int Edges(int x,int z) => Inside(x,z) ? Links[Cell(x,z)] : 0;

        void Link(int from,int to)
        {
            int bit=to-from==1 ? 0 : to-from==-1 ? 1 : to>from ? 2 : 3;
            Links[from]|=1<<bit;
            Links[to]|=1<<(bit^1);
        }

        public bool ExpandLegacyMap()
        {
            const int old=19;
            if(Roads?.Length!=old*old || Traffic?.Length!=old*old) return false;
            int Convert(int id) => Cell(id%old-11,id/old-9);
            foreach(var worker in Workers)
            {
                if(worker.Path==null || worker.Path.Exists(id=>id<0 || id>=old*old)) return false;
                for(int k=0;k<worker.Path.Count;k++) worker.Path[k]=Convert(worker.Path[k]);
            }
            var roads=Roads; var wear=Traffic;
            Roads=new bool[Cells]; Traffic=new int[Cells]; Links=new int[Cells];
            for(int i=0;i<roads.Length;i++)
            {
                int cell=Convert(i);
                Roads[cell]=roads[i]; Traffic[cell]=wear[i];
                if(!roads[i] && wear[i]==0) continue;
                if(i%old>0 && (roads[i-1] || wear[i-1]>0)) Link(cell,cell-1);
                if(i>=old && (roads[i-old] || wear[i-old]>0)) Link(cell,cell-Width);
            }
            return true;
        }

        public bool Road(int x, int z) => Inside(x, z) && Roads[Cell(x, z)];
        public int Worn(int x, int z) => Inside(x, z) ? Traffic[Cell(x, z)] : 0;

        public bool BuildRoad(int x1, int z1, int x2, int z2)
        {
            if (!Inside(x1, z1) || !Inside(x2, z2)) return false;
            var cells = new List<int>();
            while (true)
            {
                if(!Inside(x1,z1)) return false;
                foreach (Site site in Sites)
                    if (site.X == x1 && site.Z == z1) return false;
                cells.Add(Cell(x1, z1));
                if (x1 != x2) x1 += Math.Sign(x2 - x1);
                else if (z1 != z2) z1 += Math.Sign(z2 - z1);
                else break;
            }
            foreach (int cell in cells) Roads[cell] = true;
            for(int i=1;i<cells.Count;i++) Link(cells[i-1],cells[i]);
            TrailRevision++;
            MapRevision++;
            return true;
        }

        // Integer costs keep ties deterministic. Block the river except at its bridge.
        int Cost(int cell) => Roads[cell] ? 4 : 9;
        static readonly int[] Directions = { -Width, -1, 1, Width };
        int Route(int start, int end, List<int> path)
        {
            path?.Clear();
            int[] distances = new int[Cells], previous = new int[Cells];
            Array.Fill(distances, int.MaxValue);
            foreach (Site site in Sites) distances[Cell(site.X, site.Z)] = -1;
            for(int z=-Radius;z<=Radius;z++) if(z!=0) distances[Cell(8,z)]=-1;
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
                Link(Cell((int)w.X,(int)w.Z),w.Path[w.Cursor]);
                w.Steps = Cost(w.Path[w.Cursor]);
            }
            int next = w.Path[w.Cursor];
            w.X += (CellX(next) - w.X) / w.Steps;
            w.Z += (CellZ(next) - w.Z) / w.Steps;
            if (--w.Steps > 0) return false;
            w.X = CellX(next);
            w.Z = CellZ(next);
            w.Cursor++;
            if(Traffic[next]++ < 6) TrailRevision++;
            return w.X == x && w.Z == z;
        }
    }
}
