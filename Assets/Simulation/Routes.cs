using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Town
    {
        public const int Radius = 34, Width = 2*Radius+1, Cells = Width * Width;
        // Shared memory of the valley. Only arrival, never issuing a route or
        // moving the camera, uncovers ground. Include water in the sight radius.
        public bool[] Discovered = new bool[Cells];
        public int DiscoveryRevision;
        public bool Known(int x,int z) => x>=-Radius && x<=Radius && z>=-Radius && z<=Radius && Discovered[Cell(x,z)];

        void Reveal(int x,int z,int range)
        {
            bool changed=false;
            for(int j=Math.Max(-Radius,z-range);j<=Math.Min(Radius,z+range);j++)
                for(int i=Math.Max(-Radius,x-range);i<=Math.Min(Radius,x+range);i++)
                {
                    if((i-x)*(i-x)+(j-z)*(j-z)>range*range) continue;
                    int cell=Cell(i,j);
                    if(Discovered[cell]) continue;
                    Discovered[cell]=true;
                    changed=true;
                }
            if(changed) DiscoveryRevision++;
        }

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
            int bit=Array.IndexOf(Directions,to-from);
            if ((Links[from] & (1<<bit))==0) TrailRevision++;
            Links[from]|=1<<bit;
            Links[to]|=1<<(bit^1);
        }

        public bool Road(int x, int z) => Inside(x, z) && Roads[Cell(x, z)];
        public int Worn(int x, int z) => Inside(x, z) ? Traffic[Cell(x, z)] : 0;

        public bool BuildRoad(int x1, int z1, int x2, int z2)
        {
            if (!Inside(x1, z1) || !Inside(x2, z2)) return false;
            var cells = new List<int>();
            while (true)
            {
                if (!CanRoad(x1, z1)) return false;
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
        // Each pair shares a trail axis. The upper four bits project to
        // horizontal and vertical screen travel. Roads still follow grid edges.
        static readonly int[] Directions = { 1,-1,Width,-Width, Width+1,-Width-1, Width-1,1-Width };
        int Cost(int from,int to,bool stroll=false)
        {
            int run=Math.Abs(to-from);
            if(run==Width+1 || run==Width-1) return stroll ? 21 : 13; // A diagonal covers √2 tiles.
            if (stroll) return Roads[to] ? 11 : 15;
            return Roads[to] ? 4 : 9;
        }
        int Route(int start, int end, List<int> path, bool stroll=false)
        {
            path?.Clear();
            int[] distances = new int[Cells], previous = new int[Cells];
            Array.Fill(distances, int.MaxValue);
            foreach (Site site in Sites)
            {
                var body = Body(site.X, site.Z);
                for (int z = Parent(body.GZ); z <= Parent(body.MaxGZ); z++)
                    for (int x = Parent(body.GX); x <= Parent(body.MaxGX); x++)
                        distances[Cell(x, z)] = -1;
            }
            for(int z=-Radius;z<=Radius;z++) if(z!=0) distances[Cell(8,z)]=-1;
            if (distances[start] < 0 || distances[end] < 0) return -1;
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
                    int dx=CellX(next)-CellX(cell);
                    if(dx!=0 && Math.Abs(direction)!=1 &&
                        (distances[cell+dx]<0 || distances[next-dx]<0)) continue;
                    int distance = distances[cell] + Cost(cell,next,stroll);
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

        // The stick supplies a velocity for this tick only. Sweep each axis
        // separately so a diagonal push can slide along a wall or riverbank.
        void WalkFree(Worker w,float dx,float dz)
        {
            int x=Parent(Fine(w.X)), z=Parent(Fine(w.Z));
            float divisor=(Road(x,z) ? 4 : 9)*Math.Max(1,MathF.Sqrt(dx*dx+dz*dz));
            float nextX=w.X+dx/divisor, nextZ=w.Z+dz/divisor;
            // Slide along the outside of a wall before crossing a cell boundary.
            foreach(var site in Sites)
            {
                var body=Body(site.X,site.Z);
                if(body.CrowdsWall(nextX,w.Z)) nextX=w.X;
                if(body.CrowdsWall(nextX,nextZ)) nextZ=w.Z;
            }
            int a=Parent(Fine(nextX)), b=Parent(Fine(nextZ));
            bool Open(int i,int j) => Inside(i,j) && !SiteIn(StepArea(i,j),false);
            if(a!=x && !Open(a,z)) { a=x; nextX=w.X; }
            if(b!=z && (!Open(x,b) || !Open(a,b))) { b=z; nextZ=w.Z; }
            if(x!=a || z!=b)
            {
                Link(Cell(x,z),Cell(a,b));
                Arrive(a,b);
                Walked=true;
            }
            w.X=nextX;
            w.Z=nextZ;
        }

        public bool Walked;

        void Arrive(int x,int z)
        {
            Reveal(x,z,7);
            if(Traffic[Cell(x,z)]++ < 6) TrailRevision++;
        }

        bool Walk(Worker w, int x, int z)
        {
            bool stroll = w.Task==Work.Visit || w.Task==Work.StrollHome;
            if (w.Steps == 0)
            {
                if (w.X == x && w.Z == z) return true;
                // Rejoin a route from the precise point where the stick stopped.
                int cx=Parent(Fine(w.X)), cz=Parent(Fine(w.Z));
                if(w.X!=cx || w.Z!=cz)
                {
                    float dx=cx-w.X, dz=cz-w.Z;
                    float ticks=Math.Max(1,MathF.Ceiling(MathF.Sqrt(dx*dx+dz*dz)*9));
                    w.X+=dx/ticks;
                    w.Z+=dz/ticks;
                    w.Revision=-1;
                    return w.X==x && w.Z==z;
                }
                if (w.Revision != MapRevision || w.Cursor >= w.Path.Count)
                {
                    w.Cursor = 0;
                    w.Revision = MapRevision;
                    if (Route(Cell(cx,cz), Cell(x,z), w.Path,stroll) < 0) return false;
                }
                int from=Cell(cx,cz);
                Link(from,w.Path[w.Cursor]);
                w.Steps = Cost(from,w.Path[w.Cursor],stroll);
            }
            int next = w.Path[w.Cursor];
            w.X += (CellX(next) - w.X) / w.Steps;
            w.Z += (CellZ(next) - w.Z) / w.Steps;
            if (--w.Steps > 0) return false;
            w.X = CellX(next);
            w.Z = CellZ(next);
            Arrive(CellX(next),CellZ(next));
            if(w.Task==Work.Manual && Tool==PlotKind.Walk) Walked=true;
            w.Cursor++;
            return w.X == x && w.Z == z;
        }
    }
}
