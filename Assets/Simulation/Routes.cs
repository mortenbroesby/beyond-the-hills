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

        // Four reciprocal cardinal bits. Foot traffic never creates pavement.
        public int[] Roads = new int[Cells];
        public int[] Traffic = new int[Cells];
        public int MapRevision;

        // A bit for each traversed edge prevents neighbouring paths from merging into a grid.
        public int[] Links = new int[Cells];
        public int TrailRevision;
        public static bool Inside(int x, int z) => x>=-Radius && x<=Radius && z>=-Radius && z<=Radius && (x!=8 || z==0);
        static int Cell(int x, int z) => x+Radius+(z+Radius)*Width;
        static int CellX(int cell) => cell % Width - Radius;
        static int CellZ(int cell) => cell / Width - Radius;
        public int Edges(int x,int z) => Inside(x,z) ? Links[Cell(x,z)] | Roads[Cell(x,z)] : 0;

        void Link(int from,int to)
        {
            int bit=Array.IndexOf(Directions,to-from);
            if ((Links[from] & (1<<bit))==0) TrailRevision++;
            Links[from]|=1<<bit;
            Links[to]|=1<<(bit^1);
        }

        public int RoadEdges(int x,int z) => Inside(x,z) ? Roads[Cell(x,z)] : 0;
        public bool Road(int x,int z) => RoadEdges(x,z)!=0;
        public int Worn(int x, int z) => Inside(x, z) ? Traffic[Cell(x, z)] : 0;

        public bool ValidRoads()
        {
            if(Roads?.Length!=Cells) return false;
            for(int i=0;i<Cells;i++)
            {
                if(Roads[i]==0) continue;
                if((Roads[i]&~15)!=0 || !Inside(CellX(i),CellZ(i))) return false;
                for(int bit=0;bit<4;bit++)
                {
                    if((Roads[i]&(1<<bit))==0) continue;
                    int next=i+Directions[bit];
                    if(next<0 || next>=Cells || Math.Abs(CellX(next)-CellX(i))>1 ||
                        (Roads[next]&(1<<(bit^1)))==0) return false;
                }
            }
            return true;
        }

        // Fir occupancy affects paving but does not change walking routes.
        int forestryRevision;
        (int map,int discovery,int forestry) RoadRevision => (MapRevision,DiscoveryRevision,forestryRevision);

        public sealed class RoadPlan
        {
            readonly (int map,int discovery,int forestry) revision;
            internal RoadPlan(Town town) => revision=town.RoadRevision;
            public bool IsCurrent(Town town) => revision==town.RoadRevision;

            public readonly List<(int X,int Z)> Cells = new List<(int,int)>();
            public string Issue;
            public float Before, After;
        }

        RoadPlan TraceRoad(int x,int z,int endX,int endZ,bool alternate,out int[] proposed)
        {
            var plan=new RoadPlan(this);
            proposed=null;
            if(x< -Radius || x>Radius || z< -Radius || z>Radius ||
                endX< -Radius || endX>Radius || endZ< -Radius || endZ>Radius)
            {
                plan.Issue="Choose points inside the valley";
                return plan;
            }
            proposed=(int[])Roads.Clone();
            // Trace through failures so the entire proposed bend remains visible.
            while(true)
            {
                plan.Cells.Add((x,z));
                if(!CanRoad(x,z))
                    plan.Issue ??= !Known(x,z) ? "Explore the route first" :
                        Bank(x,z) ? "Cross the river at the bridge" : "Avoid buildings, trees and plots";
                if(x==endX && z==endZ) break;
                int from=Cell(x,z);
                if(x!=endX && (!alternate || z==endZ)) x+=Math.Sign(endX-x);
                else z+=Math.Sign(endZ-z);
                int to=Cell(x,z);
                int bit=Array.IndexOf(Directions,to-from);
                if((Roads[from]&(1<<bit))!=0) plan.Issue ??= "Road overlaps an existing stretch";
                proposed[from]|=1<<bit;
                proposed[to]|=1<<(bit^1);
            }
            if(plan.Cells.Count==1) plan.Issue="Choose a different endpoint";
            return plan;
        }

        public RoadPlan PlanRoad(int x1,int z1,int x2,int z2,bool alternate=false)
        {
            var plan=TraceRoad(x1,z1,x2,z2,alternate,out var proposed);
            if(plan.Issue==null)
            {
                plan.Before=TravelTime(x1,z1,x2,z2);
                plan.After=Route(Cell(x1,z1),Cell(x2,z2),null,false,proposed)/20f;
            }
            return plan;
        }

        public bool BuildRoad(int x1,int z1,int x2,int z2,bool alternate=false)
        {
            var plan=TraceRoad(x1,z1,x2,z2,alternate,out var proposed);
            if(plan.Issue!=null) return false;
            Roads=proposed;
            TrailRevision++;
            MapRevision++;
            return true;
        }

        // Integer costs keep ties deterministic. Block the river except at its bridge.
        // Each pair shares a trail axis. The upper four bits project to
        // horizontal and vertical screen travel. Roads still follow grid edges.
        static readonly int[] Directions = { 1,-1,Width,-Width, Width+1,-Width-1, Width-1,1-Width };
        int Cost(int from,int to,bool stroll,int[] roads)
        {
            int run=Math.Abs(to-from);
            bool diagonal=run==Width+1 || run==Width-1;
            int bit=run==1 ? 0 : 2;
            if(to<from) bit++;
            bool paved=!diagonal && (roads[from]&(1<<bit))!=0;
            int flat=diagonal ? (stroll ? 21 : 13) : stroll ? (paved ? 11 : 15) : (paved ? 4 : 9);
            return flat+Climb(CellX(from),CellZ(from),CellX(to),CellZ(to),paved);
        }
        int Route(int start, int end, List<int> path, bool stroll=false,int[] roads=null)
        {
            roads ??= Roads;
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
                    int distance = distances[cell] + Cost(cell,next,stroll,roads);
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
            bool paved=Road(x,z);
            float length=MathF.Sqrt(dx*dx+dz*dz);
            int uphill=Climb(x,z,x+(int)MathF.Round(dx/length),z+(int)MathF.Round(dz/length),paved);
            float divisor=((paved ? 4 : 9)+uphill)*Math.Max(1,length);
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
                w.Steps = Cost(from,w.Path[w.Cursor],stroll,Roads);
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
