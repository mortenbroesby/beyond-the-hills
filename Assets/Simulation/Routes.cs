using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Town
    {
        public const int Radius = ValleyTerrain.Radius, MaxCoord=Radius-1, Width = ValleyTerrain.Width, Cells = ValleyTerrain.Cells;
        // Shared memory of the valley. Only arrival, never issuing a route or
        // moving the camera, uncovers ground. Include water in the sight radius.
        public const int SightWords=(Cells+31)/32, RoadWords=(Cells+7)/8;
        public int[] Discovered = new int[SightWords];
        public int DiscoveryRevision;
        public bool Known(int x,int z) => x>=-Radius && x<=MaxCoord && z>=-Radius && z<=MaxCoord && (Discovered[Cell(x,z)>>5] & (1<<(Cell(x,z)&31)))!=0;

        public int ScoutRange(Worker w) =>
            Controlled<0 || Workers[Controlled]!=w ? 7 :
            w.Adventurer && HasCompass ? 12 : w.Gear==Gear.Lantern ? 10 : 7;

        void Reveal(int x,int z,int range)
        {
            bool changed=false;
            for(int j=Math.Max(-Radius,z-range);j<=Math.Min(MaxCoord,z+range);j++)
                for(int i=Math.Max(-Radius,x-range);i<=Math.Min(MaxCoord,x+range);i++)
                {
                    if((i-x)*(i-x)+(j-z)*(j-z)>range*range) continue;
                    int cell=Cell(i,j);
                    if(Known(i,j)) continue;
                    Discovered[cell>>5]|=1<<(cell&31);
                    changed=true;
                }
            if(changed) DiscoveryRevision++;
        }

        // Four reciprocal cardinal bits. Foot traffic never creates pavement.
        public int[] Roads = new int[RoadWords];
        static int EdgesAt(int[] words,int i) => (words[i>>3]>>((i&7)*4))&15;
        static void Connect(int[] words,int i,int bit) => words[i>>3]|=1<<((i&7)*4+bit);
        public int MapRevision;

        public bool Inside(int x, int z) => x>=-Radius && x<=MaxCoord && z>=-Radius && z<=MaxCoord && (!Water(x,z) || (Bridges.Contains(z) && x==RiverX(z)));
        static int Cell(int x, int z) => x+Radius+(z+Radius)*Width;
        static int CellX(int cell) => cell % Width - Radius;
        static int CellZ(int cell) => cell / Width - Radius;
        public int RoadEdges(int x,int z) => Inside(x,z) ? EdgesAt(Roads,Cell(x,z)) : 0;
        public bool Road(int x,int z) => RoadEdges(x,z)!=0;

        public bool ValidRoads() => ValidRoads(Roads);

        // Union each undirected edge once. Joining points already in the same
        // tree would create two routes, even midway through a longer order.
        bool ValidRoads(int[] roads)
        {
            if(roads?.Length!=RoadWords || (roads[RoadWords-1]>>16)!=0) return false;
            var parent=new Dictionary<int,int>();
            int Root(int node)
            {
                while(parent.TryGetValue(node,out int next))
                {
                    if(parent.TryGetValue(next,out int grand)) parent[node]=grand;
                    node=next;
                }
                return node;
            }
            for(int i=0;i<Cells;i++)
            {
                if(roads[i>>3]==0) { i|=7; continue; }
                int edges=EdgesAt(roads,i);
                if(edges==0) continue;
                if(!Inside(CellX(i),CellZ(i)) || Bank(CellX(i),CellZ(i)) || !Known(CellX(i),CellZ(i))) return false;
                for(int bit=0;bit<4;bit++)
                {
                    if((edges&(1<<bit))==0) continue;
                    int next=i+Directions[bit];
                    if(next<0 || next>=Cells || Math.Abs(CellX(next)-CellX(i))>1 ||
                        (EdgesAt(roads,next)&(1<<(bit^1)))==0) return false;
                    if(next<i) continue;
                    int a=Root(i), b=Root(next);
                    if(a==b) return false;
                    parent[b]=a;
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
            if(x< -Radius || x>MaxCoord || z< -Radius || z>MaxCoord ||
                endX< -Radius || endX>MaxCoord || endZ< -Radius || endZ>MaxCoord)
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
                if((EdgesAt(Roads,from)&(1<<bit))!=0) plan.Issue ??= "Road overlaps an existing stretch";
                Connect(proposed,from,bit);
                Connect(proposed,to,bit^1);
            }
            if(plan.Cells.Count==1) plan.Issue="Choose a different endpoint";
            if(plan.Issue==null && !ValidRoads(proposed)) plan.Issue="Already connected by road";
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
            bool paved=!diagonal && (EdgesAt(roads,from)&(1<<bit))!=0;
            int flat=diagonal ? (stroll ? 21 : 13) : stroll ? (paved ? 11 : 15) : (paved ? 4 : 9);
            return flat+Land.Climb(CellX(from),CellZ(from),CellX(to),CellZ(to),paved);
        }
        // Searches on a thread are serial. Keep only the backing array between trips.
        [ThreadStatic] static RouteFrontier frontier;

        sealed class RouteFrontier
        {
            long[] keys = new long[64];
            public int Count { get; private set; }

            public void Reset(long first)
            {
                keys[0] = first;
                Count = 1;
            }

            public void Push(long key)
            {
                if (Count == keys.Length) Array.Resize(ref keys, keys.Length * 2);
                int i = Count++;
                while (i > 0)
                {
                    int parent = (i - 1) / 2;
                    if (keys[parent] <= key) break;
                    keys[i] = keys[parent];
                    i = parent;
                }
                keys[i] = key;
            }

            public long Pop()
            {
                long first = keys[0], last = keys[--Count];
                int i = 0;
                while (i < Count / 2)
                {
                    int child = 2 * i + 1;
                    if (child + 1 < Count && keys[child + 1] < keys[child]) child++;
                    if (keys[child] >= last) break;
                    keys[i] = keys[child];
                    i = child;
                }
                keys[i] = last;
                return first;
            }
        }

        // Reuse scratch space between serial searches. Unvisited cells have
        // a different stamp, so short walks never clear the entire valley.
        [ThreadStatic] static int[] distances, previous, stamp;
        [ThreadStatic] static int search;
        int Route(int start, int end, List<int> path, bool stroll=false,int[] roads=null)
        {
            roads ??= Roads;
            path?.Clear();
            distances ??= new int[Cells];
            previous ??= new int[Cells];
            stamp ??= new int[Cells];
            if(++search==0) { Array.Clear(stamp,0,Cells); search=1; }
            bool Blocked(int i) => (stamp[i]==search && distances[i]<0) || !Inside(CellX(i),CellZ(i));
            void Block(GridFootprint body)
            {
                for (int z = Parent(body.GZ); z <= Parent(body.MaxGZ); z++)
                    for (int x = Parent(body.GX); x <= Parent(body.MaxGX); x++)
                        { stamp[Cell(x,z)]=search; distances[Cell(x,z)]=-1; }
            }
            foreach(var site in Sites) Block(Body(site.X,site.Z));
            Block(Body(PostX,PostZ));
            for(int i=0;i<LeadCount;i++) Block(Lead(i).Body);
            if(Blocked(start) || Blocked(end) || (Bridges.Count==0 &&
                (CellX(start)-RiverX(CellZ(start)))*(CellX(end)-RiverX(CellZ(end)))<0)) return -1;
            stamp[start]=search;
            distances[start] = 0;
            // A paved step is the lowest possible cost. On opposite banks
            // use the cheapest lower bound over all finished decks.
            int ex=CellX(end), ez=CellZ(end);
            int Estimate(int cell)
            {
                int x=CellX(cell), z=CellZ(cell);
                int length=Math.Abs(x-ex)+Math.Abs(z-ez);
                if((x-RiverX(z))*(ex-RiverX(ez))<0)
                {
                    length=int.MaxValue;
                    foreach(int row in Bridges)
                    {
                        int bx=RiverX(row);
                        length=Math.Min(length,Math.Abs(x-bx)+Math.Abs(z-row)+Math.Abs(ex-bx)+Math.Abs(ez-row));
                    }
                }
                return length*(stroll ? 10 : 4);
            }
            long Key(int cell) => (long)(distances[cell]+Estimate(cell))*Cells+cell;
            var open = frontier ??= new RouteFrontier();
            open.Reset(Key(start));
            while (open.Count > 0)
            {
                long entry = open.Pop();
                int cell = (int)(entry % Cells);
                if (entry != Key(cell)) continue;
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
                    if(Blocked(next)) continue;
                    int dx=CellX(next)-CellX(cell);
                    if(dx!=0 && Math.Abs(direction)!=1 &&
                        (Blocked(cell+dx) || Blocked(next-dx))) continue;
                    int distance = distances[cell] + Cost(cell,next,stroll,roads);
                    if (stamp[next]==search && distance >= distances[next]) continue;
                    stamp[next]=search;
                    previous[next] = cell;
                    distances[next] = distance;
                    open.Push(Key(next));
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
            int uphill=Land.Climb(x,z,x+(int)MathF.Round(dx/length),z+(int)MathF.Round(dz/length),paved);
            float divisor=((paved ? 4 : 9)+uphill)*Math.Max(1,length);
            float nextX=w.X+dx/divisor, nextZ=w.Z+dz/divisor;
            // Slide along the outside of a wall before crossing a cell boundary.
            void Slide(GridFootprint body)
            {
                if(body.CrowdsWall(nextX,w.Z)) nextX=w.X;
                if(body.CrowdsWall(nextX,nextZ)) nextZ=w.Z;
            }
            foreach(var site in Sites) Slide(Body(site.X,site.Z));
            Slide(Body(PostX,PostZ));
            for(int i=0;i<LeadCount;i++) Slide(Lead(i).Body);
            int a=Parent(Fine(nextX)), b=Parent(Fine(nextZ));
            bool Open(int i,int j) => Inside(i,j) && !SiteIn(StepArea(i,j),false);
            if(a!=x && !Open(a,z)) { a=x; nextX=w.X; }
            if(b!=z && (!Open(x,b) || !Open(a,b))) { b=z; nextZ=w.Z; }
            if(x!=a || z!=b)
            {
                Reveal(a,b,ScoutRange(w));
                Walked=true;
            }
            w.X=nextX;
            w.Z=nextZ;
        }

        public bool Walked;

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
                w.Steps = Cost(from,w.Path[w.Cursor],stroll,Roads);
            }
            int next = w.Path[w.Cursor];
            w.X += (CellX(next) - w.X) / w.Steps;
            w.Z += (CellZ(next) - w.Z) / w.Steps;
            if (--w.Steps > 0) return false;
            w.X = CellX(next);
            w.Z = CellZ(next);
            Reveal(CellX(next),CellZ(next),ScoutRange(w));
            if(w.Task==Work.Manual && Tool==PlotKind.Walk) Walked=true;
            w.Cursor++;
            return w.X == x && w.Z == z;
        }
    }
}
